using System;                                       
using System.Data;                                 
using System.IO;                               
using QuestPDF.Fluent;                              
using QuestPDF.Helpers;                           
using QuestPDF.Infrastructure;

namespace GSB.Models                              
{
    public class OrdonnancePdf                        // Classe utilitaire pour générer le PDF
    {
        // --- MÉTHODE PRINCIPALE : GENERER ---
        public static void Generer(DataTable donnees, string cheminFichier) // Prend les données et le chemin de sortie
        {
            // Définit la licence communautaire (requise par QuestPDF)
            QuestPDF.Settings.License = LicenseType.Community;

            // Vérifie s'il y a des données, sinon arrête la méthode
            if (donnees.Rows.Count == 0) return;
            DataRow infos = donnees.Rows[0];          // Récupère les infos du patient/médecin sur la première ligne

            // Création du document via l'API fluide
            Document.Create(container =>
            {
                container.Page(page =>                // Définit une page
                {
                    page.Size(PageSizes.A4);          // Taille A4
                    page.Margin(2, Unit.Centimetre);  // Marges
                    page.PageColor(Colors.White);     // Fond blanc
                    page.DefaultTextStyle(x => x.FontSize(11).FontFamily(Fonts.Arial)); // Police par défaut

                    // 1. EN-TÊTE : Médecin et Clinique
                    page.Header().Row(row =>          // Ligne d'en-tête
                    {
                        row.RelativeItem().Column(col => // Colonne gauche
                        {
                            col.Item().Text($"Dr. {infos["medecinNom"]}").FontSize(16).SemiBold().FontColor(Colors.Blue.Medium);
                            col.Item().Text($"{infos["specialite"]}").Italic();
                            col.Item().Text($"RPPS : {infos["numeroRPPS"]}");
                        });

                        row.RelativeItem().AlignRight().Column(col => // Colonne droite
                        {
                            col.Item().Text("CLINIQUE GSB").FontSize(14).Bold();
                            col.Item().Text(DateTime.Now.ToShortDateString());
                        });
                    });

                    // 2. CORPS : Informations Patient et Tableau
                    page.Content().PaddingVertical(1, Unit.Centimetre).Column(col =>
                    {
                        // Bloc Patient (gris clair pour la mise en évidence)
                        col.Item().Background(Colors.Grey.Lighten4).Padding(10).Column(c =>
                        {
                            c.Item().Text($"Patient : {infos["patientNom"]} {infos["patientPrenom"]}").SemiBold();
                            c.Item().Text($"Né(e) le : {Convert.ToDateTime(infos["dateNaissance"]).ToShortDateString()}");
                            c.Item().Text($"N° Sécu : {infos["numeroSecu"]}");
                        });

                        col.Item().PaddingTop(1, Unit.Centimetre).Text("Prescription :").Underline().Bold();

                        // Tableau des médicaments
                        col.Item().PaddingTop(0.5f, Unit.Centimetre).Table(table =>
                        {
                            table.ColumnsDefinition(columns => // Définition des 3 colonnes
                            {
                                columns.RelativeColumn(3); // Largeur col 1
                                columns.RelativeColumn(2); // Largeur col 2
                                columns.RelativeColumn(1); // Largeur col 3
                            });

                            table.Header(header => // Titres des colonnes
                            {
                                header.Cell().Element(CellStyle).Text("Médicament").Bold();
                                header.Cell().Element(CellStyle).Text("Posologie").Bold();
                                header.Cell().Element(CellStyle).Text("Durée").Bold();

                                static IContainer CellStyle(IContainer container) // Style des cellules titres
                                {
                                    return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black);
                                }
                            });

                            // Boucle pour remplir le tableau avec les médicaments
                            foreach (DataRow row in donnees.Rows)
                            {
                                table.Cell().Element(PaddingStyle).Text(row["medicamentNom"].ToString());
                                table.Cell().Element(PaddingStyle).Text(row["posologie"].ToString());
                                table.Cell().Element(PaddingStyle).Text(row["dureeJours"].ToString() + " jours");

                                static IContainer PaddingStyle(IContainer container) // Style interne des cellules
                                {
                                    return container.PaddingVertical(5);
                                }
                            }
                        });
                    });

                    // 3. PIED DE PAGE
                    page.Footer().AlignCenter().Column(f => {
                        f.Item().LineHorizontal(1);
                        f.Item().PaddingTop(5).Text(x =>
                        {
                            x.Span("Document informatisé généré par GSB - Page ");
                            x.CurrentPageNumber();
                        });
                    });
                });
            })
            .GeneratePdf(cheminFichier);              // Exécute la génération du fichier

            // --- OUVERTURE AUTO DU FICHIER ---
            try
            {
                System.Diagnostics.ProcessStartInfo psi = new System.Diagnostics.ProcessStartInfo(cheminFichier) { UseShellExecute = true };
                System.Diagnostics.Process.Start(psi); // Ouvre le PDF avec le logiciel par défaut
            }
            catch (Exception ex)
            {
                throw new Exception("Le PDF a été créé mais n'a pas pu être ouvert : " + ex.Message);
            }
        }
    }
}