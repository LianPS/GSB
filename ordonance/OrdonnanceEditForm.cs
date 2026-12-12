using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using tools_médecin.Controllers;
using tools_médecin.Models;

namespace tools_médecin
{
    // Création ou modification d'une ordonnance
    public partial class OrdonnanceEditForm : Form
    {
        // Médicaments ajoutés (pas encore en base). BindingList : la grille se met à jour seule.
        private BindingList<LignePrescription> _lignesLocales = new BindingList<LignePrescription>();
        private PatientController _patientCtrl = new PatientController();
        private OrdonnanceController _ordonnanceCtrl = new OrdonnanceController();

        private int _idPatientTransmis;
        // 0 = création, sinon numéro de l'ordonnance à modifier
        private int _numOrdonnanceAModifier = 0;

        // Mode création
        public OrdonnanceEditForm(int idPatient) : this()
        {
            _idPatientTransmis = idPatient;
        }

        // Mode modification
        public OrdonnanceEditForm(int idPatient, int numOrdonnance) : this()
        {
            _idPatientTransmis = idPatient;
            _numOrdonnanceAModifier = numOrdonnance;
        }

        // Constructeur de base (appelé par les deux autres grâce à ": this()")
        public OrdonnanceEditForm()
        {
            InitializeComponent();
            dgvLignes.DataSource = _lignesLocales;
            dgvLignes.AllowUserToAddRows = false;
            dgvLignes.ReadOnly = true;
            btnAjouterLigne.Click += btnAjouterLigne_Click;
            btnValider.Click += btnValider_Click;
        }

        // Au chargement : remplit les listes déroulantes, et la grille en mode modification
        private void OrdonnanceEditForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Patients (affiche le nom, renvoie l'Id)
                List<Patient> lp = _patientCtrl.ObtenirTousLesPatients();
                comboBox1.DataSource = lp;
                comboBox1.DisplayMember = "Nom";
                comboBox1.ValueMember = "Id";
                comboBox1.SelectedValue = _idPatientTransmis;

                // Médecins (affiche "Dr. NOM", renvoie numMedecin)
                DataTable dtMedecins = _ordonnanceCtrl.ObtenirListeMedecins();
                comboBox2.DataSource = dtMedecins;
                comboBox2.DisplayMember = "NomComplet";
                comboBox2.ValueMember = "numMedecin";

                // Médicaments (affiche le nom, renvoie le code)
                DataTable dtMedicaments = _ordonnanceCtrl.ObtenirListeMedicaments();
                cmbMedicament.DataSource = dtMedicaments;
                cmbMedicament.DisplayMember = "nom";
                cmbMedicament.ValueMember = "codeMedicament";

                // Mode modification : charge les médicaments déjà enregistrés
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

        // Bouton "Ajouter" : ajoute le médicament choisi à la liste (pas encore en base)
        private void btnAjouterLigne_Click(object sender, EventArgs e)
        {
            //MISSION 4

            // Médicament et posologie obligatoires
            if (cmbMedicament.SelectedValue == null)
            {
                MessageBox.Show("La sélection d'un médicament est obligatoire.", "Validation refusée", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPosologie.Text))
            {
                MessageBox.Show("La saisie d'une posologie est obligatoire.", "Validation refusée", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _lignesLocales.Add(new LignePrescription
            {
                Medicament = cmbMedicament.SelectedValue.ToString(),
                Posologie = txtPosologie.Text,
                Duree = txtDuree.Text
            });

            // Vide les champs pour le médicament suivant
            txtPosologie.Clear();
            txtDuree.Clear();
            cmbMedicament.SelectedIndex = -1;
        }

        // Bouton "Valider" : enregistre l'ordonnance (ajout ou modification selon le mode)
        private void btnValider_Click(object sender, EventArgs e)
        {
            if (_lignesLocales.Count == 0) { MessageBox.Show("Ajoutez au moins un médicament."); return; }

            // Prépare l'ordonnance à partir du formulaire
            Ordonnance ord = new Ordonnance();
            ord.IdPatient = _idPatientTransmis;
            ord.IdMedecin = Convert.ToInt32(comboBox2.SelectedValue);
            ord.DateCommande = DateTime.Now;
            foreach (var ligne in _lignesLocales) { ord.Lignes.Add(ligne); }

            bool resultatExecution = (_numOrdonnanceAModifier > 0) ?
                _ordonnanceCtrl.ModifierOrdonnance(_numOrdonnanceAModifier, ord) :
                _ordonnanceCtrl.AjouterOrdonnance(ord);

            // Succès : ferme la fenêtre en renvoyant OK (la liste se rafraîchira)
            if (resultatExecution) { MessageBox.Show("Succès."); this.DialogResult = DialogResult.OK; this.Close(); }
            else { MessageBox.Show("Erreur critique."); }
        }

        // Bouton "Supprimer" : retire le médicament sélectionné de la liste
        private void btnSupprimerLigne_Click(object sender, EventArgs e)
        {
            if (dgvLignes.SelectedRows.Count > 0)
            {
                LignePrescription ligneSelectionnee = (LignePrescription)dgvLignes.SelectedRows[0].DataBoundItem;
                _lignesLocales.Remove(ligneSelectionnee);
            }
        }
    }
}
