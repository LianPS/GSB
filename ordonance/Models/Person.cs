using System;                                         
using System.Collections.Generic;                   
using System.Linq;                                   
using System.Text;                                   
using System.Threading.Tasks;                         

namespace tools_médecin.Models                        
{
    // --- CLASSE PERSON ---
    // Cette classe sert de base (classe mère) pour d'autres objets comme 'Doctor' ou 'Patient'
    public class Person
    {
        // --- ATTRIBUTS : Données privées encapsulées ---
        private string name;                          // Nom de la personne
        private string firstname;                     // Prénom de la personne
        private string age;                           // Âge de la personne
        private string sex;                           // Sexe de la personne

        // --- ACCESSEURS : Méthodes publiques pour lire les données ---
        public string getFirstname() { return firstname; } // Retourne le prénom
        public string getAge() { return age; }             // Retourne l'âge
        public string getSex() { return sex; }             // Retourne le sexe

        // --- MUTATEURS : Méthodes publiques pour modifier les données ---
        public void setFirstname(string firstname) { this.firstname = firstname; } // Modifie le prénom
        public void setAge(string age) { this.age = age; }                         // Modifie l'âge
        public void setName(string name) { this.name = name; }                     // Modifie le nom

        // --- CONSTRUCTEURS : Initialisation de l'objet ---
        public Person() { }                           // Constructeur vide par défaut

        public Person(string newName, string newFirstname, string newAge) // Constructeur avec paramètres
        {
            this.name = newName;                      // Assigne le nom
            this.firstname = newFirstname;            // Assigne le prénom
            this.age = newAge;                        // Assigne l'âge
        }                                             
    }                                                 
}                                                   