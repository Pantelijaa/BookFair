using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class BuildingAccessRequestDbRepository : IBuildingAccessRequestRepository
    {
        private readonly IUnitOfWork _uow;

        public BuildingAccessRequestDbRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // Mapiranje između stringa u bazi i C# enuma
        // Baza čuva: 'pending', 'approved', 'rejected'
        // C# enum: Pending, Approved, Rejected
        private static BuildingAccessRequestStatus ParseStatus(string status) => status switch
        {
            "pending" => BuildingAccessRequestStatus.Pending,
            "approved" => BuildingAccessRequestStatus.Approved,
            "rejected" => BuildingAccessRequestStatus.Rejected,
            _ => throw new ArgumentException($"Nepoznat status: {status}")
        };
            
        private static string StatusToString(BuildingAccessRequestStatus status) => status switch
            {
            BuildingAccessRequestStatus.Pending => "pending",
            BuildingAccessRequestStatus.Approved => "approved",
            BuildingAccessRequestStatus.Rejected => "rejected",
            _ => throw new ArgumentException($"Nepoznat status: {status}")
        };

        // Upisuje novi zahtev u bazu i vraća dodijeljeni ID
        public long Insert(BuildingAccessRequest request)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
                command.Transaction = _uow.Transaction;

            command.CommandText = @"
                INSERT INTO building_access_request 
                    (user_id, building_id, apartment_number, created_at, status, rejection_reason)
                VALUES 
                    (@userId, @buildingId, @apartmentNumber, @createdAt, @status::access_request_status, @rejectionReason)
                RETURNING id;";

            IDbDataParameter userIdParam = command.CreateParameter();
            userIdParam.ParameterName = "@userId";
            userIdParam.Value = request.Resident.Id;
            command.Parameters.Add(userIdParam);

            IDbDataParameter buildingIdParam = command.CreateParameter();
            buildingIdParam.ParameterName = "@buildingId";
            buildingIdParam.Value = request.Building.Id;
            command.Parameters.Add(buildingIdParam);

            IDbDataParameter apartmentNumberParam = command.CreateParameter();
            apartmentNumberParam.ParameterName = "@apartmentNumber";
            apartmentNumberParam.Value = request.ApartmentNumber;
            command.Parameters.Add(apartmentNumberParam);

            IDbDataParameter createdAtParam = command.CreateParameter();
            createdAtParam.ParameterName = "@createdAt";
            createdAtParam.Value = request.CreatedAt.ToDateTime(TimeOnly.MinValue);
            command.Parameters.Add(createdAtParam);

            IDbDataParameter statusParam = command.CreateParameter();
            statusParam.ParameterName = "@status";
            statusParam.Value = StatusToString(request.Status);
            command.Parameters.Add(statusParam);

            IDbDataParameter rejectionReasonParam = command.CreateParameter();
            rejectionReasonParam.ParameterName = "@rejectionReason";
            rejectionReasonParam.Value = (object?)request.RejectionReason ?? DBNull.Value;
            command.Parameters.Add(rejectionReasonParam);

            return Convert.ToInt64(command.ExecuteScalar());
        }

        public void Update(BuildingAccessRequest request)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
                command.Transaction = _uow.Transaction;

            command.CommandText = @"
                UPDATE building_access_request 
                SET 
                    user_id = @userId,
                    building_id = @buildingId,
                    apartment_number = @apartmentNumber,
                    created_at = @createdAt,
                    status = @status::access_request_status,
                    rejection_reason = @rejectionReason
                WHERE id = @id;";

            IDbDataParameter idParam = command.CreateParameter();
            idParam.ParameterName = "@id";
            idParam.Value = request.Id;
            command.Parameters.Add(idParam);

            IDbDataParameter userIdParam = command.CreateParameter();
            userIdParam.ParameterName = "@userId";
            userIdParam.Value = request.Resident.Id;
            command.Parameters.Add(userIdParam);

            IDbDataParameter buildingIdParam = command.CreateParameter();
            buildingIdParam.ParameterName = "@buildingId";
            buildingIdParam.Value = request.Building.Id;
            command.Parameters.Add(buildingIdParam);

            IDbDataParameter apartmentNumberParam = command.CreateParameter();
            apartmentNumberParam.ParameterName = "@apartmentNumber";
            apartmentNumberParam.Value = request.ApartmentNumber;
            command.Parameters.Add(apartmentNumberParam);

            IDbDataParameter createdAtParam = command.CreateParameter();
            createdAtParam.ParameterName = "@createdAt";
            createdAtParam.Value = request.CreatedAt;
            command.Parameters.Add(createdAtParam);

            IDbDataParameter statusParam = command.CreateParameter();
            statusParam.ParameterName = "@status";
            statusParam.Value = StatusToString(request.Status);
            command.Parameters.Add(statusParam);

            IDbDataParameter rejectionReasonParam = command.CreateParameter();
            rejectionReasonParam.ParameterName = "@rejectionReason";
            rejectionReasonParam.Value = (object?)request.RejectionReason ?? DBNull.Value;
            command.Parameters.Add(rejectionReasonParam);

            command.ExecuteNonQuery();
        }

        public List<BuildingAccessRequest> GetAllByManagerId(long managerId)
        {
            List<BuildingAccessRequest> requests = new();
            IDbCommand command = _uow.Connection.CreateCommand();

            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }

            command.CommandText = @"
                SELECT 
                    bar.id, bar.apartment_number, bar.created_at, bar.status, bar.rejection_reason,
                    u.id as user_id, u.name as user_name, u.surname as user_surname,
                    b.id as building_id, b.number_of_floors,
                    a.id as address_id, a.street as street_name, a.number as street_number,
                    n.id as neighborhood_id, n.name as neighborhood_name,
                    c.id as city_id, c.name as city_name,
                    cntry.id as country_id, cntry.name as country_name, cntry.label as country_label
                FROM building_access_request bar
                JOIN users u ON bar.user_id = u.id
                JOIN building b ON bar.building_id = b.id
                JOIN address a ON b.address_id = a.id
                JOIN neighborhood n ON b.neighborhood_id = n.id
                JOIN city c ON b.city_id = c.id
                JOIN country cntry ON c.country_id = cntry.id
                WHERE b.manager_id = @ManagerId
                ORDER BY bar.created_at DESC";

            IDbDataParameter param = command.CreateParameter();
            param.ParameterName = "@ManagerId";
            param.Value = managerId;
            command.Parameters.Add(param);

            using IDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                Country country = new(
                    id: Convert.ToInt64(reader["country_id"]),
                    name: reader["country_name"].ToString() ?? string.Empty,
                    label: reader["country_label"].ToString() ?? string.Empty
                );

                City city = new(
                    id: Convert.ToInt64(reader["city_id"]),
                    name: reader["city_name"].ToString() ?? string.Empty,
                    country: country
                );

                Neighborhood neighborhood = new(
                    id: Convert.ToInt64(reader["neighborhood_id"]),
                    name: reader["neighborhood_name"].ToString() ?? string.Empty,
                    city: city
                );

                Address address = new(
                    id: Convert.ToInt64(reader["address_id"]),
                    street: reader["street_name"].ToString() ?? string.Empty,
                    number: Convert.ToInt32(reader["street_number"])
                );

                User resident = new(
                    id: Convert.ToInt64(reader["user_id"]),
                    name: reader["user_name"].ToString() ?? string.Empty,
                    surname: reader["user_surname"].ToString() ?? string.Empty
                );

                Building building = new(
                    id: Convert.ToInt64(reader["building_id"]),
                    manager: null!,
                    address: address,
                    neighborhood: neighborhood,
                    city: city,
                    numberOfFloors: Convert.ToInt32(reader["number_of_floors"]),
                    floors: null!,
                    pathToImages: null!
                );

                BuildingAccessRequestStatus status = Enum.Parse<BuildingAccessRequestStatus>(reader.GetString(3), true);
                string rejectionReason = reader.IsDBNull(4) ? null! : reader.GetString(4);
                DateOnly createdAt = DateOnly.FromDateTime(reader.GetDateTime(2));

                BuildingAccessRequest request = new(
                    id: reader.GetInt64(0),
                    resident: resident,
                    building: building,
                    apartmentNumber: reader.GetInt32(1),
                    createdAt: createdAt,
                    status: status,
                    rejectionReason: rejectionReason
                );

                requests.Add(request);
            }

            return requests;
        }


        //vraca sve zahtjeve nekog stanarar

        public List<BuildingAccessRequest> GetAllByResidentId(long residentId)
        {
            List<BuildingAccessRequest> requests = new();
            IDbCommand command = _uow.Connection.CreateCommand();

            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }

            command.CommandText = @"
                SELECT 
                    bar.id, bar.apartment_number, bar.created_at, bar.status, bar.rejection_reason,
                    u.id as user_id, u.name as user_name, u.surname as user_surname,
                    b.id as building_id, b.number_of_floors,
                    a.id as address_id, a.street as street_name, a.number as street_number,
                    n.id as neighborhood_id, n.name as neighborhood_name,
                    c.id as city_id, c.name as city_name,
                    cntry.id as country_id, cntry.name as country_name, cntry.label as country_label
                FROM building_access_request bar
                JOIN users u ON bar.user_id = u.id
                JOIN building b ON bar.building_id = b.id
                JOIN address a ON b.address_id = a.id
                JOIN neighborhood n ON b.neighborhood_id = n.id
                JOIN city c ON b.city_id = c.id
                JOIN country cntry ON c.country_id = cntry.id
                WHERE bar.user_id = @ResidentId
                ORDER BY bar.created_at DESC";

            IDbDataParameter param = command.CreateParameter();
            param.ParameterName = "@ResidentId";
            param.Value = residentId;
            command.Parameters.Add(param);

            using IDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                Country country = new(
                    id: Convert.ToInt64(reader["country_id"]),
                    name: reader["country_name"].ToString() ?? string.Empty,
                    label: reader["country_label"].ToString() ?? string.Empty
                );

                City city = new(
                    id: Convert.ToInt64(reader["city_id"]),
                    name: reader["city_name"].ToString() ?? string.Empty,
                    country: country
                );

                Neighborhood neighborhood = new(
                    id: Convert.ToInt64(reader["neighborhood_id"]),
                    name: reader["neighborhood_name"].ToString() ?? string.Empty,
                    city: city
                );

                Address address = new(
                    id: Convert.ToInt64(reader["address_id"]),
                    street: reader["street_name"].ToString() ?? string.Empty,
                    number: Convert.ToInt32(reader["street_number"])
                );

                User resident = new(
                    id: Convert.ToInt64(reader["user_id"]),
                    name: reader["user_name"].ToString() ?? string.Empty,
                    surname: reader["user_surname"].ToString() ?? string.Empty
                );

                Building building = new(
                    id: Convert.ToInt64(reader["building_id"]),
                    manager: null!,
                    address: address,
                    neighborhood: neighborhood,
                    city: city,
                    numberOfFloors: Convert.ToInt32(reader["number_of_floors"]),
                    floors: null!,
                    pathToImages: null!
                );

                BuildingAccessRequestStatus status = Enum.Parse<BuildingAccessRequestStatus>(reader.GetString(3), true);
                string rejectionReason = reader.IsDBNull(4) ? null! : reader.GetString(4);
                DateOnly createdAt = DateOnly.FromDateTime(reader.GetDateTime(2));

                BuildingAccessRequest request = new(
                    id: reader.GetInt64(0),
                    resident: resident,
                    building: building,
                    apartmentNumber: reader.GetInt32(1),
                    createdAt: createdAt,
                    status: status,
                    rejectionReason: rejectionReason
                );

                requests.Add(request);
            }

            return requests;
        }

        public void Delete(long requestId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();

            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }

            command.CommandText = "DELETE FROM building_access_request WHERE id = @Id";

            IDbDataParameter param = command.CreateParameter();
            param.ParameterName = "@Id";
            param.Value = requestId;
            command.Parameters.Add(param);

            command.ExecuteNonQuery();
        }



        public BuildingAccessRequest? GetById(long id)
        {
            IDbCommand command = _uow.Connection.CreateCommand();

            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }

            command.CommandText = @"
                SELECT 
                    bar.id, bar.apartment_number, bar.created_at, bar.status, bar.rejection_reason,
                    u.id as user_id, u.name as user_name, u.surname as user_surname,
                    b.id as building_id, b.number_of_floors,
                    a.id as address_id, a.street as street_name, a.number as street_number,
                    n.id as neighborhood_id, n.name as neighborhood_name,
                    c.id as city_id, c.name as city_name,
                    cntry.id as country_id, cntry.name as country_name, cntry.label as country_label
                FROM building_access_request bar
                JOIN users u ON bar.user_id = u.id
                JOIN building b ON bar.building_id = b.id
                JOIN address a ON b.address_id = a.id
                JOIN neighborhood n ON b.neighborhood_id = n.id
                JOIN city c ON b.city_id = c.id
                JOIN country cntry ON c.country_id = cntry.id
                WHERE bar.id = @Id";

            IDbDataParameter param = command.CreateParameter();
            param.ParameterName = "@Id";
            param.Value = id;
            command.Parameters.Add(param);

            using IDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                Country country = new(
                    id: Convert.ToInt64(reader["country_id"]),
                    name: reader["country_name"].ToString() ?? string.Empty,
                    label: reader["country_label"].ToString() ?? string.Empty
                );

                City city = new(
                    id: Convert.ToInt64(reader["city_id"]),
                    name: reader["city_name"].ToString() ?? string.Empty,
                    country: country
                );

                Neighborhood neighborhood = new(
                    id: Convert.ToInt64(reader["neighborhood_id"]),
                    name: reader["neighborhood_name"].ToString() ?? string.Empty,
                    city: city
                );

                Address address = new(
                    id: Convert.ToInt64(reader["address_id"]),
                    street: reader["street_name"].ToString() ?? string.Empty,
                    number: Convert.ToInt32(reader["street_number"])
                );

                User resident = new(
                    id: Convert.ToInt64(reader["user_id"]),
                    name: reader["user_name"].ToString() ?? string.Empty,
                    surname: reader["user_surname"].ToString() ?? string.Empty
                );

                Building building = new(
                    id: Convert.ToInt64(reader["building_id"]),
                    manager: null!,
                    address: address,
                    neighborhood: neighborhood,
                    city: city,
                    numberOfFloors: Convert.ToInt32(reader["number_of_floors"]),
                    floors: null!,
                    pathToImages: null!
                );

                BuildingAccessRequestStatus status = ParseStatus(reader.GetString(3));
                string rejectionReason = reader.IsDBNull(4) ? null! : reader.GetString(4);
                DateOnly createdAt = DateOnly.FromDateTime(reader.GetDateTime(2));

                return new BuildingAccessRequest(
                    id: reader.GetInt64(0),
                    resident: resident,
                    building: building,
                    apartmentNumber: reader.GetInt32(1),
                    createdAt: createdAt,
                    status: status,
                    rejectionReason: rejectionReason
                );
            }

            return null;
        }

    }
}


