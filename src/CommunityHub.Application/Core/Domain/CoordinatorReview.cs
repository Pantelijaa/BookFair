namespace CommunityHub.Application.Core.Domain
{
    public class CoordinatorReview
    {
        public long Id { get; private set; }
        public long CitizenId { get; private set; }
        public Citizen Citizen { get; set; }
        public long DistrictId { get; private set; }
        public District District { get; set; }
        public int Rating { get; private set; }
        public string? Explanation { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public int ReportCount { get; private set; }
        public bool IsRemoved { get; private set; }
        public int PrivilegedReportCount { get; private set; }

        private const int MaxReportCount = 10;
        private const int PrivilegedReportThreshold = 5;

        public CoordinatorReview(long id, long citizenId, long districtId, int rating,
            string? explanation, DateTime createdAt, int reportCount, bool isRemoved, int privilegedReportCount)
        {
            Id = id;
            CitizenId = citizenId;
            DistrictId = districtId;
            Rating = rating;
            Explanation = explanation;
            CreatedAt = createdAt;
            ReportCount = reportCount;
            IsRemoved = isRemoved;
            PrivilegedReportCount = privilegedReportCount;
        }

        public CoordinatorReview(long citizenId, long districtId, int rating, string? explanation)
        {
            if (rating < 1 || rating > 5)
                throw new InvalidOperationException("Ocena mora biti između 1 i 5.");

            if (rating < 3 && string.IsNullOrWhiteSpace(explanation))
                throw new InvalidOperationException("Za ocene niže od 3 morate uneti obrazloženje.");

            Id = 0;
            CitizenId = citizenId;
            DistrictId = districtId;
            Rating = rating;
            Explanation = explanation;
            CreatedAt = DateTime.UtcNow;
            ReportCount = 0;
            IsRemoved = false;
            PrivilegedReportCount = 0;
        }

        // SetDistrictId više nije potreban - konstruktor ispravno prima districtId

        // Dodaš još jedno polje u klasu i bazu:

        public void AddReport(CitizenLevel reporterLevel)
        {
            if (IsRemoved) return;

            ReportCount++; // Povećavamo ukupan broj prijava

            // Ako je prijavu poslao VIP, povećavamo i VIP brojač
            bool isPrivileged = reporterLevel == CitizenLevel.DistinguishedCitizen
                             || reporterLevel == CitizenLevel.TrustedCitizen;
            if (isPrivileged)
            {
                PrivilegedReportCount++;
            }

            // Provera uslova za brisanje:
            // Ili imamo 10 bilo kakvih prijava, ILI imamo 5 VIP prijava
            if (ReportCount >= MaxReportCount || PrivilegedReportCount >= PrivilegedReportThreshold)
            {
                IsRemoved = true;
            }
        }   
    }
}