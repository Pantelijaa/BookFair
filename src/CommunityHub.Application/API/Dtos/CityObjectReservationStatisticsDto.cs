namespace CommunityHub.Application.API.Dtos
{
    public class CityObjectReservationStatisticsDto
    {
        public long TotalReservations { get; set; }
        public List<CityObjectVisitCountDto> ObjectVisitCounts { get; set; } = new();
    }

    public class CityObjectVisitCountDto
    {
        public long CityObjectId { get; set; }
        public string CityObjectName { get; set; }
        public long VisitCount { get; set; }
    }
}