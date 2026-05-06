using System.Data;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Infrastructure.Connections;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class CityDbRepository : BaseDbRepository, ICityRepository
    {
        public CityDbRepository(IDbSession dbSession, ICountryRepository countryRepo) : base(dbSession) {}

        /*
         * Vraca sve pojave gradova u bazi.
         */
        public City? GetById(long id)
        {
            IDbCommand command = CreateCommand(@"
                SELECT city.id, city.name, cntry.id, cntry.name, cntry.label
                FROM city
                JOIN country cntry ON cntry.id = city.country_id
                WHERE city.id = @id");
            
            AddParameter(command, "@id", id);
            
            return ReadSingle(command, MapReaderToCIty);
        }

        public List<City> GetAllWithCountry()
        {
            IDbCommand command = CreateCommand(@"
                SELECT city.id, city.name, cntry.id, cntry.name, cntry.label
                FROM city
                JOIN country cntry ON cntry.id = city.country_id");

            return ReadList(command, MapReaderToCIty);
        }
     
        private City MapReaderToCIty(IDataReader reader)
        {
            long id = reader.GetInt64(0);
            string name = reader.GetString(1);
            long countryId = reader.GetInt64(2);
            string countryName = reader.GetString(3);
            string countryLabel = reader.GetString(4);

            return new City(id, name, new Country(countryId, countryName, countryLabel));
        }
    }
}