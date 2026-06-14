using ordonance;
using System;
using System.Windows.Forms;

namespace GSB.Models                                  
{
    internal static class Program                     // Classe statique : c'est le point d'entrée du programme
    {
        /// <summary>
        ///  Point d'entrée principal de l'application.
        /// </summary>
        [STAThread]                                   // Attribut indiquant que l'application utilise un modèle "Single Threaded Apartment" (requis pour les fenêtres Windows)
        static void Main()                            // Méthode Main : première instruction exécutée au lancement
        {
            // Initialise les paramètres de configuration de l'application (DPI, polices, etc.)
            ApplicationConfiguration.Initialize();

            // Lance l'exécution de l'application en ouvrant la fenêtre "Login" comme première interface
            Application.Run(new Login());
        }
    }
}