using System;                                         // Importation des outils de base .NET
using System.Collections.Generic;                     // Importation des outils pour les listes
using System.Linq;                                    // Importation des outils de requêtes sur les collections
using System.Text;                                    // Importation des outils de manipulation de texte
using System.Threading.Tasks;                         // Importation des outils pour la programmation asynchrone

namespace tools_médecin.Models                        // Déclaration de l'espace de nom pour vos modèles de données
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