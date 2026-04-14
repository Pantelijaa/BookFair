using System.Data;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class CityDbRepository : ICityRepository
    {
        private readonly IUnitOfWork _uow;
        private readonly ICountryRepository _countryRepo;

        public CityDbRepository(IUnitOfWork uow, ICountryRepository countryRepo)
        {
            _uow = uow;
            _countryRepo = countryRepo; 
        }

        /*
         * Vraca sve pojave gradova u bazi.
         */

        public City? GetById(long id)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }
            command.CommandText = "SELECT id, name, country_id FROM city WHERE id = @id";
            IDbDataParameter idParam = command.CreateParameter();
            idParam.ParameterName = "@id";
            idParam.Value = id;
            command.Parameters.Add(idParam);
            using IDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                long cityId = reader.GetInt64(0);
                string name = reader.GetString(1);
                long countryId = reader.GetInt64(2);
                
                reader.Close();
                
                var country = _countryRepo.GetById(countryId);
                return new City(cityId, name, country);
            }
            return null;
        }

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




