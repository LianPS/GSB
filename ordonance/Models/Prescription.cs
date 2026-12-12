using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSB.Models
{
    // Une prescription (nom, dosage, type) — pas encore utilisée dans l'appli
    internal class Prescription
    {
        private string name;
        private string dose;
        private string type;

        // Getters
        public string getname() { return name; }
        public string getdose() { return dose; }
        public string gettype() { return type; }

        // Setters
        public void setname(string name) { this.name = name; }
        public void setdose(string dose) { this.dose = dose; }
        public void settype(string type) { this.type = type; }

        // Constructeurs : vide, ou avec type / nom / dosage
        public Prescription() { }

        public Prescription(string newtype, string newname, string newdose)
        {
            this.name = newname;
            this.dose = newdose;
            this.type = newtype;
        }
    }
}
