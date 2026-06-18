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
    /// Generiše PDF izveštaj o budžetu kvarta za odabranu kategoriju (I2).
    /// Koristi System.Drawing.Printing i Windows štampač "Microsoft Print to PDF" -
    /// ne zahteva nikakve dodatne NuGet pakete osim System.Drawing.Common.
    /// </summary>
    public static class BudgetPdfReportService
    {
        private const string PdfPrinterName = "Microsoft Print to PDF";

        public static string Generate(
            string districtName,
            BudgetCategoryDto category,
            IEnumerable<DonationDto> donations,
            IEnumerable<DistrictExpenseDto> expenses,
            string outputPath)
        {
            if (!PrinterSettings.InstalledPrinters.Cast<string>()
                    .Any(p => string.Equals(p, PdfPrinterName, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException(
                    "Štampač 'Microsoft Print to PDF' nije pronađen na sistemu. " +
                    "Proverite da li je uključen u Windows postavkama štampača.");
            }

            var donationList = donations.OrderBy(d => d.DonatedAt).ToList();
            var expenseList = expenses.OrderBy(e => e.RecordedAt).ToList();

            var dir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            if (File.Exists(outputPath))
                File.Delete(outputPath);

            using var titleFont = new Font("Arial", 18, FontStyle.Bold);
            using var headerFont = new Font("Arial", 13, FontStyle.Bold);
            using var subFont = new Font("Arial", 12, FontStyle.Bold);
            using var normalFont = new Font("Arial", 12, FontStyle.Regular);
            using var smallFont = new Font("Arial", 11, FontStyle.Regular);
            using var blackBrush = new SolidBrush(Color.Black);
            using var grayBrush = new SolidBrush(Color.Gray);
            using var dimGrayBrush = new SolidBrush(Color.DimGray);
            using var greenBrush = new SolidBrush(Color.DarkGreen);
            using var redBrush = new SolidBrush(Color.DarkRed);
            using var lightGrayPen = new Pen(Color.LightGray);
            using var whiteSmokePen = new Pen(Color.WhiteSmoke);

            // Sections: 0 = header+summary, 1 = donations, 2 = expenses
            int section = 0;
            int donationIndex = 0;
            int expenseIndex = 0;

            using var doc = new PrintDocument();
            doc.PrinterSettings.PrinterName = PdfPrinterName;
            doc.PrinterSettings.PrintToFile = true;
            doc.PrinterSettings.PrintFileName = outputPath;
            doc.DocumentName = $"Izvestaj_budzet_{districtName}_{category.Name}";

            doc.PrintPage += (sender, e) =>
            {
                var g = e.Graphics!;
                float margin = 40f;
                float width = e.PageBounds.Width - 2 * margin;
                float y = margin;

                // ── PAGE HEADER (every page) ──────────────────────────────────
                g.DrawString("Izveštaj o budžetu kvarta", titleFont, blackBrush, margin, y);
                y += 32;
                g.DrawString($"Kvart: {districtName}    Kategorija: {category.Name}",
                    normalFont, blackBrush, margin, y);
                y += 22;
                g.DrawString($"Datum generisanja: {DateTime.Now:dd.MM.yyyy HH:mm}",
                    smallFont, grayBrush, margin, y);
                y += 28;
                g.DrawLine(lightGrayPen, margin, y, e.PageBounds.Width - margin, y);
                y += 14;

                // ── SECTION 0: SUMMARY ────────────────────────────────────────
                if (section == 0)
                {
                    g.DrawString("Pregled budžeta", headerFont, blackBrush, margin, y);
                    y += 24;

                    g.DrawString($"Ukupno prikupljeno:  {category.AmountCollected:N2} RSD",
                        normalFont, greenBrush, margin, y);
                    y += 22;

                    g.DrawString($"Ukupno potrošeno:    {category.AmountSpent:N2} RSD",
                        normalFont, redBrush, margin, y);
                    y += 22;

                    g.DrawString($"Slobodna sredstva:   {category.FreeFunds:N2} RSD",
                        normalFont, category.FreeFunds >= 0 ? greenBrush : redBrush, margin, y);
                    y += 22;

                    g.DrawString($"Broj donacija:  {donationList.Count}    Broj troškova:  {expenseList.Count}",
                        smallFont, dimGrayBrush, margin, y);
                    y += 28;

                    g.DrawLine(lightGrayPen, margin, y, e.PageBounds.Width - margin, y);
                    y += 14;

                    section = 1; // advance to donations section
                }

                // ── SECTION 1: DONATIONS ──────────────────────────────────────
                if (section == 1)
                {
                    // Section heading — print only once at start of section
                    if (donationIndex == 0)
                    {
                        float headingHeight = 24 + 22 + 10; // heading + col-header + separator
                        if (y + headingHeight > e.PageBounds.Height - margin)
                        {
                            e.HasMorePages = true;
                            return;
                        }

                        g.DrawString($"Donacije ({donationList.Count})", subFont, blackBrush, margin, y);
                        y += 24;

                        if (donationList.Count == 0)
                        {
                            g.DrawString("Nema donacija za ovu kategoriju.", smallFont, grayBrush, margin, y);
                            y += 22;
                        }
                    }

                    while (donationIndex < donationList.Count)
                    {
                        const float rowHeight = 20f;
                        if (y + rowHeight > e.PageBounds.Height - margin)
                        {
                            e.HasMorePages = true;
                            return;
                        }

                        var d = donationList[donationIndex];
                        g.DrawString(
                            $"{d.DonatedAt:dd.MM.yyyy}    Iznos: {d.Amount:N2} RSD    Kategorija: {d.CategoryName}",
                            smallFont, blackBrush, margin, y);
                        y += rowHeight;

                        g.DrawLine(whiteSmokePen, margin, y, e.PageBounds.Width - margin, y);
                        donationIndex++;
                    }

                    y += 10;
                    g.DrawLine(lightGrayPen, margin, y, e.PageBounds.Width - margin, y);
                    y += 14;
                    section = 2; // advance to expenses section
                }

                // ── SECTION 2: EXPENSES ───────────────────────────────────────
                if (section == 2)
                {
                    // Section heading — print only once at start of section
                    if (expenseIndex == 0)
                    {
                        float headingHeight = 24f;
                        if (y + headingHeight > e.PageBounds.Height - margin)
                        {
                            e.HasMorePages = true;
                            return;
                        }

                        g.DrawString($"Troškovi ({expenseList.Count})", subFont, blackBrush, margin, y);
                        y += 24;

                        if (expenseList.Count == 0)
                        {
                            g.DrawString("Nema troškova za ovu kategoriju.", smallFont, grayBrush, margin, y);
                            y += 22;
                        }
                    }

                    while (expenseIndex < expenseList.Count)
                    {
                        var ex = expenseList[expenseIndex];

                        float blockHeight = 20f; // main row
                        if (!string.IsNullOrWhiteSpace(ex.Description)) blockHeight += 20f;
                        blockHeight += 4f; // separator

                        if (y + blockHeight > e.PageBounds.Height - margin)
                        {
                            e.HasMorePages = true;
                            return;
                        }

                        g.DrawString(
                            $"{ex.RecordedAt:dd.MM.yyyy}    Iznos: {ex.Amount:N2} RSD    Kategorija: {ex.CategoryName}",
                            smallFont, blackBrush, margin, y);
                        y += 20;

                        if (!string.IsNullOrWhiteSpace(ex.Description))
                        {
                            var desc = ex.Description.Length > 180
                                ? ex.Description[..180] + "..."
                                : ex.Description;
                            g.DrawString(desc, smallFont, dimGrayBrush,
                                new RectangleF(margin, y, width, 20));
                            y += 20;
                        }

                        g.DrawLine(whiteSmokePen, margin, y, e.PageBounds.Width - margin, y);
                        y += 4;

                        expenseIndex++;
                    }
                }

                e.HasMorePages = false;
            };

            doc.Print();
            return outputPath;
        }
    }
}