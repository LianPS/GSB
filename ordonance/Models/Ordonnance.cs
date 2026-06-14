using System;
using System.Collections.Generic;

namespace tools_médecin.Models
{
    // --- CLASSE ORDONNANCE ---
    // Cette classe représente l'ordonnance entière
    public class Ordonnance
    {
        public int Id { get; set; }                   // Identifiant unique de l'ordonnance
        public int IdMedecin { get; set; }            // Identifiant du médecin qui prescrit
        public int IdPatient { get; set; }            // Identifiant du patient concerné
        public DateTime DateCommande { get; set; }    // Date à laquelle l'ordonnance est émise

        public List<LignePrescription> Lignes { get; set; } // Liste contenant tous les médicaments prescrits

        // --- CONSTRUCTEUR ---
        // Initialise l'ordonnance lors de sa création
        public Ordonnance()
        {
            Lignes = new List<LignePrescription>();   // Crée une liste vide pour éviter les erreurs de type "null"
            DateCommande = DateTime.Now;              // Fixe la date de l'ordonnance à l'instant présent
        }
    }

    // --- CLASSE LIGNE PRESCRIPTION ---
    // Cette classe représente un médicament spécifique dans une ordonnance
    public class LignePrescription
    {
        public string Medicament { get; set; }        // Nom ou code du médicament
        public string Posologie { get; set; }         // Instruction de prise (ex: "1 matin et soir")
        public string Duree { get; set; }             // Durée du traitement (ex: "7 jours")
    }
}