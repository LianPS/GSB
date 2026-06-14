using MySql.Data.MySqlClient; // Importation des outils nécessaires pour communiquer avec MySQL

namespace tools_médecin.DataAccess // Déclaration de l'espace de nom dédié à l'accès aux données
{
    public static class DbConnexion // Classe statique : elle n'a pas besoin d'être instanciée pour être utilisée
    {
        // --- CONSTANTES DE CONFIGURATION ---
        // Définition des paramètres de connexion à la base de données
        private const string SERVEUR = "localhost"; // Adresse du serveur de base de données
        private const string PORT = "3306"; // Port
        private const string BASE_DE_DONNEES = "gsb_ordonnances"; // Nom de la base de données cible
        private const string UTILISATEUR = "gsb"; // Nom de l'utilisateur autorisé
        private const string MOT_DE_PASSE = "gsbpass"; // Mot de passe correspondant à l'utilisateur

        // --- CHAÎNE DE CONNEXION ---
        // Construction de la chaîne formatée utilisée par le connecteur MySQL
        private static readonly string CHAINE_CONNEXION =
            $"Server={SERVEUR};Port={PORT};Database={BASE_DE_DONNEES};Uid={UTILISATEUR};Pwd={MOT_DE_PASSE};"; // Assemblage des paramètres en une seule chaîne

        // --- MÉTHODE D'OUVERTURE ---
        // Fonction publique qui crée et ouvre une connexion à la base de données
        public static MySqlConnection Ouvrir() // Retourne un objet MySqlConnection prêt à l'emploi
        {
            MySqlConnection cnx = new MySqlConnection(CHAINE_CONNEXION); // Initialise une nouvelle connexion avec la chaîne configurée
            cnx.Open(); // Ouvre physiquement le canal de communication avec la base de données
            return cnx; // Retourne l'objet connexion ouvert pour utilisation par le contrôleur
        }
    }
}