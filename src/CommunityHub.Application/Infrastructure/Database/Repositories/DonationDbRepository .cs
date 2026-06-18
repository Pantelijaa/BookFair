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
            // Kolone: 0=d.id  1=d.citizen_id  2=d.amount  3=d.category_id
            //         4=dc.name  5=d.donated_at  6=dc.district_id  7=d2.name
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
        public List<Donation> GetByCategoryId(long categoryId)
        {
            // Kolone: 0=d.id  1=d.citizen_id  2=d.amount  3=d.category_id
            //         4=dc.name  5=d.donated_at  6=dc.district_id  7=d2.name
            IDbCommand command = CreateCommand(@"
                SELECT d.id, d.citizen_id, d.amount, d.category_id, dc.name, d.donated_at, dc.district_id, d2.name
                FROM donation d
                JOIN district_category dc ON d.category_id = dc.id
                JOIN district d2 ON dc.district_id = d2.id
                WHERE dc.id = @categoryId
                ORDER BY d.donated_at DESC");
            AddParameter(command, "@categoryId", categoryId);
            return ReadList(command, MapReaderToEntity);
        }

        public Donation? GetLastByCitizenAndDistrict(long citizenId, long districtId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT d.id, d.citizen_id, d.amount, d.category_id, dc.name, d.donated_at, dc.district_id, d2.name
                FROM donation d
                JOIN district_category dc ON d.category_id = dc.id
                JOIN district d2 ON dc.district_id = d2.id
                WHERE d.citizen_id = @citizenId AND dc.district_id = @districtId
                ORDER BY d.donated_at DESC
                LIMIT 1");

            AddParameter(command, "@citizenId", citizenId);
            AddParameter(command, "@districtId", districtId);
            return ReadSingle(command, MapReaderToEntity);
        }

        private Donation MapReaderToEntity(IDataReader reader)
        {
            long id = reader.GetInt64(0);
            long citizenId = reader.GetInt64(1);
            decimal amount = reader.GetDecimal(2);
            long categoryId = reader.GetInt64(3);
            string categoryName = reader.GetString(4);
            DateTime donatedAt = reader.GetDateTime(5);
            long districtId = reader.GetInt64(6);
            string districtName = reader.GetString(7);

            var district = new District(districtId, null!, districtName, null!, null!, null!, null!);
            var category = new BudgetCategory(categoryId, district, categoryName, 0, 0);

            return new Donation(id, citizenId, amount, category, donatedAt);
        }
    }
}