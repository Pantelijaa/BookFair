namespace CommunityHub.Application.API.Dtos
{
    public class CityObjectReservationHistoryDto
    {
        public long Id { get; set; }
        public long CityObjectId { get; set; }
        public long DistrictId { get; set; }
        public DateTime ReservationDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}