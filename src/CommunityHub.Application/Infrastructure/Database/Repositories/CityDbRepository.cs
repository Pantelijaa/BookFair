using System.Data;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class CityDbRepository : BaseDbRepository, ICityRepository
    {
        public CityDbRepository(IUnitOfWork uow, ICountryRepository countryRepo) : base(uow) {}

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
            
            return ReadSingle(command, MapReaderToEntity);
        }

        public List<City> GetAllWithCountry()
        {
            IDbCommand command = CreateCommand(@"
                SELECT city.id, city.name, cntry.id, cntry.name, cntry.label
                FROM city
                JOIN country cntry ON cntry.id = city.country_id");

            return ReadList(command, MapReaderToEntity);
        }
     
        private City MapReaderToEntity(IDataReader reader)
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