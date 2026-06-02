namespace CommunityHub.Application.Core.Domain
{
    public class CityObjectReservation
    {
        public long Id { get; private set; }
        public long CityObjectId { get; private set; }
        public CityObject CityObject { get; set; }
        public long DistrictId { get; private set; }
        public District District { get; set; }
        public DateTime ReservationDate { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public CityObjectReservation(long id, long cityObjectId, long districtId, DateTime reservationDate, DateTime createdAt)
        {
            Id = id;
            CityObjectId = cityObjectId;
            DistrictId = districtId;
            ReservationDate = reservationDate;
            CreatedAt = createdAt;
        }

        public CityObjectReservation(long cityObjectId, long districtId, DateTime reservationDate)
        {
            Id = 0;
            CityObjectId = cityObjectId;
            DistrictId = districtId;
            ReservationDate = reservationDate;
            CreatedAt = DateTime.UtcNow;
        }
    }
}