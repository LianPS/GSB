using GSB.Models;
using System;   
using System.Data;
using System.Windows.Forms;
using tools_médecin.Controllers; 

namespace tools_médecin
{
    public partial class OrdonnanceListForm : Form    // Classe de la fenêtre affichant la liste des ordonnances
    {
        private int _idPatient;                       // Identifiant du patient dont on affiche l'historique
        private OrdonnanceController _ordonnanceCtrl; // Instance du contrôleur pour requêter les données

        public OrdonnanceListForm(int idPatient)      // Constructeur : reçoit l'ID du patient à afficher
        {
            InitializeComponent();                    // Charge les composants graphiques
            _idPatient = idPatient;                   // Stocke l'ID transmis
            _ordonnanceCtrl = new OrdonnanceController(); // Initialise le contrôleur
        }

        public OrdonnanceListForm()                   // Constructeur par défaut
        {
            InitializeComponent();
        }

        // --- CHARGEMENT : Affiche l'historique au démarrage ---
        private void OrdonnanceListForm_Load(object sender, EventArgs e)
        {
            // Récupère les données depuis le contrôleur et lie la grille principale
            dgvOrdonnances.DataSource = _ordonnanceCtrl.ObtenirOrdonnancesParPatient(_idPatient);
        }

        // --- INTERACTION : Affiche le détail d'une ordonnance sélectionnée ---
        private void dgvOrdonnances_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Vérifie si un clic a bien eu lieu sur une ligne valide
            if (e.RowIndex >= 0 && dgvOrdonnances.CurrentRow != null)
            {
                // Récupère l'ID de l'ordonnance dans la cellule correspondante
                int numOrd = Convert.ToInt32(dgvOrdonnances.CurrentRow.Cells["numOrdonnance"].Value);
                // Charge et lie les médicaments de cette ordonnance à la grille du bas
                dgvLignes.DataSource = _ordonnanceCtrl.ObtenirLignesOrdonnance(numOrd);
            }
        }

        // --- MODIFICATION : Ouvre la fenêtre d'édition ---
        private void dgvOrdonnances_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvOrdonnances.CurrentRow != null)
            {
                int numOrd = Convert.ToInt32(dgvOrdonnances.CurrentRow.Cells["numOrdonnance"].Value);

                // Ouvre la fenêtre d'édition en mode modification (ID patient + ID ordonnance)
                using (OrdonnanceEditForm formEdit = new OrdonnanceEditForm(this._idPatient, numOrd))
                {
                    // Si l'utilisateur valide les changements
                    if (formEdit.ShowDialog() == DialogResult.OK)
                    {
                        // Rafraîchit la grille pour afficher les modifications
                        dgvOrdonnances.DataSource = _ordonnanceCtrl.ObtenirOrdonnancesParPatient(_idPatient);
                    }
                }
            }
        }

        // --- CRÉATION : Ouvre la fenêtre pour une nouvelle ordonnance ---
        private void btnNouvelleOrdonnance_Click(object sender, EventArgs e)
        {
            // Ouvre la fenêtre d'édition en mode création (ID patient seul)
            using (OrdonnanceEditForm formEdit = new OrdonnanceEditForm(this._idPatient))
            {
                if (formEdit.ShowDialog() == DialogResult.OK)
                {
                    // Rafraîchit la grille après l'ajout
                    dgvOrdonnances.DataSource = _ordonnanceCtrl.ObtenirOrdonnancesParPatient(_idPatient);
                }
            }
        }

        // --- EXPORT PDF : Génère le document ---
        private void btnEnregistrerPDF_Click(object sender, EventArgs e)
        {
            if (dgvOrdonnances.CurrentRow != null)
            {
                int numOrd = Convert.ToInt32(dgvOrdonnances.CurrentRow.Cells["numOrdonnance"].Value);

                // Configuration de la boîte de dialogue de sauvegarde
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Portable Document Format (*.pdf)|*.pdf"; // Filtre pour les fichiers PDF
                sfd.FileName = $"Ordonnance_{numOrd}.pdf"; // Nom par défaut

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Récupère toutes les données nécessaires pour le PDF
                        DataTable dt = _ordonnanceCtrl.ObtenirDonneesCompletesOrdonnance(numOrd);
                        // Appelle la classe utilitaire pour créer le fichier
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