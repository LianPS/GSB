using liste_patients;
using System;
using System.Windows.Forms;
using tools_médecin.Controllers;

namespace ordonance
{
    // Fenêtre de connexion (première fenêtre au lancement)
    public partial class Login : Form
    {
        private AuthController _authCtrl = new AuthController();

        public Login()
        {
            InitializeComponent();
        }

        // Bouton "login" : vérifie les identifiants puis ouvre la liste des patients
        private void buttonLogin_Click(object sender, EventArgs e)
        {
            // Les deux champs doivent être remplis
            if (string.IsNullOrWhiteSpace(textBox_email.Text) || string.IsNullOrWhiteSpace(textBox_pswrd.Text))
            {
                MessageBox.Show("Veuillez remplir les champs.", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // textBox_email contient en fait le numéro RPPS
            if (_authCtrl.Authentifier(textBox_email.Text, textBox_pswrd.Text))
            {
                // Connexion OK : ouvre la liste des patients et cache le login.
                // Fermer la liste fermera aussi le login, donc l'appli.
                PatientListForm ordonance = new PatientListForm();
                ordonance.FormClosed += (s, args) => this.Close();
                ordonance.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Identifiant RPPS ou mot de passe incorrect.", "Échec d'authentification", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Bouton "créé un compte" : ouvre l'inscription, puis réaffiche le login à sa fermeture
        private void button_sin_Click(object sender, EventArgs e)
        {
            Inscription ordonance = new Inscription();
            ordonance.FormClosed += (s, args) => this.Show();
            ordonance.Show();
            this.Hide();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}
