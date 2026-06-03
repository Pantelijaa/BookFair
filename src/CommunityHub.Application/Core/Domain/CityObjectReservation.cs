namespace CommunityHub.Application.Core.Domain
{
    public class CityObjectReservation
    {
        public long Id { get; private set; }
        public CityObject CityObject { get; set; }
        public DateOnly ReservationDateStart { get; private set; }
        public DateOnly ReservationDateEnd { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public CityObjectReservation(long id, long cityObjectId,string cityObjectName, long districtId,string districtName, DateOnly reservationDateStart, DateOnly reservationDateEnd, DateTime createdAt)
        {
            Id = id;
            CityObject = new CityObject(cityObjectId, cityObjectName, null!, districtId, districtName);
            ReservationDateStart = reservationDateStart;
            ReservationDateEnd = reservationDateEnd;
            CreatedAt = createdAt;
        }

        public CityObjectReservation(long cityObjectId,string cityObjectName, long districtId,string districtName, DateOnly reservationDateStart, DateOnly reservationDateEnd)
        {
            Id = 0;
            CityObject = new CityObject(cityObjectId, cityObjectName, null!, districtId, districtName);
            ReservationDateStart = reservationDateStart;
            ReservationDateEnd = reservationDateEnd;
            CreatedAt = DateTime.UtcNow;
        }

        public DateOnly Reserve(List<CityObjectReservation> reservations)
        {
            bool notOverlap = false;
            var sorted = reservations
                            .OrderBy(r => r.ReservationDateStart)
                            .ToList();
            while (!notOverlap)
            {
                notOverlap = true;

                foreach (var reservation in sorted)
                {
                    // Tvoja formula za proveru preklapanja
                    if (reservation.ReservationDateStart <= ReservationDateEnd && ReservationDateStart <= reservation.ReservationDateEnd)
                    {
                        // Ako smo ušli ovde, znači da IPAC IMA preklapanja (notOverlap pada na false)
                        ReservationDateStart = ReservationDateStart.AddDays(1);
                        ReservationDateEnd = ReservationDateEnd.AddDays(1);

                        notOverlap = false;
                        break; // Prekidamo foreach i idemo u novi krug 'while' provere za nove datume
                    }
                }
            }

            return ReservationDateStart;
        }
    }
}