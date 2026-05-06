using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Connections;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class DistrictImageDbRepository : BaseDbRepository, IDistrictImageRepository
    {
        public DistrictImageDbRepository(IDbSession dbSession) : base(dbSession) {}
        
        public void Insert(DistrictImage img, long districtId)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO district_image (district_id, url)
                VALUES (@district_id, @url);");

            AddParameter(command, "@district_id", districtId);
            AddParameter(command, "@url", img.Url);

            command.ExecuteNonQuery();
        }
    }
}



