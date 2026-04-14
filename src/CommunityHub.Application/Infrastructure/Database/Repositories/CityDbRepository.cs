using System.Data;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class CityDbRepository : ICityRepository
    {
        private readonly IUnitOfWork _uow;

        public CityDbRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        /*
         * Vraca sve pojave gradova u bazi.
         */
        public List<City> GetAllWithCountry()
        {
            List<City> allCities = new();
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }
            command.CommandText = @"
                SELECT city.id, city.name, cntry.id, cntry.name, cntry.label
                FROM city
                RIGHT JOIN country cntry ON cntry.id = city.country_id";

            using IDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                long id = reader.GetInt64(0);
                string name = reader.GetString(1);
                long countryId = reader.GetInt64(2);
                string countryName = reader.GetString(3);
                string countryLabel = reader.GetString(4);

                allCities.Add(new City(id, name, new Country(countryId, countryName, countryLabel)));
            }

            return allCities;
        }
    }
}



