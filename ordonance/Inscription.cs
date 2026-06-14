using ordonance;  
using System;   
using System.Collections.Generic;  
using System.ComponentModel; 
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace liste_patients 
{
    public partial class Inscription : Form           // Début de la classe de la fenêtre, héritée de Form
    {
        public Inscription()                          // Constructeur de la fenêtre
        {
            InitializeComponent();                    // Charge tous les éléments visuels (champs, boutons)
        }

        private void label3_Click(object sender, EventArgs e) // Gestionnaire d'événement pour un clic sur un label
        {
        }

        // --- MÉTHODE : CLIC SUR CRÉER COMPTE ---
        private void button1_creataccount_Click(object sender, EventArgs e) // Action déclenchée par le bouton d'inscription
        {
            // --- VALIDATION : Vérifie que les champs obligatoires ne sont pas vides ---
            if (string.IsNullOrWhiteSpace(textBox1_email1.Text) || // Vérifie si l'email est vide
                string.IsNullOrWhiteSpace(textBox2_pasworld1.Text) || // Vérifie si le mot de passe est vide
                string.IsNullOrWhiteSpace(textBox3_confirme_pasworld.Text)) // Vérifie si la confirmation est vide
            {
                // Affiche un message d'avertissement à l'utilisateur
                MessageBox.Show("Veuillez remplir les champs email et mot de passe.", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;                               // Arrête la méthode ici si des champs sont vides
            }

            // --- NAVIGATION : Passage vers la page de connexion ---
            Login ordonance = new Login();            // Crée une instance de la fenêtre de connexion
            ordonance.Show();                         // Affiche la fenêtre de connexion

            this.Hide();                              // Cache la fenêtre actuelle (Inscription) au lieu de la fermer
        }

        private void Inscription_Load(object sender, EventArgs e) // Action déclenchée au chargement de la fenêtre
        {
        }
    }
}