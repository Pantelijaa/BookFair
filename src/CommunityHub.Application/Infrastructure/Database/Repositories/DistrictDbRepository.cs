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
                SELECT d.id, d.coordinator_id, d.name, d.description, d.city_id, d.budget,
                       u.id, u.username, u.password, u.name, u.surname, u.birthday, u.role,
                       c.id, c.name, c.country_id,
                       co.name, co.label
                FROM district d
                LEFT JOIN users u ON d.coordinator_id = u.id
                LEFT JOIN city c ON d.city_id = c.id
                LEFT JOIN country co ON c.country_id = co.id
                WHERE d.coordinator_id = @coordinatorId");
            AddParameter(command, "@coordinatorId", coordinatorId);
            return ReadList<District>(command, MapReaderToDistrict);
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
                return Convert.ToInt64(result);

            throw new Exception("Failed to insert district");
        }

        public void InsertImages(List<DistrictImage> images, long districtId)
        {
            DistrictImageDbRepository districtImageDbRepository = new DistrictImageDbRepository(_dbSession);
            foreach (var img in images)
                districtImageDbRepository.Insert(img, districtId);
        }

        public void InsertStreets(List<Street>? streets)
        {
            if (streets == null) return;
            StreetDbRepository streetDbRepository = new StreetDbRepository(_dbSession);
            foreach (var street in streets)
                street.Id = streetDbRepository.Insert(street);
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
            return ReadSingle<District?>(command, MapReaderToDistrict);
        }

        /// <summary>
        /// Vraća kvart po ID-u sa učitanim ulicama i slikama
        /// </summary>
        public District? GetByIdWithStreets(long districtId)
        {
            District? baseDistrict = GetById(districtId);
            if (baseDistrict == null) return null;

            List<Street> streets = LoadStreets(districtId);
            List<DistrictImage> images = LoadImages(districtId);

            var detailed = new District(baseDistrict.Id, baseDistrict.Coordinator, baseDistrict.Name,
                baseDistrict.Description, streets, baseDistrict.City, images);
            foreach (var img in images)
                img.District = detailed;

            return detailed;
        }

        private List<Street> LoadStreets(long districtId)
        {
            IDbCommand cmd = CreateCommand(@"
                SELECT s.id, s.name, s.start_number, s.end_number
                FROM street s
                INNER JOIN district_street ds ON s.id = ds.street_id
                WHERE ds.district_id = @districtId
                ORDER BY s.name");
            AddParameter(cmd, "@districtId", districtId);
            return ReadList<Street>(cmd, r => new Street(r.GetInt64(0), r.GetString(1), r.GetInt32(2), r.GetInt32(3)));
        }

        private List<DistrictImage> LoadImages(long districtId)
        {
            IDbCommand cmd = CreateCommand(@"
                SELECT id, url FROM district_image WHERE district_id = @districtId");
            AddParameter(cmd, "@districtId", districtId);
            return ReadList<DistrictImage>(cmd, r =>
            {
                var img = new DistrictImage(r.GetString(1));
                img.Id = r.GetInt64(0);
                return img;
            });
        }

        public void UpdateBudget(long districtId, decimal addedAmount)
   {
     IDbCommand command = CreateCommand(@"
          UPDATE district
          SET budget = budget + @addedAmount
          WHERE id = @districtId");

        AddParameter(command, "@addedAmount", addedAmount);
        AddParameter(command, "@districtId", districtId);
        command.ExecuteNonQuery();
   }

        /// <summary>
        /// Pretraga kvartova po kriterijumima
        /// </summary>
        public List<District> Search(string? name, string? street, int? streetNumber, long? cityId)
        {
            IDbCommand command = PrepareSearchCommand(name, street, streetNumber, cityId);
            return ReadList(command, MapSearchReaderToDistrict);
        }

        // ============================================================================
        // SEARCH HELPER - gradi SQL i dodaje parametre u jednom mestu
        // ============================================================================

        private IDbCommand PrepareSearchCommand(string? name, string? street, int? streetNumber, long? cityId)
        {
            string sql = BuildSearchSql(street, name, cityId);
            IDbCommand command = CreateCommand(sql);
            AddSearchParameters(command, name, street, streetNumber, cityId);
            return command;
        }

        private static string BuildSearchSql(string? street, string? name, long? cityId)
        {
            var sql = new StringBuilder(@"
        SELECT DISTINCT 
            d.id, d.coordinator_id, d.name, d.description, d.city_id, d.budget,
            c.id as city_id_2, c.name as city_name, c.country_id,
            co.id as country_id_2, co.name as country_name, co.label as country_label
        FROM district d
        LEFT JOIN city c ON d.city_id = c.id
        LEFT JOIN country co ON c.country_id = co.id");

            AppendStreetJoin(sql, street);
            AppendWhereClause(sql, street, name, cityId);
            sql.Append(" ORDER BY d.name");
            return sql.ToString();
        }

        private static void AppendStreetJoin(StringBuilder sql, string? street)
        {
            if (!string.IsNullOrWhiteSpace(street))
                sql.Append(@"
            INNER JOIN district_street ds ON d.id = ds.district_id
            INNER JOIN street s ON ds.street_id = s.id");
        }

        private static void AppendWhereClause(StringBuilder sql, string? street, string? name, long? cityId)
        {
            sql.Append(" WHERE 1=1");
            if (!string.IsNullOrWhiteSpace(name))
                sql.Append(" AND d.name ILIKE @name");
            if (cityId.HasValue)
                sql.Append(" AND d.city_id = @cityId");
            if (!string.IsNullOrWhiteSpace(street))
                sql.Append(" AND s.name ILIKE @street AND s.start_number <= @streetNumber AND s.end_number >= @streetNumber");
        }

        private void AddSearchParameters(IDbCommand command, string? name, string? street, int? streetNumber, long? cityId)
        {
            if (!string.IsNullOrWhiteSpace(name))
                AddParameter(command, "@name", "%" + name + "%");

            if (!string.IsNullOrWhiteSpace(street))
            {
                AddParameter(command, "@street", "%" + street + "%");
                AddParameter(command, "@streetNumber", streetNumber ?? 0);
            }

            if (cityId.HasValue)
                AddParameter(command, "@cityId", cityId.Value);
        }

        // ============================================================================
        // MAPPER METODI
        // ============================================================================

        private District MapReaderToDistrict(IDataReader reader)
        {
            long id = reader.GetInt64(0);
            string name = reader.GetString(2);
            string description = reader.GetString(3);
            decimal budget = reader.GetDecimal(5);

            User? coordinator = null;
            if (!reader.IsDBNull(6))
            {
                Enum.TryParse(reader.GetString(12), true, out Role role);
                coordinator = new User(reader.GetInt64(6), reader.GetString(7), reader.GetString(8),
                    reader.GetString(9), reader.GetString(10), reader.GetDateTime(11), role);
            }

            City? city = null;
            if (!reader.IsDBNull(13))
            {
                city = new City(reader.GetInt64(13), reader.GetString(14),
                    new Country(reader.GetInt64(15), reader.GetString(16), reader.GetString(17)));
            }

            return new District(id, coordinator, name, description, null, city, new List<DistrictImage>());
        }

        private District MapSearchReaderToDistrict(IDataReader reader)
        {
            long id = reader.GetInt64(0);
            string name = reader.GetString(2);
            string description = reader.GetString(3);

            City? city = null;
            if (!reader.IsDBNull(6))
            {
                Country? country = null;
                if (!reader.IsDBNull(9))
                    country = new Country(reader.GetInt64(9), reader.GetString(10), reader.GetString(11));

                city = new City(reader.GetInt64(6), reader.GetString(7), country);
            }

            return new District(id, null, name, description, null, city, new List<DistrictImage>());
        }
    }
}