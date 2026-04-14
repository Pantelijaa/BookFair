using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System.Text;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class DistrictDbRepository : IDistrictRepository
    {
        private readonly IUnitOfWork _uow;
        private readonly IUserRepository _userRepository;
        private readonly ICityRepository _cityRepository;

        public DistrictDbRepository(IUnitOfWork uow, IUserRepository userRepository, ICityRepository cityRepository)
        {
            _uow = uow;
            _userRepository = userRepository;
            _cityRepository = cityRepository;
        }
        
        public List<District> GetAllByCoordinatorId(long coordinatorId)
        {
            using IDbConnection connection = PostgresConnection.CreateConnection();
            List<District> districts = new List<District>();
            IDbCommand command = connection.CreateCommand();
            command.CommandText = @"
                SELECT d.id, d.name, d.description, d.city_id, d.budget
                FROM district d
                WHERE d.coordinator_id = @coordinatorId";
            var coordinatorIdParameter = command.CreateParameter();
            coordinatorIdParameter.ParameterName = "@coordinatorId";
            coordinatorIdParameter.Value = coordinatorId;
            command.Parameters.Add(coordinatorIdParameter);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                long id = reader.GetInt64(0);
                string name = reader.GetString(1);
                string description = reader.GetString(2);
                long cityId = reader.GetInt64(3);
                decimal budget = reader.GetDecimal(4);
                User? coordinator = _userRepository.GetById(coordinatorId);
                City? city = _cityRepository.GetById(cityId);
                District district = new District(id, coordinator, name, description, null, city, new List<DistrictImage>());
                districts.Add(district);
            }
            return districts;
        }
        /*
        public District? GetById(long districtId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }
            command.CommandText = @"
                SELECT d.id, d.coordinator_id, d.name, d.description, d.city_id, d.budget
                FROM district d
                WHERE d.id = @districtId";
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
            district.Id = InsertDistrict(district, coordinatorId) ?? throw new InvalidOperationException("Failed to insert district");
            InsertStreets(district.Streets);
            InsertDistrictStreets(district.Streets, district.Id);
            InsertImages(district.Images, district.Id);
            return district.Id;
        }
        public long? InsertDistrict(District district, long coordinatorId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }
            command.CommandText = @"
                INSERT INTO district (coordinator_id, name, description, city_id, budget)
                VALUES (@coordinatorId, @name, @description,@cityId, @budget)
                RETURNING id";
            var coordinatorIdParam = command.CreateParameter();
            coordinatorIdParam.ParameterName = "@coordinatorId";
            coordinatorIdParam.Value = coordinatorId;
            command.Parameters.Add(coordinatorIdParam);

            var nameParam = command.CreateParameter();
            nameParam.ParameterName = "@name";
            nameParam.Value = district.Name;
            command.Parameters.Add(nameParam);

            var descriptionParam = command.CreateParameter();
            descriptionParam.ParameterName = "@description";
            descriptionParam.Value = district.Description;
            command.Parameters.Add(descriptionParam);

            var cityIdParam = command.CreateParameter();
            cityIdParam.ParameterName = "@cityId";
            cityIdParam.Value = district.City.Id;
            command.Parameters.Add(cityIdParam);

            var budgetParam = command.CreateParameter();
            budgetParam.ParameterName = "@budget";
            budgetParam.Value = district.Budget;
            command.Parameters.Add(budgetParam);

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
            
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }

            command.CommandText = @"
                INSERT INTO district_street (district_id, street_id)
                VALUES (@districtId, @streetId)";

            IDbDataParameter districtIdParam = command.CreateParameter();
            districtIdParam.ParameterName = "@districtId";
            districtIdParam.Value = districtId;
            command.Parameters.Add(districtIdParam);

            IDbDataParameter streetIdParam = command.CreateParameter();
            streetIdParam.ParameterName = "@streetId";
            command.Parameters.Add(streetIdParam);

            foreach (var street in streets)
            {
                streetIdParam.Value = street.Id;
                command.ExecuteNonQuery();
            }
        }

        
        public District? GetById(long districtId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            command.Transaction = _uow.Transaction;
            command.CommandText = @"
        SELECT d.id, d.coordinator_id, d.name, d.description, d.city_id, d.budget
        FROM district d
        WHERE d.id = @districtId";

            var param = command.CreateParameter();
            param.ParameterName = "@districtId";
            param.Value = districtId;
            command.Parameters.Add(param);

            using var reader = command.ExecuteReader();
            if (!reader.Read())
                return null;

            long id = reader.GetInt64(0);
            long coordinatorId = reader.GetInt64(1);
            string name = reader.GetString(2);
            string description = reader.GetString(3);
            long cityId = reader.GetInt64(4);
            decimal budget = reader.GetDecimal(5);

            reader.Close();

            User? coordinator = _userRepository.GetById(coordinatorId);
            City? city = _cityRepository.GetById(cityId);

            District district = new District(id, coordinator, name, description, null, city, new List<DistrictImage>());
            return district;
        }
        

        /// <summary>
        /// Vraća kvart po ID-u sa učitanim ulicama i slikama
        /// </summary>
        public District? GetByIdWithStreets(long districtId)
        {
            // Load base district
            District? baseDistrict = GetById(districtId);
            if (baseDistrict == null)
                return null;

            // Učitaj ulice preko join tabele district_street
            IDbCommand streetCommand = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null) streetCommand.Transaction = _uow.Transaction;
            streetCommand.CommandText = @"
        SELECT s.id, s.name, s.start_number, s.end_number
        FROM street s
        INNER JOIN district_street ds ON s.id = ds.street_id
        WHERE ds.district_id = @districtId
        ORDER BY s.name";

            var districtIdParam = streetCommand.CreateParameter();
            districtIdParam.ParameterName = "@districtId";
            districtIdParam.Value = districtId;
            streetCommand.Parameters.Add(districtIdParam);

            List<Street> streets = new List<Street>();
            using (var streetReader = streetCommand.ExecuteReader())
            {
                while (streetReader.Read())
                {
                    long streetId = streetReader.GetInt64(0);
                    string streetName = streetReader.GetString(1);
                    int startNumber = streetReader.GetInt32(2);
                    int endNumber = streetReader.GetInt32(3);

                    streets.Add(new Street(streetId, streetName, startNumber, endNumber));
                }
            }

            // Učitaj slike
            IDbCommand imageCommand = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null) imageCommand.Transaction = _uow.Transaction;
            imageCommand.CommandText = @"
        SELECT id, url
        FROM district_image
        WHERE district_id = @districtId";

            var imageDistrictIdParam = imageCommand.CreateParameter();
            imageDistrictIdParam.ParameterName = "@districtId";
            imageDistrictIdParam.Value = districtId;
            imageCommand.Parameters.Add(imageDistrictIdParam);

            List<DistrictImage> images = new List<DistrictImage>();
            using (var imageReader = imageCommand.ExecuteReader())
            {
                while (imageReader.Read())
                {
                    long imageId = imageReader.GetInt64(0);
                    string url = imageReader.GetString(1);
                    var img = new DistrictImage(url);
                    img.Id = imageId;
                    images.Add(img);
                }
            }

            // construct detailed district
            var detailed = new District(baseDistrict.Id, baseDistrict.Coordinator, baseDistrict.Name, baseDistrict.Description, streets, baseDistrict.City, images);
            // set backrefs for images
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
        SELECT DISTINCT d.id, d.coordinator_id, d.name, d.description, d.city_id, d.budget
        FROM district d");

            bool hasStreetFilter = !string.IsNullOrWhiteSpace(street);
            if (hasStreetFilter)
            {
                sql.Append(@"
        INNER JOIN district_street ds ON d.id = ds.district_id
        INNER JOIN street s ON ds.street_id = s.id");
            }

            sql.Append(" WHERE 1=1");

            IDbCommand command = _uow.Connection.CreateCommand();
            command.Transaction = _uow.Transaction;

            if (!string.IsNullOrWhiteSpace(name))
            {
                sql.Append(" AND d.name ILIKE @name");
                var nameParam = command.CreateParameter();
                nameParam.ParameterName = "@name";
                nameParam.Value = "%" + name + "%";
                command.Parameters.Add(nameParam);
            }

            if (hasStreetFilter)
            {
                sql.Append(" AND s.name ILIKE @street");
                var streetParam = command.CreateParameter();
                streetParam.ParameterName = "@street";
                streetParam.Value = "%" + street + "%";
                command.Parameters.Add(streetParam);

                if (streetNumber.HasValue)
                {
                    sql.Append(" AND s.start_number <= @streetNumber AND s.end_number >= @streetNumber");
                    var streetNumberParam = command.CreateParameter();
                    streetNumberParam.ParameterName = "@streetNumber";
                    streetNumberParam.Value = streetNumber.Value;
                    command.Parameters.Add(streetNumberParam);
                }
            }

            if (cityId.HasValue)
            {
                sql.Append(" AND d.city_id = @cityId");
                var cityIdParam = command.CreateParameter();
                cityIdParam.ParameterName = "@cityId";
                cityIdParam.Value = cityId.Value;
                command.Parameters.Add(cityIdParam);
            }

            sql.Append(" ORDER BY d.name");
            command.CommandText = sql.ToString();

            List<District> districts = new List<District>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                long id = reader.GetInt64(0);
                long coordinatorId = reader.GetInt64(1);
                string districtName = reader.GetString(2);
                string description = reader.GetString(3);
                long districtCityId = reader.GetInt64(4);

                User? coordinator = _userRepository.GetById(coordinatorId);
                City? city = _cityRepository.GetById(districtCityId);

                District district = new District(id, coordinator, districtName, description, null, city, new List<DistrictImage>());
                districts.Add(district);
            }

            return districts;
        }

        
        // Fully implemented public method that returns district with streets and images
        public District? GetByIdWithStreetsFull(long districtId)
        {
            var district = GetByIdWithStreets(districtId);
            if (district == null) return null;

            // Load streets
            IDbCommand streetCommand = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null) streetCommand.Transaction = _uow.Transaction;
            streetCommand.CommandText = @"
                SELECT s.id, s.name, s.start_number, s.end_number
                FROM street s
                INNER JOIN district_street ds ON s.id = ds.street_id
                WHERE ds.district_id = @districtId
                ORDER BY s.name";

            var districtIdParam = streetCommand.CreateParameter();
            districtIdParam.ParameterName = "@districtId";
            districtIdParam.Value = districtId;
            streetCommand.Parameters.Add(districtIdParam);

            var streets = new List<Street>();
            using (var reader = streetCommand.ExecuteReader())
            {
                while (reader.Read())
                {
                    long sid = reader.GetInt64(0);
                    string sname = reader.GetString(1);
                    int sstart = reader.GetInt32(2);
                    int send = reader.GetInt32(3);
                    streets.Add(new Street(sid, sname, sstart, send));
                }
            }
            district.Streets = streets;

            // Load images
            IDbCommand imgCommand = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null) imgCommand.Transaction = _uow.Transaction;
            imgCommand.CommandText = @"
                SELECT id, url
                FROM district_image
                WHERE district_id = @districtId";

            var imgParam = imgCommand.CreateParameter();
            imgParam.ParameterName = "@districtId";
            imgParam.Value = districtId;
            imgCommand.Parameters.Add(imgParam);

            var images = new List<DistrictImage>();
            using (var r = imgCommand.ExecuteReader())
            {
                while (r.Read())
                {
                    long iid = r.GetInt64(0);
                    string url = r.GetString(1);
                    images.Add(new DistrictImage(iid, district, url));
                }
            }

            district.Images = images;
            return district;
        }
        

    }
}
