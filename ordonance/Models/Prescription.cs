using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSB.Models                            
{
    // --- CLASSE PRESCRIPTION ---
    // Cette classe définit les caractéristiques d'une prescription médicale
    internal class Prescription                     // Déclaration de la classe (accessible uniquement au sein du projet)
    {
        // --- ATTRIBUTS : Données privées encapsulées ---
        private string name;                          // Nom du médicament prescrit
        private string dose;                          // Dosage du médicament
        private string type;                          // Type ou catégorie du médicament

        // --- ACCESSEURS : Méthodes publiques pour lire les données ---
        public string getname() { return name; }      // Retourne le nom du médicament
        public string getdose() { return dose; }      // Retourne le dosage
        public string gettype() { return type; }      // Retourne le type

        // --- MUTATEURS : Méthodes publiques pour modifier les données ---
        public void setname(string name) { this.name = name; } // Modifie le nom du médicament
        public void setdose(string dose) { this.dose = dose; } // Modifie le dosage
        public void settype(string type) { this.type = type; } // Modifie le type de médicament

        // --- CONSTRUCTEURS : Initialisation de l'objet ---
        public Prescription() { }                     // Constructeur vide (par défaut)

        public Prescription(string newtype, string newname, string newdose) // Constructeur avec paramètres
        {
            this.name = newname;                      // Assigne le nom fourni à l'attribut name
            this.dose = newdose;                      // Assigne le dosage fourni à l'attribut dose
            this.type = newtype;                      // Assigne le type fourni à l'attribut type
        }                         
    }                     
}                                