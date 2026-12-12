using System;
using System.Collections.Generic;

namespace tools_médecin.Models
{
    // Une ordonnance : médecin, patient, date et liste des médicaments
    public class Ordonnance
    {
        public int Id { get; set; }
        public int IdMedecin { get; set; }
        public int IdPatient { get; set; }
        public DateTime DateCommande { get; set; }

        public List<LignePrescription> Lignes { get; set; }

        // Nouvelle ordonnance : liste vide, datée de maintenant
        public Ordonnance()
        {
            Lignes = new List<LignePrescription>();
            DateCommande = DateTime.Now;
        }
    }

    // Un médicament dans une ordonnance (code médicament, posologie, durée en jours)
    public class LignePrescription
    {
        public string Medicament { get; set; }
        public string Posologie { get; set; }
        public string Duree { get; set; }
    }
}
