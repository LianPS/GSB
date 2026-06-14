using liste_patients;                                 // Importation de l'espace de nom pour la fenêtre d'inscription
using System;                                         // Importation des outils de base .NET
using System.Windows.Forms;                           // Importation des outils pour l'interface graphique (WinForms)
using tools_médecin.Controllers;                      // Importation du contrôleur d'authentification

namespace ordonance                                   // Espace de nom de l'application
{
    public partial class Login : Form                 // Début de la classe Login héritée de Form
    {
        // Instancie le contrôleur d'authentification pour vérifier les identifiants
        private AuthController _authCtrl = new AuthController(); 

        public Login()                                // Constructeur de la fenêtre
        {
            InitializeComponent();                    // Initialise les éléments visuels de la fenêtre
        }

        // --- MÉTHODE : CLIC SUR BOUTON CONNEXION ---
        private void buttonLogin_Click(object sender, EventArgs e) 
        {
            // --- VALIDATION : Vérifie si les champs sont vides ---
            if (string.IsNullOrWhiteSpace(textBox_email.Text) || string.IsNullOrWhiteSpace(textBox_pswrd.Text))
            {
                // Affiche une alerte si des champs sont manquants
                MessageBox.Show("Veuillez remplir les champs.", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;                               // Arrête la procédure de connexion
            }

            // --- AUTHENTIFICATION : Transmission au contrôleur ---
            // Appelle la méthode Authentifier du contrôleur pour vérifier en base de données
            if (_authCtrl.Authentifier(textBox_email.Text, textBox_pswrd.Text)) 
            {
                PatientListForm ordonance = new PatientListForm(); // Crée la fenêtre principale après connexion

                // Définit une action à la fermeture de la liste pour fermer toute l'application
                ordonance.FormClosed += (s, args) => this.Close(); 

                ordonance.Show();                     // Affiche la liste des patients
                this.Hide();                          // Masque la fenêtre de connexion
            }
            else                                      // Si l'authentification échoue
            {
                // Affiche un message d'erreur d'accès
                MessageBox.Show("Identifiant RPPS ou mot de passe incorrect.", "Échec d'authentification", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- MÉTHODE : CLIC SUR INSCRIPTION ---
        private void button_sin_Click(object sender, EventArgs e) 
        {
            Inscription ordonance = new Inscription(); // Crée l'instance de la fenêtre d'inscription

            // Définit une action pour réafficher la fenêtre de login quand l'inscription est fermée
            ordonance.FormClosed += (s, args) => this.Show(); 

            ordonance.Show();                         // Affiche la fenêtre d'inscription
            this.Hide();                              // Masque la fenêtre de connexion
        }

        private void Login_Load(object sender, EventArgs e) // Action au chargement de la fenêtre
        {

        }
    }
}