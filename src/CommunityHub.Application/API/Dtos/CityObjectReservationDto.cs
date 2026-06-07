namespace CommunityHub.Application.API.Dtos
{
    public class CityObjectReservationDto
    {
        public long Id { get; set; }
        public long CityObjectId { get; set; }
        public string CityObjectName { get; set; }
        public long DistrictId { get; set; }
        public string DistrictName { get; set; }
        public DateOnly ReservationDateStart { get; set; }
        public DateOnly ReservationDateEnd { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
