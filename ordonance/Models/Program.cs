using ordonance;
using System;
using System.Windows.Forms;

namespace GSB.Models
{
    // Point de départ de l'application
    internal static class Program
    {
        // Lance l'appli en ouvrant la fenêtre de connexion
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Login());
        }
    }
}
