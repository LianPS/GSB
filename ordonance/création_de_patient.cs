using System;
using System.Windows.Forms;
using tools_médecin.Controllers;
using tools_médecin.Models;

namespace liste_patients
{
    // Formulaire patient : création (vide) ou modification (pré-rempli)
    public partial class création_de_patient : Form
    {
        // Patient à modifier ; null = mode création
        private Patient _patientEnCours = null;

        // Mode création
        public création_de_patient()
        {
            InitializeComponent();
        }

        // Mode modification : remplit les champs et renomme le bouton
        public création_de_patient(Patient p)
        {
            InitializeComponent();
            _patientEnCours = p;
            RemplirChamps(p);
            button4_créer1.Text = "Modifier";
        }

        // Copie les infos du patient dans les champs du formulaire
        private void RemplirChamps(Patient p)
        {
            textBox2_nom1.Text = p.Nom;
            textBox1_prenom1.Text = p.Prenom;
            textBox3_ddn.Text = p.DateNaissance.ToString("dd/MM/yyyy");
            textBox7_nds.Text = p.NumeroSecu;
            domainUpDown_sex1.Text = p.Sex;
            textBox4_poid1.Text = p.Poids.ToString();
            textBox5_taille.Text = p.Taille.ToString();
            textBox6_pathologies.Text = p.Patho;
        }

        // Bouton "Créer" / "Modifier" : vérifie la saisie puis enregistre en base
        private void button4_créer1_Click(object sender, EventArgs e)
        {
            // Nom obligatoire
            if (string.IsNullOrWhiteSpace(textBox2_nom1.Text))
            {
                MessageBox.Show("Le nom est obligatoire.", "Validation refusée", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Numéro de sécu : exactement 13 chiffres
            string secu = textBox7_nds.Text.Trim();
            if (secu.Length != 13 || !long.TryParse(secu, out _))
            {
                MessageBox.Show("Le numéro de sécurité sociale doit comporter exactement 13 chiffres.", "Validation refusée", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Reprend le patient existant, ou en crée un nouveau ("??" = si null, prendre la droite)
                Patient p = _patientEnCours ?? new Patient();

                // Copie les champs dans le patient (Parse plante si le format est faux → catch)
                p.Nom = textBox2_nom1.Text;
                p.Prenom = textBox1_prenom1.Text;
                p.DateNaissance = DateTime.Parse(textBox3_ddn.Text);
                p.NumeroSecu = textBox7_nds.Text;
                p.Sex = domainUpDown_sex1.Text;
                p.Poids = double.Parse(textBox4_poid1.Text);
                p.Taille = int.Parse(textBox5_taille.Text);
                p.Patho = textBox6_pathologies.Text;

                // Ajout ou modification en base selon le mode
                PatientController ctrl = new PatientController();

                bool succes;
                if (_patientEnCours == null)
                    succes = ctrl.AjouterPatient(p);
                else
                    succes = ctrl.ModifierPatient(p);

                // Succès : ferme en renvoyant OK (la liste se rafraîchira)
                if (succes)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur d'enregistrement", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void création_de_patient_Load(object sender, EventArgs e)
        {
        }
    }
}
