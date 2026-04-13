using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace CommunityHub.Application.Core.Domain
{
    public class Street
    {
        public long Id {  get; set; }
        public string Name { get; private set; }
        public int StartNumber { get; private set; }
        public int EndNumber { get; private set; }

        public Street(long id, string name, int startNumber, int endNumber)
        {
            Id = id;
            Name = name;
            StartNumber = startNumber;
            EndNumber = endNumber;
        }
        public Street(string name,int startNumber, int endNumber) {
            Id = 0;
            Name = name;
            StartNumber = startNumber;
            EndNumber = endNumber;
        }
        // ✅ DOMENSKI METODI

        public bool ContainsNumber(int houseNumber)
        {
            var (min, max) = NormalizeRange();
            return houseNumber >= min && houseNumber <= max;
        }

        private (int min, int max) NormalizeRange()
        {
            if (StartNumber <= EndNumber)
                return (StartNumber, EndNumber);
            else
                return (EndNumber, StartNumber);
        }

        public static string NormalizeStreetName(string rawStreet)
        {
            if (string.IsNullOrWhiteSpace(rawStreet)) return string.Empty;

            var normalized = rawStreet.Trim().ToLowerInvariant();
            normalized = RemoveDiacritics(normalized);
            normalized = Regex.Replace(normalized, @"\s+", " ");

            return normalized;
        }

        private static string RemoveDiacritics(string text)
        {
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}
