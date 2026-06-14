using System;                                         // Importation des outils de base .NET
using System.Collections.Generic;                     // Importation des outils pour gérer des listes d'objets
using MySql.Data.MySqlClient;                         // Importation du pilote pour la base de données MySQL
using tools_médecin.DataAccess;                       // Importation des outils d'accès aux données personnalisés
using tools_médecin.Models;                           // Importation du modèle de données Patient

namespace tools_médecin.Controllers                   // Déclaration de l'espace de nom du contrôleur
{
    // --- CLASSE DE GESTION DES PATIENTS ---
    // Cette classe permet d'effectuer les opérations CRUD (Créer, Lire, Mettre à jour, Supprimer) sur les patients
    public class PatientController
    {
        // --- MÉTHODE : RÉCUPÉRER TOUS LES PATIENTS ---
        public List<Patient> ObtenirTousLesPatients() // Fonction retournant une liste d'objets Patient
        {
            List<Patient> patients = new List<Patient>(); // Initialise une liste vide pour stocker les résultats
            string sql = "SELECT numPatient, nom, prenom, dateNaissance, numerosecu, Sex, poids, taille, patho FROM PATIENT ORDER BY nom, prenom"; // Requête SQL de sélection triée

            using (MySqlConnection cnx = DbConnexion.Ouvrir()) // Ouvre une connexion à la base
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx)) // Prépare la commande SQL
            using (MySqlDataReader lecteur = cmd.ExecuteReader()) // Exécute la requête et récupère les données
            {
                while (lecteur.Read())                // Boucle de lecture sur chaque ligne retournée par la BDD
                {
                    Patient p = new Patient();        // Crée une instance de l'objet Patient
                    p.Id = lecteur.GetInt32("numPatient"); // Récupère et affecte l'ID
                    p.Nom = lecteur.GetString("nom"); // Récupère et affecte le nom
                    p.Prenom = lecteur.GetString("prenom"); // Récupère et affecte le prénom
                    p.DateNaissance = lecteur.GetDateTime("dateNaissance"); // Récupère et affecte la date de naissance
                    p.NumeroSecu = lecteur.GetString("numerosecu"); // Récupère et affecte le numéro de sécurité sociale
                    // Vérifie si la valeur est nulle en base avant de l'affecter (évite les erreurs)
                    p.Sex = lecteur.IsDBNull(lecteur.GetOrdinal("Sex")) ? "" : lecteur.GetString("Sex"); // Gestion valeur nulle pour le sexe
                    p.Poids = lecteur.IsDBNull(lecteur.GetOrdinal("poids")) ? 0 : lecteur.GetDouble("poids"); // Gestion valeur nulle pour le poids
                    p.Taille = lecteur.IsDBNull(lecteur.GetOrdinal("taille")) ? 0 : lecteur.GetInt32("taille"); // Gestion valeur nulle pour la taille
                    p.Patho = lecteur.IsDBNull(lecteur.GetOrdinal("patho")) ? "" : lecteur.GetString("patho"); // Gestion valeur nulle pour les pathologies
                    patients.Add(p);                  // Ajoute l'objet Patient à la liste
                }                                     // Fin de la boucle
            }                                         // Fermeture automatique des ressources
            return patients;                          // Retourne la liste remplie
        }

        // --- MÉTHODE : AJOUTER UN PATIENT ---
        public bool AjouterPatient(Patient p)         // Fonction pour insérer un nouveau patient
        {
            string sql = "INSERT INTO PATIENT (nom, prenom, dateNaissance, numerosecu, Sex, poids, taille, patho) " + // Définit la requête d'ajout
                         "VALUES (@nom, @prenom, @ddn, @secu, @sex, @poids, @taille, @patho)"; // Déclaration des paramètres
            return ExecuterRequete(sql, p);           // Appelle la méthode privée pour exécuter l'insertion
        }

        // --- MÉTHODE : MODIFIER UN PATIENT ---
        public bool ModifierPatient(Patient p)        // Fonction pour mettre à jour un patient
        {
            string sql = "UPDATE PATIENT SET nom=@nom, prenom=@prenom, dateNaissance=@ddn, numerosecu=@secu, " + // Définit la requête de mise à jour
                         "Sex=@sex, poids=@poids, taille=@taille, patho=@patho WHERE numPatient=@id"; // Condition de mise à jour par l'ID
            return ExecuterRequete(sql, p, true);     // Appelle la méthode privée avec le mode "Update" activé
        }

        // --- MÉTHODE : SUPPRIMER UN PATIENT ---
        public bool SupprimerPatient(int id)          // Fonction pour supprimer un patient
        {
            string sql = "DELETE FROM PATIENT WHERE numPatient=@id"; // Définit la requête de suppression
            using (MySqlConnection cnx = DbConnexion.Ouvrir()) // Ouvre la connexion
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx)) // Prépare la commande
            {
                cmd.Parameters.AddWithValue("@id", id); // Lie l'ID du patient à supprimer
                return cmd.ExecuteNonQuery() > 0;     // Exécute et renvoie vrai si une ligne a été supprimée
            }
        }

        // --- MÉTHODE PRIVÉE : EXECUTER REQUÊTE (Mutualisation) ---
        private bool ExecuterRequete(string sql, Patient p, bool isUpdate = false) // Fonction interne pour éviter de répéter le code
        {
            using (MySqlConnection cnx = DbConnexion.Ouvrir()) // Ouvre la connexion
            using (MySqlCommand cmd = new MySqlCommand(sql, cnx)) // Prépare la commande
            {
                // Associe toutes les propriétés du modèle Patient aux paramètres SQL
                cmd.Parameters.AddWithValue("@nom", p.Nom); // Lie le nom
                cmd.Parameters.AddWithValue("@prenom", p.Prenom); // Lie le prénom
                cmd.Parameters.AddWithValue("@ddn", p.DateNaissance); // Lie la date de naissance
                cmd.Parameters.AddWithValue("@secu", p.NumeroSecu); // Lie le numéro sécu
                cmd.Parameters.AddWithValue("@sex", p.Sex); // Lie le sexe
                cmd.Parameters.AddWithValue("@poids", p.Poids); // Lie le poids
                cmd.Parameters.AddWithValue("@taille", p.Taille); // Lie la taille
                cmd.Parameters.AddWithValue("@patho", p.Patho); // Lie les pathologies
                if (isUpdate) cmd.Parameters.AddWithValue("@id", p.Id); // Si c'est une modification, lie aussi l'ID

                return cmd.ExecuteNonQuery() > 0;     // Exécute la requête et renvoie vrai si opération réussie
            }
        }

        // --- MÉTHODE : RECHERCHE PAR NOM ---
        public List<Patient> ObtenirPatientsParNom(string motCle) // Fonction pour filtrer les patients
        {
            List<Patient> lesPatients = new List<Patient>(); // Liste de résultats

            using (MySqlConnection cnx = DbConnexion.Ouvrir()) // Ouvre la connexion
            {
                string sql = "SELECT numPatient, nom, prenom, dateNaissance, numeroSecu FROM PATIENT WHERE nom LIKE @recherche"; // Requête avec filtre

                using (MySqlCommand cmd = new MySqlCommand(sql, cnx)) // Prépare la commande
                {
                    cmd.Parameters.AddWithValue("@recherche", motCle + "%"); // Ajoute le joker '%' pour la recherche partielle

                    using (MySqlDataReader reader = cmd.ExecuteReader()) // Exécute et lit les résultats
                    {
                        while (reader.Read())         // Boucle de lecture
                        {
                            Patient p = new Patient(); // Crée l'objet patient
                            p.Id = Convert.ToInt32(reader["numPatient"]); // Récupère l'ID
                            p.Nom = reader["nom"].ToString(); // Récupère le nom
                            p.Prenom = reader["prenom"].ToString(); // Récupère le prénom

                            if (reader["dateNaissance"] != DBNull.Value) // Vérifie la date
                                p.DateNaissance = Convert.ToDateTime(reader["dateNaissance"]); // Affecte la date

                            p.NumeroSecu = reader["numeroSecu"].ToString(); // Récupère le numéro sécu

                            lesPatients.Add(p);       // Ajoute à la liste
                        }
                    }
                }
            }
            return lesPatients;                       // Retourne la liste filtrée
        }
    }
}