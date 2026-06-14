using System; // Importation des outils de base .NET

namespace tools_médecin.Models // Déclaration de l'espace de nom dédié aux modèles de données
{
    // --- CLASSE PATIENT ---
    // Cette classe hérite de la classe 'Person' et représente un patient avec ses informations médicales
    public class Patient : Person // 'Patient' est une spécialisation de 'Person'
    {
        // --- PROPRIÉTÉS AUTOMATIQUES ---
        public int Id { get; set; } // Identifiant unique du patient
        public string Nom { get; set; } // Nom de famille
        public string Prenom { get; set; } // Prénom
        public DateTime DateNaissance { get; set; } // Date de naissance
        public string NumeroSecu { get; set; } // Numéro de sécurité sociale
        public string Sex { get; set; } // Sexe du patient
        public double Poids { get; set; } // Poids en kg
        public int Taille { get; set; } // Taille en cm
        public string Patho { get; set; } // Pathologies éventuelles

        // --- CONSTRUCTEURS ---
        public Patient() // Constructeur par défaut (vide)
        {
        }

        // Constructeur avec paramètres pour initialiser tous les champs lors de la création
        public Patient(string nom, string prenom, DateTime ddn, string secu, string sex, double poids, int taille, string patho)
        {
            this.Nom = nom; // Assigne le nom reçu
            this.Prenom = prenom; // Assigne le prénom reçu
            this.DateNaissance = ddn; // Assigne la date de naissance
            this.NumeroSecu = secu; // Assigne le numéro sécu
            this.Sex = sex; // Assigne le sexe
            this.Poids = poids; // Assigne le poids
            this.Taille = taille; // Assigne la taille
            this.Patho = patho; // Assigne les pathologies
        }

        // --- ACCESSEURS (GETTERS ET SETTERS) ---
        // Méthodes pour lire les données privées ou accessibles
        public string getNom() { return Nom; } // Retourne le nom
        public string getPrenom() { return Prenom; } // Retourne le prénom
        public DateTime getDateNaissance() { return DateNaissance; } // Retourne la date de naissance
        public string getNumeroSecu() { return NumeroSecu; } // Retourne le numéro sécu

        // Méthodes pour modifier les données
        public void setNom(string n) { Nom = n; } // Modifie le nom
        public void setPrenom(string p) { Prenom = p; } // Modifie le prénom
        public void setDateNaissance(DateTime d) { DateNaissance = d; } // Modifie la date de naissance
        public void setNumeroSecu(string s) { NumeroSecu = s; } // Modifie le numéro sécu
    }
}