using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class BuildingAccessRequestDbRepository : BaseDbRepository, IBuildingAccessRequestRepository
    {
        public BuildingAccessRequestDbRepository(IUnitOfWork uow) : base(uow) {}

        // Upisuje novi zahtev u bazu i vraća dodijeljeni ID
        public long Insert(BuildingAccessRequest request)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO building_access_request 
                    (user_id, building_id, apartment_number, created_at, status, rejection_reason)
                VALUES 
                    (@userId, @buildingId, @apartmentNumber, @createdAt, @status::access_request_status, @rejectionReason)
                RETURNING id;");

            AddParameter(command, "@userId", request.Resident.Id);
            AddParameter(command, "@buildingId", request.Building.Id);
            AddParameter(command, "@apartmentNumber", request.ApartmentNumber);
            AddParameter(command, "@createdAt", request.CreatedAt.ToDateTime(TimeOnly.MinValue));
            AddParameter(command, "@status", StatusToString(request.Status));
            AddParameter(command, "@rejectionReason", request.RejectionReason);

            return Convert.ToInt64(command.ExecuteScalar());
        }

        public void Update(BuildingAccessRequest request)
        {
            IDbCommand command = CreateCommand(@"
                UPDATE building_access_request 
                SET 
                    user_id = @userId,
                    building_id = @buildingId,
                    apartment_number = @apartmentNumber,
                    created_at = @createdAt,
                    status = @status::access_request_status,
                    rejection_reason = @rejectionReason
                WHERE id = @id;");

            AddParameter(command, "@id", request.Id);
            AddParameter(command, "@userId", request.Resident.Id);
            AddParameter(command, "@buildingId", request.Building.Id);
            AddParameter(command, "@apartmentNumber", request.ApartmentNumber);
            AddParameter(command, "@createdAt", request.CreatedAt);
            AddParameter(command, "@status", StatusToString(request.Status));
            AddParameter(command, "@rejectionReason", request.RejectionReason);

            command.ExecuteNonQuery();
        }

        public List<BuildingAccessRequest> GetAllByManagerId(long managerId, BuildingAccessRequestQuery query)
        {
            string sortOrder = query.SortAscending ? "ASC" : "DESC";
            string filterCondition = string.IsNullOrEmpty(query.StatusFilter) || query.StatusFilter == "All" 
                ? "" 
                : " AND bar.status = @statusFilter::access_request_status";

            IDbCommand command = CreateCommand($@"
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
                WHERE b.manager_id = @ManagerId {filterCondition}
                ORDER BY bar.created_at {sortOrder}");

            AddParameter(command, "@ManagerId", managerId);
            if (!string.IsNullOrEmpty(query.StatusFilter) && query.StatusFilter != "All")
            {
                AddParameter(command, "@statusFilter", query.StatusFilter.ToLowerInvariant());
            }

            return ReadList(command, MapReaderToBuildingAccessRequest);
        }


        //vraca sve zahtjeve nekog stanarar
        public List<BuildingAccessRequest> GetAllByResidentId(long residentId)
        {
            IDbCommand command = CreateCommand(@"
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
                ORDER BY bar.created_at DESC");

            AddParameter(command, "@ResidentId", residentId);

            return ReadList(command, MapReaderToBuildingAccessRequest);
        }

        public void Delete(long requestId)
        {
            IDbCommand command = CreateCommand("DELETE FROM building_access_request WHERE id = @Id");
            AddParameter(command, "@Id", requestId);

            command.ExecuteNonQuery();
        }



        public BuildingAccessRequest? GetById(long id)
        {
            IDbCommand command = CreateCommand(@"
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
                WHERE bar.id = @Id");

            AddParameter(command, "@Id", id);

            return ReadSingle(command, MapReaderToBuildingAccessRequest);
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

        private BuildingAccessRequest MapReaderToBuildingAccessRequest(IDataReader reader)
        {

            User resident = new(
                id: Convert.ToInt64(reader["user_id"]),
                name: reader["user_name"].ToString()!,
                surname: reader["user_surname"].ToString()!
            );

            Building building = MapReaderToBuilding(reader);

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

        private Building MapReaderToBuilding(IDataReader reader)
        {
            Country country = new(
                id: Convert.ToInt64(reader["country_id"]),
                name: reader["country_name"].ToString()!,
                label: reader["country_label"].ToString()!
            );

            City city = new(
                id: Convert.ToInt64(reader["city_id"]),
                name: reader["city_name"].ToString()!,
                country: country
            );

            Neighborhood neighborhood = new(
                id: Convert.ToInt64(reader["neighborhood_id"]),
                name: reader["neighborhood_name"].ToString()!,
                city: city
            );

            Address address = new(
                id: Convert.ToInt64(reader["address_id"]),
                street: reader["street_name"].ToString()!,
                number: Convert.ToInt32(reader["street_number"])
            );

            return new Building(
                id: Convert.ToInt64(reader["building_id"]),
                manager: null!,
                address: address,
                neighborhood: neighborhood,
                city: city,
                numberOfFloors: Convert.ToInt32(reader["number_of_floors"]),
                floors: null!,
                pathToImages: null!
            );
        }
    }
}


