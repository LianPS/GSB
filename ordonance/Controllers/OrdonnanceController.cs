using System;                                         // Importation des outils de base .NET
using System.Data;                                    // Importation pour la gestion des tableaux de données
using MySql.Data.MySqlClient;                         // Importation du pilote MySQL
using tools_médecin.DataAccess;                       // Importation des outils d'accès aux données
using tools_médecin.Models;                           // Importation des modèles de données du projet

namespace tools_médecin.Controllers                   // Déclaration de l'espace de nom pour les contrôleurs
{
    public class OrdonnanceController                 // Début de la classe qui gère les actions sur les ordonnances
    {
        // --- SECTION : AJOUT D'UNE ORDONNANCE ---
        public bool AjouterOrdonnance(Ordonnance ord) // Fonction publique pour ajouter une ordonnance, renvoie un booléen
        {
            using (MySqlConnection cnx = DbConnexion.Ouvrir()) // Ouvre la connexion sécurisée à la base de données
            {
                using (MySqlTransaction transaction = cnx.BeginTransaction()) // Démarre une transaction pour garantir l'intégrité
                {
                    try                               // Tente d'exécuter les opérations suivantes
                    {
                        // Insertion de l'ordonnance et récupération de son identifiant généré
                        string sqlOrd = "INSERT INTO ORDONNANCE (dateEmission, numMedecin, numPatient) VALUES (@date, @numMedecin, @numPatient); SELECT LAST_INSERT_ID();"; // Requête SQL pour créer l'ordonnance
                        int numOrdonnance = 0;        // Initialise l'identifiant à 0

                        using (MySqlCommand cmd = new MySqlCommand(sqlOrd, cnx, transaction)) // Prépare la commande SQL
                        {
                            cmd.Parameters.AddWithValue("@date", ord.DateCommande); // Définit le paramètre de date
                            cmd.Parameters.AddWithValue("@numMedecin", ord.IdMedecin); // Définit le paramètre médecin
                            cmd.Parameters.AddWithValue("@numPatient", ord.IdPatient); // Définit le paramètre patient
                            numOrdonnance = Convert.ToInt32(cmd.ExecuteScalar()); // Exécute et récupère le nouvel ID
                        }

                        // Insertion des médicaments prescrits
                        string sqlLigne = "INSERT INTO CONTENIR (numOrdonnance, codeMedicament, posologie, dureeJours) VALUES (@numOrd, @codeMed, @poso, @duree)"; // Requête pour les détails
                        foreach (var ligne in ord.Lignes)     // Boucle sur chaque médicament de la liste
                        {
                            using (MySqlCommand cmdLigne = new MySqlCommand(sqlLigne, cnx, transaction)) // Prépare la commande de détail
                            {
                                cmdLigne.Parameters.AddWithValue("@numOrd", numOrdonnance); // Lie l'ID de l'ordonnance
                                cmdLigne.Parameters.AddWithValue("@codeMed", Convert.ToInt32(ligne.Medicament)); // Lie l'ID médicament
                                cmdLigne.Parameters.AddWithValue("@poso", ligne.Posologie); // Lie la posologie
                                cmdLigne.Parameters.AddWithValue("@duree", ligne.Duree); // Lie la durée
                                cmdLigne.ExecuteNonQuery(); // Exécute l'insertion de la ligne
                            }
                        }
                        transaction.Commit();         // Valide toutes les opérations si tout est conforme
                        return true;                  // Renvoie vrai pour confirmer le succès
                    }
                    catch                             // Capture les erreurs éventuelles
                    {
                        transaction.Rollback();       // Annule toutes les opérations si une erreur survient
                        return false;                 // Renvoie faux en cas d'échec
                    }
                }
            }
        }

