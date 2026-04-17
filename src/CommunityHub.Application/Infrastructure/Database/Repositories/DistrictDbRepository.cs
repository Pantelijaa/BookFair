using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System.Text;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class DistrictDbRepository : BaseDbRepository, IDistrictRepository
    {
        private readonly IUserRepository _userRepository;
        private readonly ICityRepository _cityRepository;

        public DistrictDbRepository(IUnitOfWork uow, IUserRepository userRepository, ICityRepository cityRepository) : base(uow)
        {
            _userRepository = userRepository;
            _cityRepository = cityRepository;
        }
        
        public List<District> GetAllByCoordinatorId(long coordinatorId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT d.id, d.coordinator_id, d.name, d.description, d.city_id, d.budget
                FROM district d
                WHERE d.coordinator_id = @coordinatorId");
            AddParameter(command, "@coordinatorId", coordinatorId);
            return ReadList<District>(command, MapReaderToEntity);

        }
        /*
        public District? GetById(long districtId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT d.id, d.coordinator_id, d.name, d.description, d.city_id, d.budget
                FROM district d
                WHERE d.id = @districtId");
            var param = command.CreateParameter();
            param.ParameterName = "@districtId";
            param.Value = districtId;
            command.Parameters.Add(param);
            using var reader = command.ExecuteReader();
            if (!reader.Read())
                throw new Exception("District not found");
            long id = reader.GetInt64(0);
            long coordinatorId = reader.GetInt64(1);
            string name = reader.GetString(2);
            string description = reader.GetString(3);
            long cityId = reader.GetInt64(4);
            decimal budget = reader.GetDecimal(5);
            User? coordinator = _userRepository.GetById(coordinatorId);
            City? city = _cityRepository.GetById(cityId);
            District district = new District(id, coordinator, name, description, null, city, new List<DistrictImage>());
            return district;
        }*/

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
            DistrictImageDbRepository districtImageDbRepository = new DistrictImageDbRepository(_uow);
            foreach (var img in images)
            {
                districtImageDbRepository.Insert(img, districtId);
            }
        }

        public void InsertStreets(List<Street>? streets)
        {
            if (streets == null) return;
            
            StreetDbRepository streetDbRepository = new StreetDbRepository(_uow);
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

            // Load streets
            IDbCommand streetCommand = CreateCommand(@"
                SELECT s.id, s.name, s.start_number, s.end_number
                FROM street s
                INNER JOIN district_street ds ON s.id = ds.street_id
                WHERE ds.district_id = @districtId
                ORDER BY s.name");
            AddParameter(streetCommand, "@districtId", districtId);

            List<Street> streets = ReadList<Street>(streetCommand, reader =>
            {
                long streetId = reader.GetInt64(0);
                string streetName = reader.GetString(1);
                int startNumber = reader.GetInt32(2);
                int endNumber = reader.GetInt32(3);
                return new Street(streetId, streetName, startNumber, endNumber);
            });

            // Load images
            IDbCommand imageCommand = CreateCommand(@"
                SELECT id, url
                FROM district_image
                WHERE district_id = @districtId");
            AddParameter(imageCommand, "@districtId", districtId);

            List<DistrictImage> images = ReadList<DistrictImage>(imageCommand, reader =>
            {
                long imageId = reader.GetInt64(0);
                string url = reader.GetString(1);
                var img = new DistrictImage(url);
                img.Id = imageId;
                return img;
            });

            // Construct detailed district
            var detailed = new District(baseDistrict.Id, baseDistrict.Coordinator, baseDistrict.Name, baseDistrict.Description, streets, baseDistrict.City, images);
            
            // Set back references for images
            foreach (var img in images)
            {
                img.District = detailed;
            }

            return detailed;
        }

        /// <summary>
        /// Pretraga kvartova po kriterijumima
        /// </summary>
        public List<District> Search(string? name, string? street, int? streetNumber, long? cityId)
        {
            var sql = new StringBuilder(@"
                SELECT DISTINCT d.id, d.coordinator_id, d.name, d.description, d.city_id, d.budget,
                       u.id, u.username, u.password, u.name, u.surname, u.birthday, u.role,
                       c.id, c.name, c.country_id,
                       co.name, co.label
                FROM district d
                LEFT JOIN users u ON d.coordinator_id = u.id
                LEFT JOIN city c ON d.city_id = c.id
                LEFT JOIN country co ON c.country_id = co.id");

            bool hasStreetFilter = !string.IsNullOrWhiteSpace(street);
            if (hasStreetFilter)
            {
                sql.Append(@"
                INNER JOIN district_street ds ON d.id = ds.district_id
                INNER JOIN street s ON ds.street_id = s.id");
            }

            sql.Append(" WHERE 1=1");

            IDbCommand command = CreateCommand("");

            if (!string.IsNullOrWhiteSpace(name))
            {
                sql.Append(" AND d.name ILIKE @name");
                AddParameter(command, "@name", "%" + name + "%");
            }

            if (hasStreetFilter)
            {
                sql.Append(" AND s.name ILIKE @street");
                AddParameter(command, "@street", "%" + street + "%");

                if (streetNumber.HasValue)
                {
                    sql.Append(" AND s.start_number <= @streetNumber AND s.end_number >= @streetNumber");
                    AddParameter(command, "@streetNumber", streetNumber.Value);
                }
            }

            if (cityId.HasValue)
            {
                sql.Append(" AND d.city_id = @cityId");
                AddParameter(command, "@cityId", cityId.Value);
            }

            sql.Append(" ORDER BY d.name");
            command.CommandText = sql.ToString();

            return ReadList<District>(command, MapReaderToEntity);
        }

        /// <summary>
        /// Fully implemented public method that returns district with streets and images
        /// </summary>
        public District? GetByIdWithStreetsFull(long districtId)
        {
            return GetByIdWithStreets(districtId);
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
