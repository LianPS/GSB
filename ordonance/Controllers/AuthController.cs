using System;
using MySql.Data.MySqlClient;
using tools_médecin.DataAccess;

namespace tools_médecin.Controllers
{
    // Gère la connexion des médecins (RPPS + mot de passe)
    public class AuthController
    {
        // Vérifie le RPPS et le mot de passe d'un médecin (true = accès autorisé)
        public bool Authentifier(string rpps, string motDePasseSaisi)
        {
            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            {
                // Cherche le mot de passe haché du médecin en base
                string sql = "SELECT motDePasse FROM MEDECIN WHERE numeroRPPS = @rpps";
                MySqlCommand cmd = new MySqlCommand(sql, cnx);
                cmd.Parameters.AddWithValue("@rpps", rpps);
                object resultat = cmd.ExecuteScalar();

                // Médecin trouvé : on compare le mot de passe saisi avec le hash (BCrypt)
                if (resultat != null)
                {
                    string hashEnBase = resultat.ToString();
                    try
                    {
                        return BCrypt.Net.BCrypt.Verify(motDePasseSaisi, hashEnBase);
                    }
                    catch (BCrypt.Net.SaltParseException)
                    {
                        // Le mot de passe en base n'est pas un hash BCrypt (ex. saisi en clair) :
                        // on refuse la connexion au lieu de faire planter l'application
                        return false;
                    }
                }

                // RPPS inconnu
                return false;
            }
        }
    }
}
