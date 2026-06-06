namespace CommunityHub.Application.API.Dtos
{
    public class CityObjectReservationStatisticsDto
    {
        public long TotalReservations { get; set; }
        // Objekti i koliko puta poseceni ukupno
        public List<CityObjectVisitCountDto> ObjectVisitCounts { get; set; } = new();
        // Grupisano po periodu (mesec ili godina) - key = naziv perioda, value = broj rezervacija
        public List<PeriodVisitCountDto> PeriodBreakdown { get; set; } = new();
    }

    public class CityObjectVisitCountDto
    {
        public long CityObjectId { get; set; }
        public string CityObjectName { get; set; }
        public long VisitCount { get; set; }
    }

    public class PeriodVisitCountDto
    {
        public string PeriodLabel { get; set; }  // "Januar", "Februar"... ili "2024", "2025"...
        public int VisitCount { get; set; }
    }
}
