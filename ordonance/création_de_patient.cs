using System;    
using System.Windows.Forms; 
using tools_médecin.Controllers;
using tools_médecin.Models;

namespace liste_patients
{
    public partial class création_de_patient : Form  
    {
        private Patient _patientEnCours = null;       // Variable privée pour stocker le patient si on est en mode "Modification"

        public création_de_patient()                  // Constructeur par défaut (utilisé pour créer un NOUVEAU patient)
        {
            InitializeComponent();
        }

        public création_de_patient(Patient p)         // Constructeur avec paramètres (utilisé pour MODIFIER un patient)
        {
            InitializeComponent(); 
            _patientEnCours = p;                      // Garde en mémoire le patient à modifier
            RemplirChamps(p);                         // Appelle la méthode pour remplir les zones de texte avec les données actuelles
            button4_créer1.Text = "Modifier";          // Change le texte du bouton pour indiquer l'action
        }

        private void RemplirChamps(Patient p)         // Méthode pour injecter les données du patient dans les zones de texte
        {
            textBox2_nom1.Text = p.Nom;               // Affiche le nom
            textBox1_prenom1.Text = p.Prenom;         // Affiche le prénom
            textBox3_ddn.Text = p.DateNaissance.ToString("dd/MM/yyyy"); // Affiche la date formatée
            textBox7_nds.Text = p.NumeroSecu;         // Affiche le numéro de sécu
            domainUpDown_sex1.Text = p.Sex;           // Affiche le sexe
            textBox4_poid1.Text = p.Poids.ToString(); // Affiche le poids
            textBox5_taille.Text = p.Taille.ToString(); // Affiche la taille
            textBox6_pathologies.Text = p.Patho;      // Affiche les pathologies
        }

        private void button4_créer1_Click(object sender, EventArgs e) // Action lors du clic sur le bouton "Créer" ou "Modifier"
        {
            // --- VALIDATION DU NOM ---
            if (string.IsNullOrWhiteSpace(textBox2_nom1.Text)) // Vérifie si la zone Nom est vide
            {
                MessageBox.Show("Le nom est obligatoire.", "Validation refusée", MessageBoxButtons.OK, MessageBoxIcon.Warning); // Affiche un message d'erreur
                return;                               // Arrête la fonction ici
            }

            // --- VALIDATION DU NUMÉRO DE SÉCURITÉ SOCIALE ---
            string secu = textBox7_nds.Text.Trim();   // Récupère le numéro saisi sans les espaces inutiles
            if (secu.Length != 13 || !long.TryParse(secu, out _)) // Vérifie si c'est bien 13 chiffres
            {
                MessageBox.Show("Le numéro de sécurité sociale doit comporter exactement 13 chiffres.", "Validation refusée", MessageBoxButtons.OK, MessageBoxIcon.Warning); // Affiche une erreur
                return;                               // Arrête la fonction ici
            }

            try                                       // Tente de sauvegarder les informations
            {
                // Si _patientEnCours existe, on le modifie, sinon on en crée un nouveau
                Patient p = _patientEnCours ?? new Patient();

                p.Nom = textBox2_nom1.Text;           // Copie le nom de la zone de texte vers l'objet
                p.Prenom = textBox1_prenom1.Text;     // Copie le prénom
                p.DateNaissance = DateTime.Parse(textBox3_ddn.Text); // Convertit la date saisie en objet DateTime
                p.NumeroSecu = textBox7_nds.Text;     // Copie le numéro de sécu
                p.Sex = domainUpDown_sex1.Text;       // Copie le sexe
                p.Poids = double.Parse(textBox4_poid1.Text); // Convertit le poids en nombre
                p.Taille = int.Parse(textBox5_taille.Text); // Convertit la taille en nombre
                p.Patho = textBox6_pathologies.Text;  // Copie les pathologies

                PatientController ctrl = new PatientController(); // Prépare le contrôleur pour l'action BDD

                bool succes;                          // Variable pour stocker le résultat de l'opération
                if (_patientEnCours == null)          // Si on n'avait pas de patient au départ
                    succes = ctrl.AjouterPatient(p);  // On appelle l'ajout
                else                                  // Sinon
                    succes = ctrl.ModifierPatient(p); // On appelle la modification

                if (succes)                           // Si l'opération en base a réussi
                {
                    this.DialogResult = DialogResult.OK; // Indique à la fenêtre principale que tout est OK
                    this.Close();                     // Ferme la fenêtre
                }
            }
            catch (Exception ex)                      // Si une erreur technique survient (ex: format de date faux)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur d'enregistrement", MessageBoxButtons.OK, MessageBoxIcon.Error); // Affiche l'erreur
            }
        }
        private void création_de_patient_Load(object sender, EventArgs e) // Action au chargement de la fenêtre
        {
        }
    }
}