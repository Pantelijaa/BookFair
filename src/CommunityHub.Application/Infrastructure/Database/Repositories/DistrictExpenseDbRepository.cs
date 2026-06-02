using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class DistrictExpenseDbRepository : BaseDbRepository, IDistrictExpenseRepository
    {
        public DistrictExpenseDbRepository(IDbSession dbSession) : base(dbSession) { }

        public long Insert(DistrictExpense expense)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO district_expense (district_id, amount, category, description, recorded_at)
                VALUES (@districtId, @amount, @category, @description, @recordedAt)
                RETURNING id");

            AddParameter(command, "@districtId", expense.DistrictId);
            AddParameter(command, "@amount", expense.Amount);
            AddParameter(command, "@category", expense.Category.ToString());
            AddParameter(command, "@description", expense.Description);
            AddParameter(command, "@recordedAt", expense.RecordedAt);

            return Convert.ToInt64(command.ExecuteScalar());
        }

        public List<DistrictExpense> GetByDistrictId(long districtId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT id, district_id, amount, category, description, recorded_at
                FROM district_expense
                WHERE district_id = @districtId
                ORDER BY recorded_at DESC");

            AddParameter(command, "@districtId", districtId);
            return ReadList(command, MapReaderToEntity);
        }

        public List<DistrictExpense> GetByDistrictAndCategory(long districtId, DonationCategory category)
        {
            IDbCommand command = CreateCommand(@"
                SELECT id, district_id, amount, category, description, recorded_at
                FROM district_expense
                WHERE district_id = @districtId AND category = @category
                ORDER BY recorded_at DESC");

            AddParameter(command, "@districtId", districtId);
            AddParameter(command, "@category", category.ToString());
            return ReadList(command, MapReaderToEntity);
        }

        private DistrictExpense MapReaderToEntity(IDataReader reader)
        {
            long id = reader.GetInt64(0);
            long districtId = reader.GetInt64(1);
            decimal amount = reader.GetDecimal(2);
            var category = Enum.Parse<DonationCategory>(reader.GetString(3));
            string description = reader.GetString(4);
            DateTime recordedAt = reader.GetDateTime(5);

            return new DistrictExpense(id, districtId, amount, category, description, recordedAt);
        }
    }
}