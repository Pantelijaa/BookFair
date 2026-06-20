using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.Views.Manager.Windows;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.IO;

namespace CommunityHub.Ui.Services
{
    public class AssemblyPrintService : IAssemblyPrintService
    {
        private readonly IAssemblyService _assemblyService;
        private readonly IBuildingService _buildingService;

        public AssemblyPrintService(IAssemblyService assemblyService, IBuildingService buildingService)
        {
            _assemblyService = assemblyService;
            _buildingService = buildingService;
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public void GenerateAndPreview(long buildingId, DateTime dateFrom, DateTime dateTo)
        {
            // ---------------------------------------------------------------
            // TODO: Pozvati metodu GetAssembliesForBuildingInRange iz IAssemblyService.
            // Metoda treba da bude dodata u IAssemblyService sa potpisom:
            //     List<AssemblyDto> GetAssembliesForBuildingInRange(long buildingId, DateTime from, DateTime to)
            // i implementirana u AssemblyService.cs u Application sloju.
            // ---------------------------------------------------------------
            List<AssemblyDto> assemblies = _assemblyService.GetAssembliesForBuildingInRange(
                buildingId, dateFrom, dateTo);

            BuildingDto building = _buildingService.GetById(buildingId);

            byte[] pdfBytes = BuildPdf(building, assemblies, dateFrom, dateTo);
            string outputPath = SaveToTempFile(pdfBytes, building);

            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                var previewWindow = new AssemblyReportPreviewWindow(outputPath);
                previewWindow.Show();
            });
        }


        private static byte[] BuildPdf(
            BuildingDto building,
            List<AssemblyDto> assemblies,
            DateTime dateFrom,
            DateTime dateTo)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                    page.Header().Column(col =>
                    {
                        col.Item()
                           .BorderBottom(1)
                           .BorderColor(Colors.Grey.Darken2)
                           .PaddingBottom(10)
                           .Column(inner =>
                           {
                               inner.Item()
                                    .Text("IZVEŠTAJ SKUPŠTINE STANARA")
                                    .Bold()
                                    .FontSize(18);

                               inner.Item().Height(6);

                               inner.Item().Text(txt =>
                               {
                                   txt.Span("Zgrada: ").SemiBold();
                                   txt.Span($"{building.Street} {building.StreetNumber}, {building.NeighborhoodName}");
                               });

                               inner.Item().Text(txt =>
                               {
                                   txt.Span("Period: ").SemiBold();
                                   txt.Span($"{dateFrom:dd.MM.yyyy.} – {dateTo:dd.MM.yyyy.}");
                               });

                               inner.Item().Height(4);

                               inner.Item().Text(txt =>
                               {
                                   txt.Span("Ukupno skupština u periodu: ").SemiBold();
                                   txt.Span((assemblies?.Count ?? 0).ToString());
                               });
                           });
                    });

                    page.Content().PaddingTop(15).Column(col =>
                    {
                        if (assemblies == null || assemblies.Count == 0)
                        {
                            col.Item()
                               .PaddingTop(20)
                               .AlignCenter()
                               .Text("Nema skupština u izabranom periodu.")
                               .Italic()
                               .FontColor(Colors.Grey.Medium);
                            return;
                        }

                        foreach (var assembly in assemblies)
                        {
                            col.Item().Element(c => RenderAssemblyCard(c, assembly));
                            col.Item().Height(15);
                        }
                    });

