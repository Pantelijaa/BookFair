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
                INSERT INTO donation (citizen_id, district_id, amount, category, donated_at)
                VALUES (@citizenId, @districtId, @amount, @category, @donatedAt)
                RETURNING id");

            AddParameter(command, "@citizenId", donation.CitizenId);
            AddParameter(command, "@districtId", donation.DistrictId);
            AddParameter(command, "@amount", donation.Amount);
            AddParameter(command, "@category", donation.Category.ToString());
            AddParameter(command, "@donatedAt", donation.DonatedAt);

            return Convert.ToInt64(command.ExecuteScalar());
        }

        public List<Donation> GetByDistrictId(long districtId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT id, citizen_id, district_id, amount, category, donated_at
                FROM donation
                WHERE district_id = @districtId
                ORDER BY donated_at DESC");

            AddParameter(command, "@districtId", districtId);
            return ReadList(command, MapReaderToEntity);
        }

        private Donation MapReaderToEntity(IDataReader reader)
        {
            long id = reader.GetInt64(0);
            long citizenId = reader.GetInt64(1);
            long districtId = reader.GetInt64(2);
            decimal amount = reader.GetDecimal(3);
            var category = Enum.Parse<DonationCategory>(reader.GetString(4));
            DateTime donatedAt = reader.GetDateTime(5);

            return new Donation(id, citizenId, districtId, amount, category, donatedAt);
        }
    }
}