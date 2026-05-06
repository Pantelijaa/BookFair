using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Connections;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class BuildingImageDbRepository : BaseDbRepository, IBuildingImageRepository
    {
        
        public BuildingImageDbRepository(IDbSession dbSession) : base(dbSession) {}

        public void Insert(BuildingImage img, long buildingId)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO building_image (building_id, url)
                VALUES (@building_id, @url);");
            
            AddParameter(command, "@building_id", buildingId);
            AddParameter(command, "@url", img.Url);

            command.ExecuteNonQuery();
        }
    }
}
