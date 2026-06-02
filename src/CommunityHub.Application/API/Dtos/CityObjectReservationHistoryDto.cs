namespace CommunityHub.Application.API.Dtos
{
    public class CityObjectReservationHistoryDto
    {
        public long Id { get; set; }
        public long CityObjectId { get; set; }
        public long DistrictId { get; set; }
        public DateTime ReservationDateStart { get; set; }
        public DateTime ReservationDateEnd { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}