using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Connections;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class NeighborhoodDbRepository : BaseDbRepository, INeighborhoodRepository
    {
        
        public NeighborhoodDbRepository(IDbSession dbSession) : base(dbSession) {}

        public Neighborhood? GetById(long id)
        {
            IDbCommand command = CreateCommand(@"
                SELECT n.id, n.name, c.id, c.name, cntry.id, cntry.name, cntry.label
                FROM neighborhood n
                JOIN city c ON n.city_id = c.id
                JOIN country cntry ON c.country_id = cntry.id
                WHERE n.id = @id");
            AddParameter(command, "@id", id);
            
            return ReadSingle(command, MapReaderToNeighborhood);
        }
        
        public List<Neighborhood> GetNeighborhoodsByCityId(long cityId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT n.id, n.name, c.id, c.name, cntry.id, cntry.name, cntry.label
                FROM neighborhood n
                JOIN city c ON n.city_id = c.id
                JOIN country cntry ON c.country_id = cntry.id
                WHERE c.id = @cityId");
            AddParameter(command, "@cityId", cityId);
            
            return ReadList(command, MapReaderToNeighborhood);
        }

        private Neighborhood MapReaderToNeighborhood(IDataReader reader)
        {
            long neighborhoodId = reader.GetInt64(0);
            string neighborhoodName = reader.GetString(1);
            long cityIdFromDb = reader.GetInt64(2);
            string cityName = reader.GetString(3);
            long countryId = reader.GetInt64(4);
            string countryName = reader.GetString(5);
            string countryLabel = reader.GetString(6);
            
            Country country = new(countryId, countryName, countryLabel);
            City city = new(cityIdFromDb, cityName, country);
            return new Neighborhood(neighborhoodId, neighborhoodName, city);
        }
    }
}