namespace CommunityHub.Application.Core.Domain
{
    public class CityObjectReservation
    {
        public long Id { get; private set; }
        public long CityObjectId { get; private set; }
        public CityObject CityObject { get; set; }
        public long DistrictId { get; private set; }
        public District District { get; set; }
        public DateOnly ReservationDateStart { get; private set; }
        public DateOnly ReservationDateEnd { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public CityObjectReservation(long id, long cityObjectId, long districtId, DateOnly reservationDateStart, DateOnly reservationDateEnd, DateTime createdAt)
        {
            Id = id;
            CityObjectId = cityObjectId;
            DistrictId = districtId;
            ReservationDateStart = reservationDateStart;
            ReservationDateEnd = reservationDateEnd;
            CreatedAt = createdAt;
        }

        public CityObjectReservation(long cityObjectId, long districtId, DateOnly reservationDateStart, DateOnly reservationDateEnd)
        {
            Id = 0;
            CityObjectId = cityObjectId;
            DistrictId = districtId;
            ReservationDateStart = reservationDateStart;
            ReservationDateEnd = reservationDateEnd;
            CreatedAt = DateTime.UtcNow;
        }

        public DateOnly Reserve(List<CityObjectReservation> reservations)
        {
            bool notOverlap = false;
            while (notOverlap)
            {
                foreach (var reservation in reservations)
                {
                    if (reservation.ReservationDateStart < ReservationDateEnd && ReservationDateStart < reservation.ReservationDateEnd)
                    {
                        ReservationDateStart = ReservationDateStart.AddDays(1);
                        ReservationDateEnd = ReservationDateEnd.AddDays(1);
                        break;
                    }
                }
                notOverlap = true;
            }
            return ReservationDateStart;
        }
    }
}