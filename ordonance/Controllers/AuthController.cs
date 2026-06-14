using System;                                         // Importation des outils de base du langage C#
using MySql.Data.MySqlClient;                         // Importation des outils pour interagir avec une base de données MySQL
using tools_médecin.DataAccess;                       // Importation des outils personnalisés du projet pour l'accès aux données

namespace tools_médecin.Controllers                   // Début de l'espace de nom logique dédié aux contrôleurs de l'application
{
    public class AuthController                       // Début de la classe qui gère les règles d'authentification
    {
        // --- MÉTHODE D'AUTHENTIFICATION ---
        // Vérifie si le couple RPPS et mot de passe est valide
        public bool Authentifier(string rpps, string motDePasseSaisi) // Fonction retournant un booléen (vrai si accès autorisé)
        {
            using (MySqlConnection cnx = DbConnexion.Ouvrir()) // Ouvre une connexion sécurisée vers la base de données
            {
                // Préparation de la requête SQL pour récupérer le hash du mot de passe associé au RPPS
                string sql = "SELECT motDePasse FROM MEDECIN WHERE numeroRPPS = @rpps"; // Définit la requête SQL paramétrée
                MySqlCommand cmd = new MySqlCommand(sql, cnx); // Crée la commande SQL associée à la connexion ouverte
                cmd.Parameters.AddWithValue("@rpps", rpps); // Injecte le numéro RPPS dans la requête pour prévenir les injections SQL

                // Exécution de la requête et récupération du résultat (le mot de passe haché)
                object resultat = cmd.ExecuteScalar(); // Récupère la première cellule du résultat de la requête

                // Vérification si un enregistrement a été trouvé pour ce numéro RPPS
                if (resultat != null) // Si le résultat n'est pas nul, le médecin existe
                {
                    string hashEnBase = resultat.ToString(); // Convertit le résultat obtenu en chaîne de caractères

                    // Comparaison sécurisée entre le mot de passe saisi et le hash stocké via l'algorithme BCrypt
                    return BCrypt.Net.BCrypt.Verify(motDePasseSaisi, hashEnBase); // Retourne vrai si le mot de passe est correct
                }                                              // Fin du bloc conditionnel de vérification

                // Retourne faux si aucun médecin n'a été trouvé avec ce RPPS ou si le mot de passe est erroné
                return false;                                  // Accès refusé
            }                                                  // Fermeture automatique de la connexion à la base de données
        }                                                      // Fin de la fonction Authentifier
    }                                                          // Fin de la classe AuthController
}                                                              // Fin de l'espace de nom