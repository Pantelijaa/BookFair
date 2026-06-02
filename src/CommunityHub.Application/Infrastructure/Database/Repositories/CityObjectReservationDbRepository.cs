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
                INSERT INTO city_object_reservation (city_object_id, district_id, reservation_date, created_at)
                VALUES (@cityObjectId, @districtId, @reservationDate, @createdAt)
                RETURNING id");

            AddParameter(command, "@cityObjectId", reservation.CityObjectId);
            AddParameter(command, "@districtId", reservation.DistrictId);
            AddParameter(command, "@reservationDate", DateOnly.FromDateTime(reservation.ReservationDate));
            AddParameter(command, "@createdAt", reservation.CreatedAt);

            return Convert.ToInt64(command.ExecuteScalar());
        }

        public List<CityObjectReservation> GetByDistrictAndMonth(long districtId, int year, int month)
        {
            IDbCommand command = CreateCommand(@"
                SELECT id, city_object_id, district_id, reservation_date, created_at
                FROM city_object_reservation
                WHERE district_id = @districtId
                AND EXTRACT(YEAR FROM reservation_date) = @year
                AND EXTRACT(MONTH FROM reservation_date) = @month
                ORDER BY reservation_date DESC");

            AddParameter(command, "@districtId", districtId);
            AddParameter(command, "@year", year);
            AddParameter(command, "@month", month);

            return ReadList(command, reader => MapReaderToEntity(reader));
        }

        public List<CityObjectReservation> GetByDistrictAndYear(long districtId, int year)
        {
            IDbCommand command = CreateCommand(@"
                SELECT id, city_object_id, district_id, reservation_date, created_at
                FROM city_object_reservation
                WHERE district_id = @districtId
                AND EXTRACT(YEAR FROM reservation_date) = @year
                ORDER BY reservation_date DESC");

            AddParameter(command, "@districtId", districtId);
            AddParameter(command, "@year", year);

            return ReadList(command, reader => MapReaderToEntity(reader));
        }

        public List<CityObjectReservation> GetHistoryForCityObject(long cityObjectId, long districtId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT id, city_object_id, district_id, reservation_date, created_at
                FROM city_object_reservation
                WHERE city_object_id = @cityObjectId AND district_id = @districtId
                ORDER BY reservation_date DESC");

            AddParameter(command, "@cityObjectId", cityObjectId);
            AddParameter(command, "@districtId", districtId);

            return ReadList(command, reader => MapReaderToEntity(reader));
        }

        private CityObjectReservation MapReaderToEntity(IDataReader reader)
        {
            long id = reader.GetInt64(0);
            long cityObjectId = reader.GetInt64(1);
            long districtId = reader.GetInt64(2);
            DateTime reservationDate = reader.GetDateTime(3);
            DateTime createdAt = reader.GetDateTime(4);

            return new CityObjectReservation(id, cityObjectId, districtId, reservationDate, createdAt);
        }
    }
}