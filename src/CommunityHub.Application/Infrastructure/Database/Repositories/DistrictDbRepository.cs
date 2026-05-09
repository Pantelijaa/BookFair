using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using System.Text;
using CommunityHub.Application.Infrastructure.Session;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class DistrictDbRepository : BaseDbRepository, IDistrictRepository
    {
        public DistrictDbRepository(IDbSession dbSession, IUserRepository userRepository, ICityRepository cityRepository) : base(dbSession) { }

        public List<District> GetAllByCoordinatorId(long coordinatorId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT d.id, d.coordinator_id, d.name, d.description, d.city_id, d.budget
                FROM district d
                WHERE d.coordinator_id = @coordinatorId");
            AddParameter(command, "@coordinatorId", coordinatorId);
            return ReadList<District>(command, MapReaderToEntity);

        }

        public long Insert(District district, long coordinatorId)
        {
            long? districtId = InsertDistrict(district, coordinatorId);
            if (districtId == null)
                throw new InvalidOperationException("Failed to insert district");

            district.Id = districtId.Value;
            InsertStreets(district.Streets);
            InsertDistrictStreets(district.Streets, district.Id);
            InsertImages(district.Images, district.Id);
            return district.Id;
        }

        public long? InsertDistrict(District district, long coordinatorId)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO district (coordinator_id, name, description, city_id, budget)
                VALUES (@coordinatorId, @name, @description, @cityId, @budget)
                RETURNING id");
            AddParameter(command, "@coordinatorId", coordinatorId);
            AddParameter(command, "@name", district.Name);
            AddParameter(command, "@description", district.Description);
            AddParameter(command, "@cityId", district.City.Id);
            AddParameter(command, "@budget", district.Budget);

            object? result = command.ExecuteScalar();
            if (result != null)
            {
                return Convert.ToInt64(result);
            }
            throw new Exception("Failed to insert district");
        }

        public void InsertImages(List<DistrictImage> images, long districtId)
        {
            DistrictImageDbRepository districtImageDbRepository = new DistrictImageDbRepository(_dbSession);
            foreach (var img in images)
            {
                districtImageDbRepository.Insert(img, districtId);
            }
        }

        public void InsertStreets(List<Street>? streets)
        {
            if (streets == null) return;

            StreetDbRepository streetDbRepository = new StreetDbRepository(_dbSession);
            foreach (var street in streets)
            {
                street.Id = streetDbRepository.Insert(street);
            }
        }

        public void InsertDistrictStreets(List<Street>? streets, long districtId)
        {
            if (streets == null) return;

            IDbCommand command = CreateCommand(@"
                INSERT INTO district_street (district_id, street_id)
                VALUES (@districtId, @streetId)");

            AddParameter(command, "@districtId", districtId);
            AddParameter(command, "@streetId", 0L);

            foreach (var street in streets)
            {
                ((IDbDataParameter)command.Parameters["@streetId"]).Value = street.Id;
                command.ExecuteNonQuery();
            }
        }

        public District? GetById(long districtId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT d.id, d.coordinator_id, d.name, d.description, d.city_id, d.budget,
                       u.id, u.username, u.password, u.name, u.surname, u.birthday, u.role,
                       c.id, c.name, c.country_id,
                       co.name, co.label
                FROM district d
                LEFT JOIN users u ON d.coordinator_id = u.id
                LEFT JOIN city c ON d.city_id = c.id
                LEFT JOIN country co ON c.country_id = co.id
                WHERE d.id = @districtId");
            AddParameter(command, "@districtId", districtId);
            return ReadSingle<District?>(command, MapReaderToEntity);
        }

        /// <summary>
        /// Vraća kvart po ID-u sa učitanim ulicama i slikama
        /// </summary>
        public District? GetByIdWithStreets(long districtId)
        {
            District? baseDistrict = GetById(districtId);
            if (baseDistrict == null)
                return null;

            List<Street> streets = LoadStreets(districtId);
            List<DistrictImage> images = LoadImages(districtId);

            var detailed = new District(baseDistrict.Id, baseDistrict.Coordinator, baseDistrict.Name, baseDistrict.Description, streets, baseDistrict.City, images);

            foreach (var img in images)
            {
                img.District = detailed;
            }

            return detailed;
        }

        private List<Street> LoadStreets(long districtId)
        {
            IDbCommand streetCommand = CreateCommand(@"
                SELECT s.id, s.name, s.start_number, s.end_number
                FROM street s
                INNER JOIN district_street ds ON s.id = ds.street_id
                WHERE ds.district_id = @districtId
                ORDER BY s.name");
            AddParameter(streetCommand, "@districtId", districtId);

            return ReadList<Street>(streetCommand, MapReaderToStreet);
        }

        private List<DistrictImage> LoadImages(long districtId)
        {
            IDbCommand imageCommand = CreateCommand(@"
                SELECT id, url
                FROM district_image
                WHERE district_id = @districtId");
            AddParameter(imageCommand, "@districtId", districtId);

            return ReadList<DistrictImage>(imageCommand, MapReaderToDistrictImage);
        }

        private Street MapReaderToStreet(IDataReader reader)
        {
            long streetId = reader.GetInt64(0);
            string streetName = reader.GetString(1);
            int startNumber = reader.GetInt32(2);
            int endNumber = reader.GetInt32(3);
            return new Street(streetId, streetName, startNumber, endNumber);
        }

        private DistrictImage MapReaderToDistrictImage(IDataReader reader)
        {
            long imageId = reader.GetInt64(0);
            string url = reader.GetString(1);
            var img = new DistrictImage(url);
            img.Id = imageId;
            return img;
        }

        /// <summary>
        /// Pretraga kvartova po kriterijumima
        /// </summary>
        ///
        public List<District> Search(string? name, string? street, int? streetNumber, long? cityId)
        {
            var sql = BuildSearchQuery(name, street, streetNumber, cityId);
            var command = CreateCommand(sql);
            AddSearchParameters(command, name, street, streetNumber, cityId);

            return ReadList(command, MapSearchReaderToEntitySearch);
        }

        private string BuildSearchQuery(string? name, string? street, int? streetNumber, long? cityId)
        {
            var sql = new System.Text.StringBuilder(@"
        SELECT DISTINCT 
            d.id, d.coordinator_id, d.name, d.description, d.city_id, d.budget,
            c.id as city_id_2, c.name as city_name, c.country_id,
            co.id as country_id_2, co.name as country_name, co.label as country_label
        FROM district d
        LEFT JOIN city c ON d.city_id = c.id
        LEFT JOIN country co ON c.country_id = co.id");

            if (!string.IsNullOrWhiteSpace(street))
            {
                sql.Append(@"
            INNER JOIN district_street ds ON d.id = ds.district_id
            INNER JOIN street s ON ds.street_id = s.id");
            }

            sql.Append(" WHERE 1=1");

            if (!string.IsNullOrWhiteSpace(name))
                sql.Append(" AND d.name ILIKE @name");

            if (!string.IsNullOrWhiteSpace(street))
            {
                sql.Append(" AND s.name ILIKE @street");
                if (streetNumber.HasValue)
                    sql.Append(" AND s.start_number <= @streetNumber AND s.end_number >= @streetNumber");
            }

            if (cityId.HasValue)
                sql.Append(" AND d.city_id = @cityId");

            sql.Append(" ORDER BY d.name");
            return sql.ToString();
        }

        private void AddSearchParameters(IDbCommand command, string? name, string? street, int? streetNumber, long? cityId)
        {
            if (!string.IsNullOrWhiteSpace(name))
                AddParameter(command, "@name", "%" + name + "%");

            if (!string.IsNullOrWhiteSpace(street))
            {
                AddParameter(command, "@street", "%" + street + "%");
                if (streetNumber.HasValue)
                    AddParameter(command, "@streetNumber", streetNumber.Value);
            }

            if (cityId.HasValue)
                AddParameter(command, "@cityId", cityId.Value);
        }

        private District MapSearchReaderToEntitySearch(IDataReader reader)
        {
            long id = reader.GetInt64(0);
            long coordinatorId = reader.GetInt64(1);
            string name = reader.GetString(2);
            string description = reader.GetString(3);
            long cityId = reader.GetInt64(4);
            decimal budget = reader.GetDecimal(5);

            // Map City
            City? city = null;
            if (!reader.IsDBNull(6))
            {
                long cityIdFromDb = reader.GetInt64(6);
                string cityName = reader.GetString(7);
                long countryId = reader.GetInt64(8);

                // Map Country
                Country? country = null;
                if (!reader.IsDBNull(9))
                {
                    long countryIdFromDb = reader.GetInt64(9);
                    string countryName = reader.GetString(10);
                    string countryLabel = reader.GetString(11);
                    country = new Country(countryIdFromDb, countryName, countryLabel);
                }

                city = new City(cityIdFromDb, cityName, country);
            }

            return new District(id, null, name, description, null, city, new List<DistrictImage>());
        }

        private District MapReaderToEntity(IDataReader reader)
        {
            long id = reader.GetInt64(0);
            long coordinatorId = reader.GetInt64(1);
            string name = reader.GetString(2);
            string description = reader.GetString(3);
            long cityId = reader.GetInt64(4);
            decimal budget = reader.GetDecimal(5);

            // Map coordinator (user)
            User? coordinator = null;
            if (!reader.IsDBNull(6))
            {
                long userId = reader.GetInt64(6);
                string username = reader.GetString(7);
                string password = reader.GetString(8);
                string userFullName = reader.GetString(9);
                string surname = reader.GetString(10);
                DateTime birthday = reader.GetDateTime(11);
                Enum.TryParse(reader.GetString(12), true, out Role role);
                coordinator = new User(userId, username, password, userFullName, surname, birthday, role);
            }

            // Map city with country
            City? city = null;
            if (!reader.IsDBNull(13))
            {
                long cityIdFromDb = reader.GetInt64(13);
                string cityName = reader.GetString(14);
                long countryId = reader.GetInt64(15);
                string countryName = reader.GetString(16);
                string countryLabel = reader.GetString(17);
                city = new City(cityIdFromDb, cityName, new Country(countryId, countryName, countryLabel));
            }

            return new District(id, coordinator, name, description, null, city, new List<DistrictImage>());
        }
    }
}