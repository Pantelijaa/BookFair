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
                INSERT INTO district_expense (amount, category_id, description, recorded_at)
                VALUES (@amount, @category_id, @description, @recordedAt)
                RETURNING id");

            AddParameter(command, "@amount", expense.Amount);
            AddParameter(command, "@category_id", expense.Category.Id);
            AddParameter(command, "@description", expense.Description);
            AddParameter(command, "@recordedAt", expense.RecordedAt);

            return Convert.ToInt64(command.ExecuteScalar());
        }

        public List<DistrictExpense> GetByDistrictId(long districtId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT de.id, de.amount, de.category_id,dc.name, de.description, de.recorded_at, dc.district_id, d.name
                FROM district_expense de
                JOIN district_category dc ON de.category_id = dc.id
                JOIN district d ON dc.district_id = d.id
                WHERE dc.district_id = @districtId
                ORDER BY de.recorded_at DESC");

            AddParameter(command, "@districtId", districtId);
            return ReadList(command, MapReaderToEntity);
        }

        public List<DistrictExpense> GetByDistrictAndCategory(long districtId, long categoryId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT de.id, de.amount, de.category_id,dc.name, de.description, de.recorded_at, dc.district_id, d.name
                FROM district_expense de
                JOIN district_category dc ON de.category_id = dc.id
                JOIN district d ON dc.district_id = d.id
                WHERE dc.district_id = @districtId AND de.category_id = @categoryId
                ORDER BY de.recorded_at DESC");

            AddParameter(command, "@districtId", districtId);
            AddParameter(command, "@categoryId", categoryId);
            return ReadList(command, MapReaderToEntity);
        }

        public List<DistrictExpense> GetByCategoryId(long categoryId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT de.id, de.amount, de.category_id,dc.name, de.description, de.recorded_at, dc.district_id, d.name
                FROM district_expense de
                JOIN district_category dc ON de.category_id = dc.id
                JOIN district d ON dc.district_id = d.id
                WHERE de.category_id = @categoryId
                ORDER BY de.recorded_at DESC");
            AddParameter(command, "@categoryId", categoryId);
            return ReadList(command, MapReaderToEntity);
        }

        private DistrictExpense MapReaderToEntity(IDataReader reader)
        {
            long id = reader.GetInt64(0);
            decimal amount = reader.GetDecimal(1);
            long categoryId = reader.GetInt64(2);
            string categoryName = reader.GetString(3);
            string description = reader.GetString(4);
            DateTime recordedAt = reader.GetDateTime(5);
            long districtId = reader.GetInt64(6);
            string districtName = reader.GetString(7);
            var district = new District(districtId,null!, districtName,null!,null!,null!,null!);
            var budgetCategory = new BudgetCategory(categoryId,district, categoryName,0,0);
            return new DistrictExpense(id, amount, budgetCategory, description, recordedAt);
        }
    }
}