        // --- SECTION : MODIFICATION D'UNE ORDONNANCE ---
        public bool ModifierOrdonnance(int numOrdonnance, Ordonnance ord) // Fonction pour mettre à jour une ordonnance existante
        {
            using (MySqlConnection cnx = DbConnexion.Ouvrir()) // Ouvre la connexion à la base
            {
                using (MySqlTransaction transaction = cnx.BeginTransaction()) // Démarre une transaction sécurisée
                {
                    try                       // Tente la mise à jour complète
                    {
                        // Suppression des anciennes lignes de prescription
                        string sqlDelete = "DELETE FROM CONTENIR WHERE numOrdonnance = @numOrd"; // Prépare la suppression
                        using (MySqlCommand cmdDel = new MySqlCommand(sqlDelete, cnx, transaction)) // Prépare la commande
                        {
                            cmdDel.Parameters.AddWithValue("@numOrd", numOrdonnance); // Définit l'ordonnance à vider
                            cmdDel.ExecuteNonQuery(); // Exécute la suppression
                        }

                        // Mise à jour des informations de l'ordonnance
                        string sqlUpdate = "UPDATE ORDONNANCE SET numMedecin = @numMed, dateEmission = @date WHERE numOrdonnance = @numOrd"; // Requête de mise à jour
                        using (MySqlCommand cmdUp = new MySqlCommand(sqlUpdate, cnx, transaction)) // Prépare la commande
                        {
                            cmdUp.Parameters.AddWithValue("@numMed", ord.IdMedecin); // Met à jour le médecin
                            cmdUp.Parameters.AddWithValue("@date", ord.DateCommande); // Met à jour la date
                            cmdUp.Parameters.AddWithValue("@numOrd", numOrdonnance); // Filtre par ID
                            cmdUp.ExecuteNonQuery(); // Exécute la mise à jour
                        }

                        // Réinsertion des nouvelles lignes de prescription
                        string sqlLigne = "INSERT INTO CONTENIR (numOrdonnance, codeMedicament, posologie, dureeJours) VALUES (@numOrd, @codeMed, @poso, @duree)"; // Prépare la réinsertion
                        foreach (var ligne in ord.Lignes)     // Boucle sur les nouveaux médicaments
                        {
                            using (MySqlCommand cmdLigne = new MySqlCommand(sqlLigne, cnx, transaction)) // Prépare la commande
                            {
                                cmdLigne.Parameters.AddWithValue("@numOrd", numOrdonnance); // Lie l'ID ordonnance
                                cmdLigne.Parameters.AddWithValue("@codeMed", Convert.ToInt32(ligne.Medicament)); // Lie le médicament
                                cmdLigne.Parameters.AddWithValue("@poso", ligne.Posologie); // Lie la posologie
                                cmdLigne.Parameters.AddWithValue("@duree", ligne.Duree); // Lie la durée
                                cmdLigne.ExecuteNonQuery(); // Exécute l'ajout
                            }
                        }

                        transaction.Commit();         // Valide la transaction complète
                        return true;                  // Renvoie succès
                    }
                    catch                             // Capture l'erreur
                    {
                        transaction.Rollback();       // Annule les changements si erreur
                        return false;                 // Renvoie échec
                    }
                }
            }
        }

        // --- SECTION : RÉCUPÉRATION DE DONNÉES (LECTURE) ---
        public DataTable ObtenirOrdonnancesParPatient(int idPatient) // Récupère l'historique pour un patient
        {
            DataTable dt = new DataTable();           // Initialise une table de données vide
            using (MySqlConnection cnx = DbConnexion.Ouvrir()) // Ouvre la connexion
            {
                string sql = "SELECT numOrdonnance, dateEmission, numMedecin FROM ORDONNANCE WHERE numPatient = @idPatient"; // Requête de sélection
                using (MySqlCommand cmd = new MySqlCommand(sql, cnx)) // Prépare la commande
                {
                    cmd.Parameters.AddWithValue("@idPatient", idPatient); // Définit le patient
                    using (MySqlDataReader reader = cmd.ExecuteReader()) // Exécute et lit
                    {
                        dt.Load(reader);              // Remplit la table avec les résultats
                    }
                }
            }
            return dt;                                // Retourne la table remplie
        }

        public DataTable ObtenirLignesOrdonnance(int numOrdonnance) // Récupère les détails d'une ordonnance
        {
            DataTable dt = new DataTable();           // Initialise une table vide
            using (MySqlConnection cnx = DbConnexion.Ouvrir()) // Ouvre la connexion
            {
                string sql = "SELECT codeMedicament, posologie, dureeJours FROM CONTENIR WHERE numOrdonnance = @numOrdonnance"; // Requête de détail
                using (MySqlCommand cmd = new MySqlCommand(sql, cnx)) // Prépare la commande
                {
                    cmd.Parameters.AddWithValue("@numOrdonnance", numOrdonnance); // Filtre par ordonnance
                    using (MySqlDataReader reader = cmd.ExecuteReader()) // Exécute et lit
                    {
                        dt.Load(reader);              // Remplit la table
                    }
                }
            }
            return dt;                                // Retourne les détails
        }

        public DataTable ObtenirDonneesCompletesOrdonnance(int numOrdonnance) // Récupère tout pour impression/PDF
        {
            DataTable dt = new DataTable();           // Initialise une table vide
            using (MySqlConnection cnx = DbConnexion.Ouvrir()) // Ouvre la connexion
            {
                // Requête JOIN pour croiser les tables (Ordonnance, Patient, Médecin, Contenir, Médicament)
                string sql = @"
            SELECT o.numOrdonnance, o.dateEmission, 
                   p.nom AS patientNom, p.prenom AS patientPrenom, p.dateNaissance, p.numeroSecu,
                   m.nom AS medecinNom, m.specialite, m.numeroRPPS,
                   med.nom AS medicamentNom, c.posologie, c.dureeJours
            FROM ORDONNANCE o
            JOIN PATIENT p ON o.numPatient = p.numPatient
            JOIN MEDECIN m ON o.numMedecin = m.numMedecin
            JOIN CONTENIR c ON o.numOrdonnance = c.numOrdonnance
            JOIN MEDICAMENT med ON c.codeMedicament = med.codeMedicament
            WHERE o.numOrdonnance = @numOrd";         // Requête SQL complexe

                using (MySqlCommand cmd = new MySqlCommand(sql, cnx)) // Prépare la commande
                {
                    cmd.Parameters.AddWithValue("@numOrd", numOrdonnance); // Filtre par ID ordonnance
                    using (MySqlDataReader reader = cmd.ExecuteReader()) { dt.Load(reader); } // Exécute, lit et charge
                }
            }
            return dt;                                // Retourne les données complètes
        }
    }
}