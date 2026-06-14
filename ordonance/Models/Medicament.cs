using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tools_médecin 
{
    internal class Medicament                         // Déclaration de la classe Medicament (interne au projet)
    {
        // --- ATTRIBUTS : Données privées encapsulées ---
        private string name;                          // Nom du médicament
        private string dose;                          // Dosage ou posologie du médicament
        private string type;                          // Type ou famille du médicament

        // --- ACCESSEURS : Méthodes publiques pour lire les données ---
        public string getname() { return name; }      // Retourne le nom du médicament
        public string getdose() { return dose; }      // Retourne le dosage
        public string gettype() { return type; }      // Retourne le type

        // --- MUTATEURS : Méthodes publiques pour modifier les données ---
        public void setname(string name) { this.name = name; } // Modifie le nom
        public void setdose(string dose) { this.dose = dose; } // Modifie le dosage
        public void settype(string type) { this.type = type; } // Modifie le type

        // --- CONSTRUCTEURS : Initialisation de l'objet ---
        public Medicament() { }                       // Constructeur vide par défaut

        public Medicament(string newtype, string newname, string newdose) // Constructeur avec paramètres
        {
            this.name = newname;                      // Assigne le nom
            this.dose = newdose;                      // Assigne le dosage
            this.type = newtype;                      // Assigne le type
        }                                             // Fin du constructeur
    }
}