                    page.Footer()
                        .BorderTop(1)
                        .BorderColor(Colors.Grey.Lighten2)
                        .PaddingTop(6)
                        .Row(row =>
                        {
                            row.RelativeItem()
                               .Text($"Generisano: {DateTime.Now:dd.MM.yyyy. HH:mm}")
                               .FontSize(9)
                               .FontColor(Colors.Grey.Medium);

                            row.AutoItem().Text(txt =>
                            {
                                txt.CurrentPageNumber().FontSize(9).FontColor(Colors.Grey.Medium);
                                txt.Span(" / ").FontSize(9).FontColor(Colors.Grey.Medium);
                                txt.TotalPages().FontSize(9).FontColor(Colors.Grey.Medium);
                            });
                        });
                });
            }).GeneratePdf();
        }

        private static void RenderAssemblyCard(IContainer container, AssemblyDto assembly)
        {
            container
                .Border(1)
                .BorderColor(Colors.Grey.Lighten1)
                .Padding(12)
                .Column(col =>
                {
                    // Zaglavlje kartice: datum + status badge
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Text(
                            assembly.ScheduledTime.ToString("dd.MM.yyyy. HH:mm"))
                            .Bold().FontSize(13);

                        row.AutoItem()
                           .Background(StatusColor(assembly.Status))
                           .Padding(4)
                           .Text(assembly.Status)
                           .FontSize(10)
                           .FontColor(Colors.White);
                    });

                    col.Item().Height(4);

                    col.Item().Text(txt =>
                    {
                        txt.Span("Adresa: ").SemiBold();
                        txt.Span(assembly.HeldAtAddress);
                    });

                    col.Item().Height(8);

                    // Teme skupštine
                    if (assembly.InitalThemes?.Count > 0)
                    {
                        col.Item().Text("Teme skupštine:").SemiBold();
                        foreach (var theme in assembly.InitalThemes)
                            col.Item().PaddingLeft(10).Text($"• {theme.Description}");
                        col.Item().Height(6);
                    }

                    // Odobrene predložene teme
                    var approvedSuggested = assembly.SuggestedThemes?
                        .Where(t => t.IsApproved).ToList();

                    if (approvedSuggested?.Count > 0)
                    {
                        col.Item().Text("Dodatne teme (odobrene):").SemiBold();
                        foreach (var theme in approvedSuggested)
                            col.Item().PaddingLeft(10).Text($"• {theme.Description}");
                        col.Item().Height(6);
                    }

                    // Prisustvo stanara
                    col.Item().Text("Prisustvo stanara:").SemiBold();
                    col.Item().Height(4);

                    if (assembly.ApartmentResponses?.Count > 0)
                    {
                        int attended = assembly.ApartmentResponses.Count(r => r.HasAccepted);
                        int total = assembly.TotalApartments > 0
                            ? assembly.TotalApartments
                            : assembly.ApartmentResponses.Count;

                        col.Item().Text(txt =>
                        {
                            txt.Span("Prisustvovalo: ").SemiBold();
                            txt.Span($"{attended} / {total} stanova");
                        });

                        col.Item().Height(6);

                        // Tabela prisustva
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(3);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Grey.Lighten3)
                                      .Padding(4).Text("Stan br.").SemiBold();
                                header.Cell().Background(Colors.Grey.Lighten3)
                                      .Padding(4).Text("Prisustvo").SemiBold();
                            });

                            foreach (var r in assembly.ApartmentResponses.OrderBy(x => x.ApartmentNumber))
                            {
                                table.Cell()
                                     .BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2)
                                     .Padding(4)
                                     .Text($"Stan {r.ApartmentNumber}");

                                table.Cell()
                                     .BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2)
                                     .Padding(4)
                                     .Text(r.HasAccepted ? "✓ Prisustvovao" : "✗ Nije prisustvovao")
                                     .FontColor(r.HasAccepted ? Colors.Green.Medium : Colors.Red.Medium);
                            }
                        });
                    }
                    else
                    {
                        col.Item()
                           .Text("Nema evidentiranih odgovora.")
                           .Italic()
                           .FontColor(Colors.Grey.Medium);
                    }
                });
        }

        private static string StatusColor(string status) => status switch
        {
            "Held" or "Održana"       => Colors.Green.Medium,
            "Scheduled" or "Zakazana" => Colors.Blue.Medium,
            "Cancelled" or "Otkazana" => Colors.Red.Medium,
            _                          => Colors.Grey.Medium
        };


        private static string SaveToTempFile(byte[] pdfBytes, BuildingDto building)
        {
            string safeAddress = $"{building.Street}_{building.StreetNumber}"
                .Replace(" ", "_")
                .Replace("/", "-");

            string fileName = $"Izvestaj_Skupstine_{safeAddress}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "CommunityHub",
                "Izvestaji");

            Directory.CreateDirectory(folder);
            string fullPath = Path.Combine(folder, fileName);
            File.WriteAllBytes(fullPath, pdfBytes);
            return fullPath;
        }
    }
}
