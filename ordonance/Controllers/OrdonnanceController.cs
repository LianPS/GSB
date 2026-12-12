using System;
using System.Data;
using MySql.Data.MySqlClient;
using tools_médecin.DataAccess;
using tools_médecin.Models;

namespace tools_médecin.Controllers
{
    // Requêtes SQL sur les ordonnances (tables ORDONNANCE et CONTENIR)
    public class OrdonnanceController
    {
        // Enregistre une nouvelle ordonnance et ses médicaments (tout ou rien grâce à la transaction)
        public bool AjouterOrdonnance(Ordonnance ord)
        {
            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlTransaction transaction = cnx.BeginTransaction())
            {
                try
                {
                    // 1. Crée l'en-tête et récupère le numéro attribué par MySQL
                    string sqlOrd = "INSERT INTO ORDONNANCE (dateEmission, numMedecin, numPatient) VALUES (@date, @numMedecin, @numPatient); SELECT LAST_INSERT_ID();";
                    int numOrdonnance = 0;

                    using (MySqlCommand cmd = new MySqlCommand(sqlOrd, cnx, transaction))
                    {
                        cmd.Parameters.AddWithValue("@date", ord.DateCommande);
                        cmd.Parameters.AddWithValue("@numMedecin", ord.IdMedecin);
                        cmd.Parameters.AddWithValue("@numPatient", ord.IdPatient);
                        numOrdonnance = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // 2. Ajoute chaque médicament (une ligne dans CONTENIR)
                    string sqlLigne = "INSERT INTO CONTENIR (numOrdonnance, codeMedicament, posologie, dureeJours) VALUES (@numOrd, @codeMed, @poso, @duree)";

                    using (MySqlCommand cmdLigne = new MySqlCommand(sqlLigne, cnx, transaction))
                    {
                        foreach (var ligne in ord.Lignes)
                        {
                            cmdLigne.Parameters.Clear();
                            cmdLigne.Parameters.AddWithValue("@numOrd", numOrdonnance);
                            cmdLigne.Parameters.AddWithValue("@codeMed", Convert.ToInt32(ligne.Medicament));
                            cmdLigne.Parameters.AddWithValue("@poso", ligne.Posologie);
                            cmdLigne.Parameters.AddWithValue("@duree", ligne.Duree);
                            cmdLigne.ExecuteNonQuery();
                        }
                    }

                    // Tout est OK : on valide
                    transaction.Commit();
                    return true;
                }
                catch (MySqlException)
                {
                    // Erreur : on annule tout
                    transaction.Rollback();
                    return false;
                }
            }
        }

        // Modifie une ordonnance : supprime ses lignes, met à jour l'en-tête, réinsère les lignes
        public bool ModifierOrdonnance(int numOrdonnance, Ordonnance ord)
        {
            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlTransaction transaction = cnx.BeginTransaction())
            {
                try
                {
                    // 1. Supprime les anciens médicaments
                    string sqlDelete = "DELETE FROM CONTENIR WHERE numOrdonnance = @numOrd";
                    using (MySqlCommand cmdDel = new MySqlCommand(sqlDelete, cnx, transaction))
                    {
                        cmdDel.Parameters.AddWithValue("@numOrd", numOrdonnance);
                        cmdDel.ExecuteNonQuery();
                    }

                    // 2. Met à jour le médecin et la date
                    string sqlUpdate = "UPDATE ORDONNANCE SET numMedecin = @numMed, dateEmission = @date WHERE numOrdonnance = @numOrd";
                    using (MySqlCommand cmdUp = new MySqlCommand(sqlUpdate, cnx, transaction))
                    {
                        cmdUp.Parameters.AddWithValue("@numMed", ord.IdMedecin);
                        cmdUp.Parameters.AddWithValue("@date", ord.DateCommande);
                        cmdUp.Parameters.AddWithValue("@numOrd", numOrdonnance);
                        cmdUp.ExecuteNonQuery();
                    }

                    // 3. Réinsère les nouveaux médicaments
                    string sqlLigne = "INSERT INTO CONTENIR (numOrdonnance, codeMedicament, posologie, dureeJours) VALUES (@numOrd, @codeMed, @poso, @duree)";

                    using (MySqlCommand cmdLigne = new MySqlCommand(sqlLigne, cnx, transaction))
                    {
                        foreach (var ligne in ord.Lignes)
                        {
                            cmdLigne.Parameters.Clear();
                            cmdLigne.Parameters.AddWithValue("@numOrd", numOrdonnance);
                            cmdLigne.Parameters.AddWithValue("@codeMed", Convert.ToInt32(ligne.Medicament));
                            cmdLigne.Parameters.AddWithValue("@poso", ligne.Posologie);
                            cmdLigne.Parameters.AddWithValue("@duree", ligne.Duree);
                            cmdLigne.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    return true;
                }
                catch (MySqlException)
                {
                    transaction.Rollback();
                    return false;
                }
            }
        }

        // Liste des ordonnances d'un patient
        public DataTable ObtenirOrdonnancesParPatient(int idPatient)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            {
                string sql = "SELECT numOrdonnance, dateEmission, numMedecin FROM ORDONNANCE WHERE numPatient = @idPatient";
                using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
                {
                    cmd.Parameters.AddWithValue("@idPatient", idPatient);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }
            return dt;
        }

        // Médicaments d'une ordonnance
        public DataTable ObtenirLignesOrdonnance(int numOrdonnance)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            {
                string sql = "SELECT codeMedicament, posologie, dureeJours FROM CONTENIR WHERE numOrdonnance = @numOrdonnance";
                using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
                {
                    cmd.Parameters.AddWithValue("@numOrdonnance", numOrdonnance);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }
            return dt;
        }

        // Toutes les infos d'une ordonnance pour le PDF (patient, médecin, médicaments)
        public DataTable ObtenirDonneesCompletesOrdonnance(int numOrdonnance)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            {
                // Une ligne par médicament, avec les infos patient/médecin répétées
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
            WHERE o.numOrdonnance = @numOrd";

                using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
                {
                    cmd.Parameters.AddWithValue("@numOrd", numOrdonnance);
                    using (MySqlDataReader reader = cmd.ExecuteReader()) { dt.Load(reader); }
                }
            }
            return dt;
        }

        // Liste des médecins pour la liste déroulante (affiche "Dr. NOM", renvoie numMedecin)
        public DataTable ObtenirListeMedecins()
        {
            DataTable dt = new DataTable();
            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            {
                string sql = "SELECT numMedecin, CONCAT('Dr. ', nom) AS NomComplet FROM MEDECIN ORDER BY nom";
                using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    dt.Load(reader);
                }
            }
            return dt;
        }

        // Liste des médicaments pour la liste déroulante (affiche le nom, renvoie le code)
        public DataTable ObtenirListeMedicaments()
        {
            DataTable dt = new DataTable();
            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            {
                string sql = "SELECT codeMedicament, nom FROM MEDICAMENT ORDER BY nom";
                using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    dt.Load(reader);
                }
            }
            return dt;
        }
    }
}
