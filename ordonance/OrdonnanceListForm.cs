using GSB.Models;
using System;
using System.Data;
using System.Windows.Forms;
using tools_médecin.Controllers;

namespace tools_médecin
{
    // Ordonnances d'un patient : liste en haut, médicaments de l'ordonnance cliquée en bas
    public partial class OrdonnanceListForm : Form
    {
        private int _idPatient;
        private OrdonnanceController _ordonnanceCtrl;

        public OrdonnanceListForm(int idPatient)
        {
            InitializeComponent();
            _idPatient = idPatient;
            _ordonnanceCtrl = new OrdonnanceController();
        }

        // Constructeur vide utilisé par le designer de Visual Studio
        public OrdonnanceListForm()
        {
            InitializeComponent();
        }

        // Au chargement : affiche les ordonnances du patient
        private void OrdonnanceListForm_Load(object sender, EventArgs e)
        {
            // Pas de ligne vide « nouvelle ligne » en bas des grilles : cliquer dessus
            // donnait un numOrdonnance vide (DBNull) et faisait planter Convert.ToInt32
            dgvOrdonnances.AllowUserToAddRows = false;
            dgvOrdonnances.ReadOnly = true;
            dgvLignes.AllowUserToAddRows = false;
            dgvLignes.ReadOnly = true;

            dgvOrdonnances.DataSource = _ordonnanceCtrl.ObtenirOrdonnancesParPatient(_idPatient);
        }

        // Clic sur une ordonnance : affiche ses médicaments en bas
        private void dgvOrdonnances_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvOrdonnances.CurrentRow != null)
            {
                int numOrd = Convert.ToInt32(dgvOrdonnances.CurrentRow.Cells["numOrdonnance"].Value);
                dgvLignes.DataSource = _ordonnanceCtrl.ObtenirLignesOrdonnance(numOrd);
            }
        }

        // Double-clic sur une ordonnance : ouvre la fenêtre de modification
        private void dgvOrdonnances_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvOrdonnances.CurrentRow != null)
            {
                int numOrd = Convert.ToInt32(dgvOrdonnances.CurrentRow.Cells["numOrdonnance"].Value);

                using (OrdonnanceEditForm formEdit = new OrdonnanceEditForm(this._idPatient, numOrd))
                {
                    if (formEdit.ShowDialog() == DialogResult.OK)
                    {
                        dgvOrdonnances.DataSource = _ordonnanceCtrl.ObtenirOrdonnancesParPatient(_idPatient);
                    }
                }
            }
        }

        // Bouton "Nouvelle ordonnance" : ouvre la fenêtre de création
        private void btnNouvelleOrdonnance_Click(object sender, EventArgs e)
        {
            using (OrdonnanceEditForm formEdit = new OrdonnanceEditForm(this._idPatient))
            {
                if (formEdit.ShowDialog() == DialogResult.OK)
                {
                    dgvOrdonnances.DataSource = _ordonnanceCtrl.ObtenirOrdonnancesParPatient(_idPatient);
                }
            }
        }

        // Bouton "PDF" : demande où enregistrer, puis génère le PDF de l'ordonnance sélectionnée
        private void btnEnregistrerPDF_Click(object sender, EventArgs e)
        {
            if (dgvOrdonnances.CurrentRow != null)
            {
                int numOrd = Convert.ToInt32(dgvOrdonnances.CurrentRow.Cells["numOrdonnance"].Value);

                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Portable Document Format (*.pdf)|*.pdf";
                sfd.FileName = $"Ordonnance_{numOrd}.pdf";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        DataTable dt = _ordonnanceCtrl.ObtenirDonneesCompletesOrdonnance(numOrd);
                        OrdonnancePdf.Generer(dt, sfd.FileName);

                        MessageBox.Show("Fichier enregistré avec succès sous : " + sfd.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur : " + ex.Message);
                    }
                }
            }
        }
    }
}
