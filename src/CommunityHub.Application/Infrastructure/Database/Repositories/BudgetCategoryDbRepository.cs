using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class BudgetCategoryDbRepository : BaseDbRepository, IBudgetCategoryRepository
    {
        public BudgetCategoryDbRepository(IDbSession dbSession) : base(dbSession)
        {
        }
        public BudgetCategory? GetById(long id)
        {
            IDbCommand command = CreateCommand(@"
                SELECT  dc.id,
                        dc.name,
                        d.id,
                        d.name,
                        COALESCE(don.total, 0) AS total_donations,
                        COALESCE(de.total, 0)  AS total_expenses
                    FROM district_category dc 
                    LEFT JOIN district d ON dc.district_id = d.id 
                    LEFT JOIN (
                        SELECT category_id, SUM(amount) AS total
                        FROM donation
                        GROUP BY category_id
                    ) don ON dc.id = don.category_id 
                    LEFT JOIN (
                        SELECT category_id, SUM(amount) AS total
                        FROM district_expense
                        GROUP BY category_id
                    ) de ON dc.id = de.category_id
                    WHERE dc.id = @id
            ");
            AddParameter(command, "@id", id);
            return ReadSingle<BudgetCategory>(command, MapReaderToEntity);
        }
        public List<BudgetCategory> GetAllForDistrict(long districtId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT  dc.id,
                        dc.name,
                        d.id,
                        d.name,
                        COALESCE(don.total, 0) AS total_donations,
                        COALESCE(de.total, 0)  AS total_expenses
                    FROM district_category dc 
                    LEFT JOIN district d ON dc.district_id = d.id 
                    LEFT JOIN (
                        SELECT category_id, SUM(amount) AS total
                        FROM donation
                        GROUP BY category_id
                    ) don ON dc.id = don.category_id 
                    LEFT JOIN (
                        SELECT category_id, SUM(amount) AS total
                        FROM district_expense
                        GROUP BY category_id
                    ) de ON dc.id = de.category_id
                    WHERE dc.district_id = @districtId
            ");
            AddParameter(command, "@districtId", districtId);
            return ReadList<BudgetCategory>(command, MapReaderToEntity);
        }

        private BudgetCategory MapReaderToEntity(IDataReader reader)
        {
            long id = reader.GetInt64(0);
            string name = reader.GetString(1);
            long districtId = reader.GetInt64(2);
            string districtName = reader.GetString(3);
            decimal amountCollected = reader.GetDecimal(4);
            decimal amountSpent = reader.GetDecimal(5);
            District district = new District(districtId, null!, districtName, null, null, null!, null);
            return new BudgetCategory(id, district, name, amountCollected, amountSpent);
        }
    }
}
