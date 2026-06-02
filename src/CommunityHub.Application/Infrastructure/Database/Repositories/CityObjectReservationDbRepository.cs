using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class CityObjectReservationDbRepository : BaseDbRepository, ICityObjectReservationRepository
    {
        public CityObjectReservationDbRepository(IDbSession dbSession) : base(dbSession) { }

        public long Insert(CityObjectReservation reservation)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO city_object_reservation (city_object_id, district_id, reservation_date_start, reservation_date_end, created_at)
                VALUES (@cityObjectId, @districtId, @reservationDateStart, @reservationDateEnd, @createdAt)
                RETURNING id");

            AddParameter(command, "@cityObjectId", reservation.CityObjectId);
            AddParameter(command, "@districtId", reservation.DistrictId);
            AddParameter(command, "@reservationDateStart", reservation.ReservationDateStart);
            AddParameter(command, "@reservationDateEnd", reservation.ReservationDateEnd);
            AddParameter(command, "@createdAt", reservation.CreatedAt);

            return Convert.ToInt64(command.ExecuteScalar());
        }

        public List<CityObjectReservation> GetByDistrictAndMonth(long districtId, int year, int month)
        {
            IDbCommand command = CreateCommand(@"
                SELECT id, city_object_id, district_id, reservation_date_start, reservation_date_end, created_at
                FROM city_object_reservation
                WHERE district_id = @districtId
                AND EXTRACT(YEAR FROM reservation_date_start) = @year
                AND EXTRACT(MONTH FROM reservation_date_start) = @month
                ORDER BY reservation_date_start DESC");

            AddParameter(command, "@districtId", districtId);
            AddParameter(command, "@year", year);
            AddParameter(command, "@month", month);

            return ReadList(command, reader => MapReaderToEntity(reader));
        }

        public List<CityObjectReservation> GetByDistrictAndYear(long districtId, int year)
        {
            IDbCommand command = CreateCommand(@"
                SELECT id, city_object_id, district_id, reservation_date_start, reservation_date_end, created_at
                FROM city_object_reservation
                WHERE district_id = @districtId
                AND EXTRACT(YEAR FROM reservation_date_start) = @year
                ORDER BY reservation_date_start DESC");

            AddParameter(command, "@districtId", districtId);
            AddParameter(command, "@year", year);

            return ReadList(command, reader => MapReaderToEntity(reader));
        }

        public List<CityObjectReservation> GetHistoryForCityObject(long cityObjectId, long districtId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT id, city_object_id, district_id, reservation_date_start, reservation_date_end, created_at
                FROM city_object_reservation
                WHERE city_object_id = @cityObjectId AND district_id = @districtId
                ORDER BY reservation_date_start DESC");

            AddParameter(command, "@cityObjectId", cityObjectId);
            AddParameter(command, "@districtId", districtId);

            return ReadList(command, reader => MapReaderToEntity(reader));
        }

        public List<CityObjectReservation> GetReservationsForObject(long cityObjectId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT id, city_object_id, district_id, reservation_date_start, reservation_date_end, created_at
                FROM city_object_reservation
                WHERE city_object_id = @cityObjectId
                ORDER BY reservation_date_start DESC");
            AddParameter(command, "@cityObjectId", cityObjectId);
            return ReadList(command,MapReaderToEntity);
        }

        private CityObjectReservation MapReaderToEntity(IDataReader reader)
        {
            long id = reader.GetInt64(0);
            long cityObjectId = reader.GetInt64(1);
            long districtId = reader.GetInt64(2);

            DateTime dbStart = reader.GetDateTime(3);
            DateTime dbEnd = reader.GetDateTime(4);

            DateOnly reservationDateStart = DateOnly.FromDateTime(dbStart);
            DateOnly reservationDateEnd = DateOnly.FromDateTime(dbEnd);

            // ISPRAVLJENO: Čitamo direktno kao DateTime jer domenski model zahteva ne-nullable DateTime.
            // Ako je u bazi polje slučajno NULL, automatski dodeljujemo trenutno vreme (DateTime.UtcNow).
            DateTime createdAt = reader.IsDBNull(5) ? DateTime.UtcNow : reader.GetDateTime(5);

            return new CityObjectReservation(id, cityObjectId, districtId, reservationDateStart, reservationDateEnd, createdAt);
        }
    }
}