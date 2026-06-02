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
            // Na početku stavljamo false (tj. nismo još sigurni da nema preklapanja)
            // kako bi while petlja uopšte počela sa radom.
            bool notOverlap = false;

            while (!notOverlap)
            {
                // Na početku svakog kruga pretpostavljamo da je termin slobodan (notOverlap = true).
                // Ako foreach petlja prođe kroz sve rezervacije i ne uđe u 'if',
                // ova vrednost ostaje true, uslov u while (!true) postaje false i petlja se završava.
                notOverlap = true;

                foreach (var reservation in reservations)
                {
                    // Tvoja formula za proveru preklapanja
                    if (reservation.ReservationDateStart < ReservationDateEnd && ReservationDateStart < reservation.ReservationDateEnd)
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