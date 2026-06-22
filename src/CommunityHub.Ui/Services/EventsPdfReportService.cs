using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Ui.Services
{
    /// <summary>
    /// Generiše PDF izveštaj o događajima u kvartu za odabrani vremenski period (I1).
    /// Koristi System.Drawing.Printing i Windows štampač "Microsoft Print to PDF" -
    /// ne zahteva nikakve dodatne NuGet pakete osim System.Drawing.Common.
    /// </summary>
    public static class EventsPdfReportService
    {
        private const string PdfPrinterName = "Microsoft Print to PDF";

        public static string Generate(
            string districtName,
            DateTime periodStart,
            DateTime periodEnd,
            IEnumerable<EventDto> events,
            string outputPath)
        {
            if (!PrinterSettings.InstalledPrinters.Cast<string>()
                    .Any(p => string.Equals(p, PdfPrinterName, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException(
                    "Štampač 'Microsoft Print to PDF' nije pronađen na sistemu. " +
                    "Proverite da li je uključen u Windows postavkama štampača.");
            }

            var filtered = events
                .Where(e => e.Date.Date >= periodStart.Date && e.Date.Date <= periodEnd.Date)
                .OrderBy(e => e.Date)
                .ToList();

            var dir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            if (File.Exists(outputPath))
                File.Delete(outputPath);

            using var titleFont = new Font("Arial", 18, FontStyle.Bold);
            using var headerFont = new Font("Arial", 13, FontStyle.Bold);
            using var normalFont = new Font("Arial", 12, FontStyle.Regular);
            using var smallFont = new Font("Arial", 11, FontStyle.Regular);
            using var blackBrush = new SolidBrush(Color.Black);
            using var grayBrush = new SolidBrush(Color.Gray);
            using var dimGrayBrush = new SolidBrush(Color.DimGray);
            using var lightGrayPen = new Pen(Color.LightGray);
            using var whiteSmokePen = new Pen(Color.WhiteSmoke);

            int eventIndex = 0;

            using var doc = new PrintDocument();
            doc.PrinterSettings.PrinterName = PdfPrinterName;
            doc.PrinterSettings.PrintToFile = true;
            doc.PrinterSettings.PrintFileName = outputPath;
            doc.DocumentName = $"Izvestaj_dogadjaji_{districtName}";

            doc.PrintPage += (sender, e) =>
            {
                var g = e.Graphics!;
                float margin = 40f;
                float width = e.PageBounds.Width - 2 * margin;
                float y = margin;

                // Header se ispisuje samo na prvoj strani
                if (eventIndex == 0)
                {
                    g.DrawString("Izveštaj o događajima u kvartu", titleFont, blackBrush, margin, y);
                    y += 32;

                    g.DrawString($"Kvart: {districtName}", normalFont, blackBrush, margin, y);
                    y += 22;

                    g.DrawString(
                        $"Period: {periodStart:dd.MM.yyyy} - {periodEnd:dd.MM.yyyy}",
                        normalFont, blackBrush, margin, y);
                    y += 22;

                    g.DrawString($"Datum generisanja: {DateTime.Now:dd.MM.yyyy HH:mm}",
                        smallFont, grayBrush, margin, y);
                    y += 24;

                    g.DrawString($"Ukupan broj događaja u periodu: {filtered.Count}",
                        headerFont, blackBrush, margin, y);
                    y += 28;

                    g.DrawLine(lightGrayPen, margin, y, e.PageBounds.Width - margin, y);
                    y += 14;

                    if (filtered.Count == 0)
                    {
                        g.DrawString("Nema događaja u izabranom periodu.", normalFont, grayBrush, margin, y);
                    }
                }

                // Ispis događaja, sa prelaskom na novu stranu po potrebi
                while (eventIndex < filtered.Count)
                {
                    var ev = filtered[eventIndex];

                    string? desc = null;
                    if (!string.IsNullOrWhiteSpace(ev.Description))
                    {
                        desc = ev.Description.Length > 180
                            ? ev.Description[..180] + "..."
                            : ev.Description;
                    }

                    string? itemsText = null;
                    if (ev.RequiredItems != null && ev.RequiredItems.Count > 0)
                    {
                        var items = string.Join(", ", ev.RequiredItems.Select(i =>
                            $"{i.Name} ({(i.IsTaken ? "✓ Već rezervisano" : "Slobodno")})"));
                        itemsText = $"Potrebne stvari: {items}";
                    }

                    const float titleHeight = 20;
                    const float metaHeight = 20;
                    const float orgHeight = 20;

                    // Stvarna visina teksta koji se prelama (umesto fiksnih procena) -
                    // sprečava preklapanje sa narednim događajem kad je opis/lista stavki duža.
                    float itemsHeight = itemsText != null
                        ? g.MeasureString(itemsText, smallFont, (int)width).Height
                        : 0;
                    float descHeight = desc != null
                        ? g.MeasureString(desc, smallFont, (int)width).Height
                        : 0;

                    float blockHeight = titleHeight + metaHeight + orgHeight + itemsHeight + descHeight + 20;

                    if (y + blockHeight > e.PageBounds.Height - margin)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    g.DrawString(ev.Title, headerFont, blackBrush, margin, y);
                    y += titleHeight;

                    g.DrawString(
                        $"Datum: {ev.Date:dd.MM.yyyy}    Vreme: {ev.StartTime:hh\\:mm}    Trajanje: {ev.Duration:hh\\:mm}    Status: {TranslateStatus(ev.Status)}",
                        smallFont, blackBrush, margin, y);
                    y += metaHeight;

                    g.DrawString(
                        $"Organizator: {ev.OrganizerName}    Volonteri: {ev.CurrentVolunteerCount}/{ev.MinVolunteers}",
                        smallFont, blackBrush, margin, y);
                    y += orgHeight;

                    if (itemsText != null)
                    {
                        g.DrawString(itemsText, smallFont, dimGrayBrush,
                            new RectangleF(margin, y, width, itemsHeight));
                        y += itemsHeight;
                    }

                    if (desc != null)
                    {
                        g.DrawString(desc, smallFont, dimGrayBrush,
                            new RectangleF(margin, y, width, descHeight));
                        y += descHeight;
                    }

                    y += 10;
                    g.DrawLine(whiteSmokePen, margin, y, e.PageBounds.Width - margin, y);
                    y += 10;

                    eventIndex++;
                }

                e.HasMorePages = false;
            };

            doc.Print();
            return outputPath;
        }

        private static string TranslateStatus(string status) => status switch
        {
            "Preparation" => "Priprema",
            "Scheduled" => "Zakazan",
            "Cancelled" => "Otkazan",
            "Finished" => "Završen",
            _ => status
        };
    }
}