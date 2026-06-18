using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class CoordinatorReviewDbRepository : BaseDbRepository, ICoordinatorReviewRepository
    {
        public CoordinatorReviewDbRepository(IDbSession dbSession) : base(dbSession) { }

        public long Insert(CoordinatorReview review)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO coordinator_review (citizen_id, district_id, rating, explanation, created_at, report_count, is_removed)
                VALUES (@citizenId, @districtId, @rating, @explanation, @createdAt, @reportCount, @isRemoved)
                RETURNING id");

            AddParameter(command, "@citizenId", review.CitizenId);
            AddParameter(command, "@districtId", review.DistrictId);
            AddParameter(command, "@rating", review.Rating);
            AddParameter(command, "@explanation", review.Explanation);
            AddParameter(command, "@createdAt", review.CreatedAt);
            AddParameter(command, "@reportCount", review.ReportCount);
            AddParameter(command, "@isRemoved", review.IsRemoved);

            return Convert.ToInt64(command.ExecuteScalar());
        }

        public CoordinatorReview? GetById(long id)
        {
            IDbCommand command = CreateCommand(@"
                SELECT cr.id, cr.citizen_id, cr.district_id, cr.rating, cr.explanation,
                       cr.created_at, cr.report_count, cr.is_removed, cr.privileged_report_count,
                       u.id AS user_id, u.name, u.surname
                FROM coordinator_review cr
                JOIN citizen c ON c.id = cr.citizen_id
                JOIN users u ON u.id = c.user_id
                WHERE cr.id = @id");

            AddParameter(command, "@id", id);
            return ReadSingle(command, MapReaderToEntity);
        }

        public List<CoordinatorReview> GetByDistrictId(long districtId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT cr.id, cr.citizen_id, cr.district_id, cr.rating, cr.explanation,
                       cr.created_at, cr.report_count, cr.is_removed, cr.privileged_report_count,
                       u.id AS user_id, u.name, u.surname
                FROM coordinator_review cr
                JOIN citizen c ON c.id = cr.citizen_id
                JOIN users u ON u.id = c.user_id
                WHERE cr.district_id = @districtId
                ORDER BY cr.created_at DESC");

            AddParameter(command, "@districtId", districtId);
            return ReadList(command, MapReaderToEntity);
        }
        public Double GetAverageRatingForCoordinator(long coordinatorId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT AVG(rating) 
                FROM coordinator_review cr JOIN district d ON cr.district_id = d.id
                WHERE created_at >= NOW() - INTERVAL '1 month' AND is_removed = FALSE AND d.coordinator_id = @coordinatorId");
            AddParameter(command, "@coordinatorId", coordinatorId);

            var result = ReadSingle(command, MapReaderToAverageRating);

            return result?.AverageRating ?? 0.0;
        }
        public List<CoordinatorReview> GetByCoordinatorId(long coordinatorId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT cr.id, cr.citizen_id, cr.district_id, cr.rating, cr.explanation,
                       cr.created_at, cr.report_count, cr.is_removed, cr.privileged_report_count,
                       u.id AS user_id, u.name, u.surname
                FROM coordinator_review cr
                JOIN citizen c ON c.id = cr.citizen_id
                JOIN users u ON u.id = c.user_id
                JOIN district d ON d.id = cr.district_id
                WHERE d.coordinator_id = @coordinatorId
                ORDER BY cr.created_at DESC");

            AddParameter(command, "@coordinatorId", coordinatorId);
            return ReadList(command, MapReaderToEntity);
        }

        public CoordinatorReview? GetByCitizenAndDistrictInCurrentMonth(long citizenId, long districtId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT cr.id, cr.citizen_id, cr.district_id, cr.rating, cr.explanation,
                       cr.created_at, cr.report_count, cr.is_removed, cr.privileged_report_count,
                       u.id AS user_id, u.name, u.surname
                FROM coordinator_review cr
                JOIN citizen c ON c.id = cr.citizen_id
                JOIN users u ON u.id = c.user_id
                WHERE cr.citizen_id = @citizenId
                  AND cr.district_id = @districtId
                  AND EXTRACT(YEAR FROM cr.created_at) = EXTRACT(YEAR FROM NOW())
                  AND EXTRACT(MONTH FROM cr.created_at) = EXTRACT(MONTH FROM NOW())
                LIMIT 1");

            AddParameter(command, "@citizenId", citizenId);
            AddParameter(command, "@districtId", districtId);
            return ReadSingle(command, MapReaderToEntity);
        }

        public int GetRemovedReviewCountByCitizen(long citizenId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT COUNT(*)
                FROM coordinator_review
                WHERE citizen_id = @citizenId AND is_removed = TRUE");

            AddParameter(command, "@citizenId", citizenId);
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public void Update(CoordinatorReview review)
        {
            IDbCommand command = CreateCommand(@"
                UPDATE coordinator_review
                SET report_count            = @reportCount,
                    is_removed              = @isRemoved,
                    privileged_report_count = @privilegedReportCount
                WHERE id = @id");

            AddParameter(command, "@reportCount", review.ReportCount);
            AddParameter(command, "@isRemoved", review.IsRemoved);
            AddParameter(command, "@privilegedReportCount", review.PrivilegedReportCount);
            AddParameter(command, "@id", review.Id);

            command.ExecuteNonQuery();
        }

        public bool HasCitizenReported(long reviewId, long citizenId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT COUNT(*)
                FROM coordinator_review_report
                WHERE review_id = @reviewId AND citizen_id = @citizenId");

            AddParameter(command, "@reviewId", reviewId);
            AddParameter(command, "@citizenId", citizenId);
            return Convert.ToInt32(command.ExecuteScalar()) > 0;
        }

        public void InsertReport(long reviewId, long citizenId)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO coordinator_review_report (review_id, citizen_id)
                VALUES (@reviewId, @citizenId)
                ON CONFLICT DO NOTHING");

            AddParameter(command, "@reviewId", reviewId);
            AddParameter(command, "@citizenId", citizenId);
            command.ExecuteNonQuery();
        }

        private CoordinatorReview MapReaderToEntity(IDataReader reader)
        {
            long id = reader.GetInt64(0);
            long citizenId = reader.GetInt64(1);
            long districtId = reader.GetInt64(2);
            int rating = reader.GetInt32(3);
            string? explanation = reader.IsDBNull(4) ? null : reader.GetString(4);
            DateTime createdAt = reader.GetDateTime(5);
            int reportCount = reader.GetInt32(6);
            bool isRemoved = reader.GetBoolean(7);
            int privilegedReportCount = reader.GetInt32(8);

            long userId = reader.GetInt64(9);
            string name = reader.GetString(10);
            string surname = reader.GetString(11);

            var review = new CoordinatorReview(id, citizenId, districtId, rating, explanation, createdAt, reportCount, isRemoved, privilegedReportCount);
            review.Citizen = new Citizen(
                new User(userId, name, surname),
                new Address(0, string.Empty, 0));
            return review;
        }
        private RatingResult MapReaderToAverageRating(IDataReader reader)
        {
            return new RatingResult(reader.IsDBNull(0) ? 0.0 : reader.GetDouble(0));
        }
        private record RatingResult(double AverageRating);
    }
}