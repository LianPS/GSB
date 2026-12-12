using System;
using System.Data;
using System.IO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace GSB.Models
{
    // Génère le PDF d'une ordonnance avec QuestPDF
    public class OrdonnancePdf
    {
        // Crée le PDF à partir des données de l'ordonnance, puis l'ouvre
        public static void Generer(DataTable donnees, string cheminFichier)
        {
            // Licence gratuite obligatoire pour QuestPDF
            QuestPDF.Settings.License = LicenseType.Community;

            // Pas de données : rien à faire. Sinon, la 1re ligne contient les infos patient/médecin
            if (donnees.Rows.Count == 0) return;
            DataRow infos = donnees.Rows[0];

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    // Mise en page : A4, marges 2 cm, Arial 11
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11).FontFamily(Fonts.Arial));

                    // 1. En-tête : médecin à gauche, clinique + date à droite
                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text($"Dr. {infos["medecinNom"]}").FontSize(16).SemiBold().FontColor(Colors.Blue.Medium);
                            col.Item().Text($"{infos["specialite"]}").Italic();
                            col.Item().Text($"RPPS : {infos["numeroRPPS"]}");
                        });

                        row.RelativeItem().AlignRight().Column(col =>
                        {
                            col.Item().Text("CLINIQUE GSB").FontSize(14).Bold();
                            col.Item().Text(DateTime.Now.ToShortDateString());
                        });
                    });

                    // 2. Contenu : encadré patient puis tableau des médicaments
                    page.Content().PaddingVertical(1, Unit.Centimetre).Column(col =>
                    {
                        col.Item().Background(Colors.Grey.Lighten4).Padding(10).Column(c =>
                        {
                            c.Item().Text($"Patient : {infos["patientNom"]} {infos["patientPrenom"]}").SemiBold();
                            c.Item().Text($"Né(e) le : {Convert.ToDateTime(infos["dateNaissance"]).ToShortDateString()}");
                            c.Item().Text($"N° Sécu : {infos["numeroSecu"]}");
                        });

                        col.Item().PaddingTop(1, Unit.Centimetre).Text("Prescription :").Underline().Bold();

                        col.Item().PaddingTop(0.5f, Unit.Centimetre).Table(table =>
                        {
                            // 3 colonnes, largeurs 3 / 2 / 1
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(1);
                            });

                            // Titres des colonnes
                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("Médicament").Bold();
                                header.Cell().Element(CellStyle).Text("Posologie").Bold();
                                header.Cell().Element(CellStyle).Text("Durée").Bold();

                                static IContainer CellStyle(IContainer container)
                                {
                                    return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black);
                                }
                            });

                            // Une ligne par médicament
                            foreach (DataRow row in donnees.Rows)
                            {
                                table.Cell().Element(PaddingStyle).Text(row["medicamentNom"].ToString());
                                table.Cell().Element(PaddingStyle).Text(row["posologie"].ToString());
                                table.Cell().Element(PaddingStyle).Text(row["dureeJours"].ToString() + " jours");

                                static IContainer PaddingStyle(IContainer container)
                                {
                                    return container.PaddingVertical(5);
                                }
                            }
                        });
                    });

                    // 3. Pied de page : trait + numéro de page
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
            .GeneratePdf(cheminFichier);

            // Ouvre le PDF avec le lecteur par défaut de Windows
            try
            {
                System.Diagnostics.ProcessStartInfo psi = new System.Diagnostics.ProcessStartInfo(cheminFichier) { UseShellExecute = true };
                System.Diagnostics.Process.Start(psi);
            }
            catch (Exception ex)
            {
                throw new Exception("Le PDF a été créé mais n'a pas pu être ouvert : " + ex.Message);
            }
        }
    }
}
