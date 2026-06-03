namespace CommunityHub.Application.API.Dtos
{
    public class CityObjectReservationHistoryDto
    {
        public long Id { get; set; }
        public long CityObjectId { get; set; }
        public long DistrictId { get; set; }

        // Menjamo u DateOnly da se poklapa sa domenom/bazom
        public DateOnly ReservationDateStart { get; set; }
        public DateOnly ReservationDateEnd { get; set; }

        // Ovo ostaje DateTime jer je TIMESTAMP u bazi (sa vremenom kreiranja)
        public DateTime CreatedAt { get; set; }
    }
}