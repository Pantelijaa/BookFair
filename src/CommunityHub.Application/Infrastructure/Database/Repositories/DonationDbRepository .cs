using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class DonationDbRepository : BaseDbRepository, IDonationRepository
    {
        public DonationDbRepository(IDbSession dbSession) : base(dbSession) { }

        public long Insert(Donation donation)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO donation (citizen_id, amount, category_id, donated_at)
                VALUES (@citizenId, @amount, @category_id, @donatedAt)
                RETURNING id");

            AddParameter(command, "@citizenId", donation.Citizen.Id);
            AddParameter(command, "@amount", donation.Amount);
            AddParameter(command, "@category_id", donation.Category.Id);
            AddParameter(command, "@donatedAt", donation.DonatedAt);

            return Convert.ToInt64(command.ExecuteScalar());
        }

        public List<Donation> GetByDistrictId(long districtId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT d.id, d.citizen_id, d.amount, d.category_id, dc.name, d.donated_at, dc.district_id, d2.name
                FROM donation d
                JOIN district_category dc ON d.category_id = dc.id
                JOIN district d2 ON dc.district_id = d2.id
                WHERE dc.district_id = @districtId
                ORDER BY d.donated_at DESC");

            AddParameter(command, "@districtId", districtId);
            return ReadList(command, MapReaderToEntity);
        }

        private Donation MapReaderToEntity(IDataReader reader)
        {
            long id = reader.GetInt64(0);
            long citizenId = reader.GetInt64(1);
            long districtId = reader.GetInt64(2);
            decimal amount = reader.GetDecimal(3);
            long categoryId = reader.GetInt64(4);
            string categoryName = reader.GetString(5);
            long districtCategoryId = reader.GetInt64(6);
            string districtCategoryName = reader.GetString(7);
            var district = new District(districtId,null!, districtCategoryName,null!,null!,null!,null!);
            var category = new BudgetCategory(categoryId,district, categoryName,0,0);
            DateTime donatedAt = reader.GetDateTime(8);

            return new Donation(id, citizenId, amount, category, donatedAt);
        }
    }
}