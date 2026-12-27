using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using RessourcesHumaines.Models;
using RessourcesHumaines.Models.Enums;

namespace RessourcesHumaines.Services
{
    public interface IAttestationPdfService
    {
        byte[] Generer(DemandeAttestation demande, Employe employe);
    }

    // Génération automatique des attestations (travail / salaire) en PDF avec QuestPDF
    public class AttestationPdfService : IAttestationPdfService
    {
        private readonly IConfiguration _config;
        private static readonly CultureInfo Fr = CultureInfo.GetCultureInfo("fr-FR");

        public AttestationPdfService(IConfiguration config) => _config = config;

        public byte[] Generer(DemandeAttestation demande, Employe employe)
        {
            var entreprise = _config["Entreprise:Nom"] ?? "Entreprise";
            var adresse = _config["Entreprise:Adresse"] ?? "";
            var ville = _config["Entreprise:Ville"] ?? "Casablanca";
            var telephone = _config["Entreprise:Telephone"] ?? "";
            var signataire = _config["Entreprise:Directeur"] ?? "Le Responsable RH";

            var estSalaire = demande.Type == TypeAttestation.Salaire;
            var titre = estSalaire ? "ATTESTATION DE SALAIRE" : "ATTESTATION DE TRAVAIL";
            var reference = $"ATT-{DateTime.Now:yyyy}-{demande.Id:D5}";
            var dateJour = DateTime.Now.ToString("dd MMMM yyyy", Fr);
            var bleu = "#1E3A8A";

            var document = QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(11).FontColor(Colors.Grey.Darken4));

                    // En-tête de l'entreprise
                    page.Header().Column(col =>
                    {
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text(entreprise).FontSize(18).Bold().FontColor(bleu);
                                c.Item().Text(adresse).FontSize(9).FontColor(Colors.Grey.Darken1);
                                c.Item().Text($"Tél. : {telephone}").FontSize(9).FontColor(Colors.Grey.Darken1);
                            });
                            row.ConstantItem(170).AlignRight().Column(c =>
                            {
                                c.Item().AlignRight().Text("Direction des Ressources Humaines").FontSize(9).SemiBold();
                                c.Item().AlignRight().Text($"Réf. : {reference}").FontSize(9);
                            });
                        });
                        col.Item().PaddingTop(8).LineHorizontal(2).LineColor(bleu);
                    });

                    page.Content().PaddingVertical(35).Column(col =>
                    {
                        col.Spacing(14);

                        col.Item().AlignCenter().Text(titre).FontSize(20).Bold().FontColor(bleu);
                        col.Item().PaddingBottom(10).AlignCenter().Width(80).LineHorizontal(1).LineColor(Colors.Grey.Medium);

                        col.Item().Text(t =>
                        {
                            t.DefaultTextStyle(s => s.FontSize(12).LineHeight(1.6f));
                            t.Span("Nous soussignés, ");
                            t.Span(entreprise).SemiBold();
                            t.Span(", attestons par la présente que ");
                            t.Span(employe.NomComplet.ToUpper()).Bold();
                            t.Span(" est employé(e) au sein de notre société depuis le ");
                            t.Span(employe.DateEmbauche.ToString("dd MMMM yyyy", Fr)).SemiBold();
                            t.Span(" en qualité de ");
                            t.Span(employe.Poste).SemiBold();
                            t.Span(", au sein du département ");
                            t.Span(employe.Departement?.Nom ?? "-").SemiBold();
                            t.Span(estSalaire ? "." : ", et qu'il (elle) fait toujours partie de nos effectifs à ce jour.");
                        });

                        if (estSalaire)
                        {
                            col.Item().Text(t =>
                            {
                                t.DefaultTextStyle(s => s.FontSize(12).LineHeight(1.6f));
                                t.Span("L'intéressé(e) perçoit un salaire mensuel brut de ");
                                t.Span($"{employe.Salaire.ToString("N2", Fr)} MAD").Bold();
                                t.Span(", soit une rémunération annuelle brute de ");
                                t.Span($"{(employe.Salaire * 12).ToString("N2", Fr)} MAD").Bold();
                                t.Span(".");
                            });
                        }

                        // Récapitulatif
                        col.Item().PaddingTop(6).Background(Colors.Grey.Lighten4).Padding(12).Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.ConstantColumn(150);
                                c.RelativeColumn();
                            });

                            void Ligne(string libelle, string valeur)
                            {
                                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingVertical(5).Text(libelle).SemiBold().FontColor(Colors.Grey.Darken2);
                                table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingVertical(5).Text(valeur);
                            }

                            Ligne("Nom et prénom", employe.NomComplet);
                            Ligne("Matricule", $"EMP-{employe.Id:D4}");
                            Ligne("Poste", employe.Poste);
                            Ligne("Département", employe.Departement?.Nom ?? "-");
                            Ligne("Date d'embauche", employe.DateEmbauche.ToString("dd/MM/yyyy", Fr));
                            if (estSalaire)
                                Ligne("Salaire mensuel brut", $"{employe.Salaire.ToString("N2", Fr)} MAD");
                        });

                        col.Item().Text("Cette attestation est délivrée à l'intéressé(e), sur sa demande, pour servir et valoir ce que de droit.")
                            .FontSize(12).Italic();

                        col.Item().PaddingTop(25).AlignRight().Width(240).Column(s =>
                        {
                            s.Item().Text($"Fait à {ville}, le {dateJour}");
                            s.Item().PaddingTop(6).Text(signataire).SemiBold();
                            s.Item().PaddingTop(45).Text("Signature et cachet").FontSize(9).Italic().FontColor(Colors.Grey.Darken1);
                        });
                    });

                    page.Footer().Column(col =>
                    {
                        col.Item().LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten1);
                        col.Item().PaddingTop(5).AlignCenter().Text(t =>
                        {
                            t.DefaultTextStyle(s => s.FontSize(8).FontColor(Colors.Grey.Darken1));
                            t.Span($"{entreprise} — {adresse} — Document généré automatiquement le {DateTime.Now:dd/MM/yyyy à HH:mm}");
                        });
                    });
                });
            });

            return document.GeneratePdf();
        }
    }
}
