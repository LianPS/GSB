using liste_patients;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using tools_médecin;
using tools_médecin.Controllers;
using tools_médecin.Models;

namespace ordonance
{
    public partial class PatientListForm : Form       // Classe de la fenêtre principale de gestion des patients
    {
        private readonly PatientController _controller; // Contrôleur dédié à la manipulation des patients

        public PatientListForm()                      // Constructeur de la fenêtre
        {
            InitializeComponent();                    // Initialise les composants visuels
            _controller = new PatientController();    // Instancie le contrôleur pour gérer les données
        }

        private void liste_patients_Load(object sender, EventArgs e) // Au chargement de la fenêtre
        {
            ActualiserGrille();                       // Charge la liste initiale des patients
        }

        // --- SECTION : GESTION DE L'AFFICHAGE ---

        // Rafraîchit la source de données de la grille principale (DataGridView)
        private void ActualiserGrille()
        {
            try
            {
                List<Patient> lesPatients = _controller.ObtenirTousLesPatients(); // Récupère la liste depuis la BDD

                dgvPatients.DataSource = null;        // Réinitialise la source
                dgvPatients.DataSource = lesPatients; // Associe la liste à la grille

                ConfigurerApparenceGrille();          // Applique le formatage visuel
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur technique : " + ex.Message, "Erreur GSB", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Définit les propriétés visuelles de la grille (colonnes, sélection, lecture seule)
        private void ConfigurerApparenceGrille()
        {
            dgvPatients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // Remplit la largeur de la fenêtre
            dgvPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;    // Sélectionne la ligne entière
            dgvPatients.RowHeadersVisible = false;    // Masque l'en-tête de ligne
            dgvPatients.AllowUserToAddRows = false;   // Interdit l'ajout manuel dans la grille
            dgvPatients.ReadOnly = true;              // Empêche la modification directe dans la cellule

            if (dgvPatients.Columns["Id"] != null) dgvPatients.Columns["Id"].Visible = false; // Masque la colonne technique "Id"
        }

        // --- SECTION : OPÉRATIONS CRUD ---

        // Ouvre le formulaire de création en mode "Nouveau"
        private void button4_créer_Click(object sender, EventArgs e)
        {
            using (création_de_patient formCreer = new création_de_patient())
            {
                if (formCreer.ShowDialog() == DialogResult.OK) // Si la création est validée
                {
                    ActualiserGrille();               // Rafraîchit la liste
                }
            }
        }

        // Ouvre le formulaire de création en mode "Modification" via un double-clic
        private void dgvPatients_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Récupère l'objet Patient lié à la ligne sélectionnée
                Patient patientSelectionne = (Patient)dgvPatients.Rows[e.RowIndex].DataBoundItem;

                using (création_de_patient formEdit = new création_de_patient(patientSelectionne))
                {
                    if (formEdit.ShowDialog() == DialogResult.OK)
                    {
                        ActualiserGrille();           // Rafraîchit la liste après modification
                    }
                }
            }
        }

        // Gère la suppression d'un patient avec confirmation
        private void button_suppr_Click_1(object sender, EventArgs e)
        {
            if (dgvPatients.SelectedRows.Count > 0)
            {
                Patient p = (Patient)dgvPatients.SelectedRows[0].DataBoundItem;

                DialogResult dr = MessageBox.Show($"Voulez-vous vraiment supprimer le patient {p.Nom} ?",
                    "Confirmation GSB", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    try
                    {
                        _controller.SupprimerPatient(p.Id); // Appelle la méthode du contrôleur
                        ActualiserGrille();           // Rafraîchit la grille après suppression
                        MessageBox.Show("Patient supprimé avec succès.");
                    }
                    catch (MySqlException ex)
                    {
                        // Gestion spécifique de l'erreur "clé étrangère" (patient ayant des ordonnances)
                        if (ex.Number == 1451)
                            MessageBox.Show("Impossible de supprimer ce patient car il possède des ordonnances enregistrées.", "Action refusée", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        else
                            MessageBox.Show("Erreur lors de la suppression : " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner une ligne dans le tableau pour la supprimer.");
            }
        }

        // --- SECTION : NAVIGATION ET RECHERCHE ---

        // Ouvre l'historique des ordonnances pour le patient sélectionné
        private void ordonnance_Click(object sender, EventArgs e)
        {
            if (dgvPatients.CurrentRow == null)
            {
                MessageBox.Show("Veuillez d'abord sélectionner un patient", "Action impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idPatient = (int)dgvPatients.CurrentRow.Cells["Id"].Value;

            using (OrdonnanceListForm formOrd = new OrdonnanceListForm(idPatient))
            {
                formOrd.ShowDialog();
            }
        }

        // Filtre la liste des patients en temps réel selon la saisie
        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            string motCle = txtRecherche.Text.Trim();

            if (string.IsNullOrWhiteSpace(motCle))
            {
                ActualiserGrille();                   // Si vide, affiche tout
            }
            else
            {
                dgvPatients.DataSource = null;        // Réinitialise
                dgvPatients.DataSource = _controller.ObtenirPatientsParNom(motCle); // Filtre via le contrôleur
                ConfigurerApparenceGrille();          // Rapplique le style
            }
        }
    }
}