using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;

namespace CommunityHub.Ui.Services
{
    /// <summary>
    /// Generiše PDF izveštaj o budžetu celog kvarta (I2) - sumarni pregled budžeta,
    /// tabela po kategorijama, i detaljan spisak donacija/troškova grupisan po kategoriji.
    /// Koristi System.Drawing.Printing i Windows štampač "Microsoft Print to PDF" -
    /// ne zahteva nikakve dodatne NuGet pakete osim System.Drawing.Common.
    /// </summary>
    internal class BudgetPdfReportService
    {
        private const string PdfPrinterName = "Microsoft Print to PDF";

        private readonly IBudgetCategoryService _budgetCategoryService;
        private readonly IDonationService _donationService;

        public BudgetPdfReportService(
            IBudgetCategoryService budgetCategoryService,
            IDonationService donationService)
        {
            _budgetCategoryService = budgetCategoryService;
            _donationService = donationService;
        }

        public string Generate(
            string districtName,
            long districtId,
            string outputPath)
        {
            if (!PrinterSettings.InstalledPrinters.Cast<string>()
                    .Any(p => string.Equals(p, PdfPrinterName, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException(
                    "Štampač 'Microsoft Print to PDF' nije pronađen na sistemu. " +
                    "Proverite da li je uključen u Windows postavkama štampača.");
            }

            var categoryList  = _budgetCategoryService.GetCategoriesForDistrict(districtId)
                                    .OrderBy(c => c.Name).ToList();
            var donationList  = _donationService.GetDonationsForDistrict(districtId);
            var expenseList   = _donationService.GetExpensesForDistrict(districtId);

            var donationsByCategory = donationList
                .GroupBy(d => d.CategoryId)
                .ToDictionary(g => g.Key, g => g.OrderBy(d => d.DonatedAt).ToList());

            var expensesByCategory = expenseList
                .GroupBy(ex => ex.CategoryId)
                .ToDictionary(g => g.Key, g => g.OrderBy(ex => ex.RecordedAt).ToList());

            var totalCollected = categoryList.Sum(c => c.AmountCollected);
            var totalSpent     = categoryList.Sum(c => c.AmountSpent);
            var totalFree      = totalCollected - totalSpent;

            var dir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            if (File.Exists(outputPath))
                File.Delete(outputPath);

            using var titleFont     = new Font("Arial", 18, FontStyle.Bold);
            using var headerFont    = new Font("Arial", 13, FontStyle.Bold);
            using var subFont       = new Font("Arial", 12, FontStyle.Bold);
            using var categoryFont  = new Font("Arial", 12, FontStyle.Bold);
            using var normalFont    = new Font("Arial", 12, FontStyle.Regular);
            using var smallFont     = new Font("Arial", 11, FontStyle.Regular);
            using var boldSmallFont = new Font("Arial", 11, FontStyle.Bold);
            using var blackBrush    = new SolidBrush(Color.Black);
            using var grayBrush     = new SolidBrush(Color.Gray);
            using var dimGrayBrush  = new SolidBrush(Color.DimGray);
            using var greenBrush    = new SolidBrush(Color.DarkGreen);
            using var redBrush      = new SolidBrush(Color.DarkRed);
            using var lightGrayPen  = new Pen(Color.LightGray);
            using var whiteSmokePen = new Pen(Color.WhiteSmoke);

            // Sections: 0 = summary, 1 = category totals table, 2 = per-category detail (donations + expenses)
            int section       = 0;
            int categoryIndex = 0; // index into categoryList for section 1 (totals table)

            int detailCategoryIndex = 0; // which category we're detailing in section 2
            int detailDonationIndex = 0; // position within that category's donation list
            int detailExpenseIndex  = 0; // position within that category's expense list
            bool detailHeaderPrinted = false; // whether the current category's heading has been printed

            float colName      = 0f;
            float colCollected = 0.40f;
            float colSpent     = 0.62f;
            float colFree      = 0.84f;

            using var doc = new PrintDocument();
            doc.PrinterSettings.PrinterName  = PdfPrinterName;
            doc.PrinterSettings.PrintToFile  = true;
            doc.PrinterSettings.PrintFileName = outputPath;
            doc.DocumentName = $"Izvestaj_budzet_{districtName}";

            doc.PrintPage += (sender, e) =>
            {
                var g      = e.Graphics!;
                float margin = 40f;
                float width  = e.PageBounds.Width - 2 * margin;
                float y      = margin;

                // ── PAGE HEADER (every page) ──────────────────────────────────
                g.DrawString("Izveštaj o budžetu kvarta", titleFont, blackBrush, margin, y);
                y += 32;
                g.DrawString($"Kvart: {districtName}", normalFont, blackBrush, margin, y);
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

                    g.DrawString($"Ukupno prikupljeno:  {totalCollected:N2} RSD",
                        normalFont, greenBrush, margin, y);
                    y += 22;

                    g.DrawString($"Ukupno potrošeno:    {totalSpent:N2} RSD",
                        normalFont, redBrush, margin, y);
                    y += 22;

                    g.DrawString($"Slobodna sredstva:   {totalFree:N2} RSD",
                        normalFont, totalFree >= 0 ? greenBrush : redBrush, margin, y);
                    y += 22;

                    g.DrawString($"Broj kategorija:  {categoryList.Count}",
                        smallFont, dimGrayBrush, margin, y);
                    y += 28;

                    g.DrawLine(lightGrayPen, margin, y, e.PageBounds.Width - margin, y);
                    y += 14;

                    section = 1;
                }

                // ── SECTION 1: CATEGORY TOTALS TABLE ──────────────────────────
                if (section == 1)
                {
                    if (categoryIndex == 0)
                    {
                        float headingHeight = 24 + 24 + 10;
                        if (y + headingHeight > e.PageBounds.Height - margin)
                        {
                            e.HasMorePages = true;
                            return;
                        }

                        g.DrawString($"Pregled po kategorijama ({categoryList.Count})",
                            subFont, blackBrush, margin, y);
                        y += 26;

                        g.DrawString("Kategorija", boldSmallFont, blackBrush, margin + width * colName, y);
                        g.DrawString("Prikupljeno", boldSmallFont, blackBrush, margin + width * colCollected, y);
                        g.DrawString("Potrošeno", boldSmallFont, blackBrush, margin + width * colSpent, y);
                        g.DrawString("Slobodno", boldSmallFont, blackBrush, margin + width * colFree, y);
                        y += 20;

                        g.DrawLine(lightGrayPen, margin, y, e.PageBounds.Width - margin, y);
                        y += 10;

                        if (categoryList.Count == 0)
                        {
                            g.DrawString("Nema kategorija za ovaj kvart.", smallFont, grayBrush, margin, y);
                            y += 22;
                        }
                    }

                    while (categoryIndex < categoryList.Count)
                    {
                        const float rowHeight = 22f;
                        if (y + rowHeight > e.PageBounds.Height - margin)
                        {
                            e.HasMorePages = true;
                            return;
                        }

                        var c = categoryList[categoryIndex];

                        g.DrawString(c.Name, smallFont, blackBrush, margin + width * colName, y);
                        g.DrawString($"{c.AmountCollected:N2}", smallFont, greenBrush, margin + width * colCollected, y);
                        g.DrawString($"{c.AmountSpent:N2}", smallFont, redBrush, margin + width * colSpent, y);
                        g.DrawString($"{c.FreeFunds:N2}", smallFont,
                            c.FreeFunds >= 0 ? greenBrush : redBrush, margin + width * colFree, y);
                        y += rowHeight;

                        g.DrawLine(whiteSmokePen, margin, y, e.PageBounds.Width - margin, y);

                        categoryIndex++;
                    }

                    const float totalsHeight = 26f;
                    if (y + totalsHeight > e.PageBounds.Height - margin)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    y += 6;
                    g.DrawLine(lightGrayPen, margin, y, e.PageBounds.Width - margin, y);
                    y += 10;

                    g.DrawString("UKUPNO", boldSmallFont, blackBrush, margin + width * colName, y);
                    g.DrawString($"{totalCollected:N2}", boldSmallFont, greenBrush, margin + width * colCollected, y);
                    g.DrawString($"{totalSpent:N2}", boldSmallFont, redBrush, margin + width * colSpent, y);
                    g.DrawString($"{totalFree:N2}", boldSmallFont,
                        totalFree >= 0 ? greenBrush : redBrush, margin + width * colFree, y);
                    y += 30;

                    section = 2;
                }

                // ── SECTION 2: PER-CATEGORY DETAIL (donations + expenses) ─────
                if (section == 2)
                {
                    while (detailCategoryIndex < categoryList.Count)
                    {
                        var category = categoryList[detailCategoryIndex];
                        donationsByCategory.TryGetValue(category.Id, out var catDonations);
                        expensesByCategory.TryGetValue(category.Id, out var catExpenses);
                        catDonations ??= new List<DonationDto>();
                        catExpenses  ??= new List<DistrictExpenseDto>();

                        // Category heading — printed once per category
                        if (!detailHeaderPrinted)
                        {
                            float headingHeight = 26 + 20 + 20;
                            if (y + headingHeight > e.PageBounds.Height - margin)
                            {
                                e.HasMorePages = true;
                                return;
                            }

                            g.DrawString(category.Name, categoryFont, blackBrush, margin, y);
                            y += 24;

                            g.DrawString(
                                $"Donacije: {catDonations.Count}    Troškovi: {catExpenses.Count}",
                                smallFont, dimGrayBrush, margin, y);
                            y += 22;

                            detailHeaderPrinted = true;
                        }

                        // Donations for this category
                        if (detailDonationIndex < catDonations.Count)
                        {
                            if (detailDonationIndex == 0)
                            {
                                float subHeadingHeight = 20f;
                                if (y + subHeadingHeight > e.PageBounds.Height - margin)
                                {
                                    e.HasMorePages = true;
                                    return;
                                }
                                g.DrawString("Donacije:", boldSmallFont, blackBrush, margin, y);
                                y += 20;
                            }

                            while (detailDonationIndex < catDonations.Count)
                            {
                                const float rowHeight = 18f;
                                if (y + rowHeight > e.PageBounds.Height - margin)
                                {
                                    e.HasMorePages = true;
                                    return;
                                }

                                var d = catDonations[detailDonationIndex];
                                g.DrawString(
                                    $"{d.DonatedAt:dd.MM.yyyy}    Iznos: {d.Amount:N2} RSD",
                                    smallFont, blackBrush, margin + 15, y);
                                y += rowHeight;

                                detailDonationIndex++;
                            }

                            y += 6;
                        }

                        // Expenses for this category
                        if (detailExpenseIndex < catExpenses.Count)
                        {
                            if (detailExpenseIndex == 0)
                            {
                                float subHeadingHeight = 20f;
                                if (y + subHeadingHeight > e.PageBounds.Height - margin)
                                {
                                    e.HasMorePages = true;
                                    return;
                                }
                                g.DrawString("Troškovi:", boldSmallFont, blackBrush, margin, y);
                                y += 20;
                            }

                            while (detailExpenseIndex < catExpenses.Count)
                            {
                                var ex = catExpenses[detailExpenseIndex];

                                float blockHeight = 18f;
                                if (!string.IsNullOrWhiteSpace(ex.Description)) blockHeight += 18f;

                                if (y + blockHeight > e.PageBounds.Height - margin)
                                {
                                    e.HasMorePages = true;
                                    return;
                                }

                                g.DrawString(
                                    $"{ex.RecordedAt:dd.MM.yyyy}    Iznos: {ex.Amount:N2} RSD",
                                    smallFont, blackBrush, margin + 15, y);
                                y += 18;

                                if (!string.IsNullOrWhiteSpace(ex.Description))
                                {
                                    var desc = ex.Description.Length > 160
                                        ? ex.Description[..160] + "..."
                                        : ex.Description;
                                    g.DrawString(desc, smallFont, dimGrayBrush,
                                        new RectangleF(margin + 15, y, width - 15, 18));
                                    y += 18;
                                }

                                detailExpenseIndex++;
                            }
                        }

                        if (catDonations.Count == 0 && catExpenses.Count == 0)
                        {
                            const float emptyHeight = 18f;
                            if (y + emptyHeight > e.PageBounds.Height - margin)
                            {
                                e.HasMorePages = true;
                                return;
                            }
                            g.DrawString("Nema donacija ni troškova za ovu kategoriju.",
                                smallFont, grayBrush, margin + 15, y);
                            y += emptyHeight;
                        }

                        // Done with this category — separator and move to next
                        const float sepHeight = 14f;
                        if (y + sepHeight > e.PageBounds.Height - margin)
                        {
                            e.HasMorePages = true;
                            return;
                        }
                        y += 6;
                        g.DrawLine(lightGrayPen, margin, y, e.PageBounds.Width - margin, y);
                        y += 14;

                        // Reset state for next category
                        detailCategoryIndex++;
                        detailDonationIndex = 0;
                        detailExpenseIndex  = 0;
                        detailHeaderPrinted = false;
                    }
                }

                e.HasMorePages = false;
            };

            doc.Print();
            return outputPath;
        }
    }
}