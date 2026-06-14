using System;                                       
using System.Collections.Generic;                
using System.Linq;                                   
using System.Text;                                    
using System.Threading.Tasks;                 

namespace tools_médecin.Models                       
{
    public class Doctor : Person                      // Début de la classe Doctor, qui hérite de la classe Person
    {
        // --- ATTRIBUTS : Données privées de la classe ---
        private string name;                          // Stocke le nom du médecin (privé : accessible uniquement dans cette classe)
        private string firstname;                     // Stocke le prénom du médecin
        private string age;                           // Stocke l'âge du médecin
        private string sex;                           // Stocke le sexe du médecin

        // --- ACCESSEURS : Méthodes pour lire ou modifier les données privées ---
        public string getFirstname() { return firstname; } // Retourne la valeur du prénom
        public string getAge() { return age; }             // Retourne la valeur de l'âge
        public string getSex() { return sex; }             // Retourne la valeur du sexe

        public void setFirstname(string firstname) { this.firstname = firstname; } // Modifie la valeur du prénom
        public void setAge(string age) { this.age = age; }                         // Modifie la valeur de l'âge
        public void setName(string name) { this.name = name; }                     // Modifie la valeur du nom

        // --- CONSTRUCTEURS : Initialisation de l'objet ---
        public Doctor() { }                           // Constructeur vide (par défaut) pour créer un médecin sans infos immédiates
        public Doctor(string newName, string newFirstname, string newAge) // Constructeur avec paramètres pour initialiser les données dès la création
        {
            this.name = newName;                      // Assigne le nom fourni à l'attribut name
            this.firstname = newFirstname;            // Assigne le prénom fourni à l'attribut firstname
            this.age = newAge;                        // Assigne l'âge fourni à l'attribut age
        }                                             // Fin du constructeur
    }                                                 // Fin de la classe Doctor
}                                                     // Fin de l'espace de nom