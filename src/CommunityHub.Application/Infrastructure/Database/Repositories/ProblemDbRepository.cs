using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Infrastructure.Session;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class ProblemDbRepository : BaseDbRepository, IProblemRepository
    {
        public ProblemDbRepository(IDbSession dbSession) : base(dbSession) { }

        public List<Problem> GetAllByBuildingId(long buildingId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT p.id, p.reporter_id, p.building_id, p.description, p.priority_level, p.status, p.created_at,
                       u.name AS reporter_name, u.surname AS reporter_surname,
                       a.street AS address_street, a.number AS address_number
                FROM problem p
                JOIN users u ON p.reporter_id = u.id
                JOIN building b ON p.building_id = b.id
                JOIN address a ON b.address_id = a.id
                WHERE p.building_id = @buildingId
                ORDER BY p.created_at DESC");

            AddParameter(command, "@buildingId", buildingId);
            return ReadList(command, MapReaderToProblem);
        }

        public Problem? GetById(long id)
        {
            IDbCommand command = CreateCommand(@"
                SELECT p.id, p.reporter_id, p.building_id, p.description, p.priority_level, p.status, p.created_at,
                       u.name AS reporter_name, u.surname AS reporter_surname,
                       a.street AS address_street, a.number AS address_number
                FROM problem p
                JOIN users u ON p.reporter_id = u.id
                JOIN building b ON p.building_id = b.id
                JOIN address a ON b.address_id = a.id
                WHERE p.id = @id");
            AddParameter(command, "id", id);
            return ReadSingle(command, MapReaderToProblem);
        }

        public long Update(Problem problem)
        {
            IDbCommand command = CreateCommand(@"
                UPDATE problem
                SET description = @description, priority_level = @priorityLevel::problem_priority_level, status = @status::problem_status
                WHERE id = @id;
            ");
            AddParameter(command, "@id", problem.Id);
            AddParameter(command, "@description", problem.Description);
            AddParameter(command, "@priorityLevel", problem.Priority.ToString());
            AddParameter(command, "@status", problem.Status.ToString());
            command.ExecuteNonQuery();
            return problem.Id;
        }

        private Problem MapReaderToProblem(IDataReader reader)
        {
            long id = Convert.ToInt64(reader["id"]);
            long reporterId = Convert.ToInt64(reader["reporter_id"]);
            long buildingId = Convert.ToInt64(reader["building_id"]);
            string description = reader["description"].ToString()!;
            PriorityLevel priority = Enum.Parse<PriorityLevel>(reader["priority_level"].ToString()!);
            Status status = Enum.Parse<Status>(reader["status"].ToString()!);
            DateOnly createdAt = DateOnly.FromDateTime(reader.GetDateTime(6));
            string reporterName = reader["reporter_name"].ToString()!;
            string reporterSurname = reader["reporter_surname"].ToString()!;
            string addressStreet = reader["address_street"].ToString()!;
            int addressNumber = Convert.ToInt32(reader["address_number"]);
            User reporter = new(reporterId, reporterName, reporterSurname);
            Address address = new(addressStreet, addressNumber);
            Building building = new(buildingId, address);
            return new Problem(id, reporter, building, description, priority, status, createdAt);

        }
    }
}
