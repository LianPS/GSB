using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data; 
using System.Windows.Forms; 
using MySql.Data.MySqlClient; 
using tools_médecin.Controllers;
using tools_médecin.Models;   
using tools_médecin.DataAccess;

namespace tools_médecin
{
    public partial class OrdonnanceEditForm : Form    // Classe de la fenêtre d'édition d'ordonnance
    {
        // --- VARIABLES ET CONTRÔLEURS ---
        private BindingList<LignePrescription> _lignesLocales = new BindingList<LignePrescription>(); // Liste synchronisée avec le tableau (DGV)
        private PatientController _patientCtrl = new PatientController(); // Contrôleur pour les patients
        private OrdonnanceController _ordonnanceCtrl = new OrdonnanceController(); // Contrôleur pour les ordonnances

        private int _idPatientTransmis;               // ID du patient courant
        private int _numOrdonnanceAModifier = 0;      // 0 = création, >0 = mode modification

        // --- CONSTRUCTEURS ---
        public OrdonnanceEditForm(int idPatient) : this() // Constructeur : Mode Création
        {
            _idPatientTransmis = idPatient;           // Stocke l'ID du patient
        }

        public OrdonnanceEditForm(int idPatient, int numOrdonnance) : this() // Constructeur : Mode Modification
        {
            _idPatientTransmis = idPatient;           // Stocke l'ID du patient
            _numOrdonnanceAModifier = numOrdonnance;  // Stocke l'ID de l'ordonnance
        }

        public OrdonnanceEditForm()                   // Constructeur de base
        {
            InitializeComponent();                    // Initialisation graphique
            dgvLignes.DataSource = _lignesLocales;    // Lie la liste locale au tableau visuel (DataGridView)
            dgvLignes.AllowUserToAddRows = false;     // Empêche l'ajout manuel dans la grille
            dgvLignes.ReadOnly = true;                // Empêche la modification directe dans la grille
            btnAjouterLigne.Click += btnAjouterLigne_Click; // Abonne le clic au gestionnaire
            btnValider.Click += btnValider_Click;     // Abonne le clic de validation
        }

        // --- CHARGEMENT DES DONNÉES ---
        private void OrdonnanceEditForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Charge et lie la liste des patients
                List<Patient> lp = _patientCtrl.ObtenirTousLesPatients();
                comboBox1.DataSource = lp;
                comboBox1.DisplayMember = "Nom";
                comboBox1.ValueMember = "Id";
                comboBox1.SelectedValue = _idPatientTransmis;

                // Charge et lie les médecins depuis la BDD
                DataTable dtMedecins = new DataTable();
                using (MySqlConnection cnx = DbConnexion.Ouvrir())
                {
                    string sql = "SELECT numMedecin, CONCAT('Dr. ', nom) as NomComplet FROM MEDECIN";
                    using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader()) { dtMedecins.Load(reader); }
                    }
                }
                comboBox2.DataSource = dtMedecins;
                comboBox2.DisplayMember = "NomComplet";
                comboBox2.ValueMember = "numMedecin";

                // Charge et lie les médicaments depuis la BDD
                DataTable dtMedicaments = new DataTable();
                using (MySqlConnection cnx = DbConnexion.Ouvrir())
                {
                    string sql = "SELECT codeMedicament, nom FROM MEDICAMENT";
                    using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader()) { dtMedicaments.Load(reader); }
                    }
                }
                cmbMedicament.DataSource = dtMedicaments;
                cmbMedicament.DisplayMember = "nom";
                cmbMedicament.ValueMember = "codeMedicament";

                // Si modification : remplit la grille avec les médicaments existants
                if (_numOrdonnanceAModifier > 0)
                {
                    btnValider.Text = "Modifier";
                    this.Text = "Modification de l'ordonnance n°" + _numOrdonnanceAModifier;
                    DataTable dtLignesExistantes = _ordonnanceCtrl.ObtenirLignesOrdonnance(_numOrdonnanceAModifier);
                    foreach (DataRow row in dtLignesExistantes.Rows)
                    {
                        _lignesLocales.Add(new LignePrescription { Medicament = row["codeMedicament"].ToString(), Posologie = row["posologie"].ToString(), Duree = row["dureeJours"].ToString() });
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Erreur de chargement : " + ex.Message); }
        }

        // --- LOGIQUE MÉTIER ---
        private void btnAjouterLigne_Click(object sender, EventArgs e) // Ajoute un médicament à la liste
        {
            if (cmbMedicament.SelectedValue != null && !string.IsNullOrWhiteSpace(txtPosologie.Text) && !string.IsNullOrWhiteSpace(txtDuree.Text))
            {
                _lignesLocales.Add(new LignePrescription { Medicament = cmbMedicament.SelectedValue.ToString(), Posologie = txtPosologie.Text, Duree = txtDuree.Text });
                txtPosologie.Clear(); txtDuree.Clear(); cmbMedicament.Focus();
            }
            else { MessageBox.Show("Veuillez remplir tous les champs."); }
        }

        private void btnValider_Click(object sender, EventArgs e) // Sauvegarde l'ordonnance
        {
            if (_lignesLocales.Count == 0) { MessageBox.Show("Ajoutez au moins un médicament."); return; }

            Ordonnance ord = new Ordonnance();
            ord.IdPatient = _idPatientTransmis;
            ord.IdMedecin = Convert.ToInt32(comboBox2.SelectedValue);
            ord.DateCommande = DateTime.Now;
            foreach (var ligne in _lignesLocales) { ord.Lignes.Add(ligne); }

            bool resultatExecution = (_numOrdonnanceAModifier > 0) ?
                _ordonnanceCtrl.ModifierOrdonnance(_numOrdonnanceAModifier, ord) :
                _ordonnanceCtrl.AjouterOrdonnance(ord);

            if (resultatExecution) { MessageBox.Show("Succès."); this.DialogResult = DialogResult.OK; this.Close(); }
            else { MessageBox.Show("Erreur critique."); }
        }

        private void btnSupprimerLigne_Click(object sender, EventArgs e) // Supprime une ligne sélectionnée
        {
            if (dgvLignes.SelectedRows.Count > 0)
            {
                LignePrescription ligneSelectionnee = (LignePrescription)dgvLignes.SelectedRows[0].DataBoundItem;
                _lignesLocales.Remove(ligneSelectionnee);
            }
        }
    }
}