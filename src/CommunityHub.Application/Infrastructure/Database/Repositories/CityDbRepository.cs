using System.Data;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class CityDbRepository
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
        public City? GetById(long cityId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }

            // JOIN-ujemo tabelu country da bismo dobili name i label za Country objekat
            command.CommandText = @"
                SELECT cty.id, cty.name, cntry.id, cntry.name, cntry.label
                FROM city cty
                INNER JOIN country cntry ON cty.country_id = cntry.id
                WHERE cty.id = @id";

            var param = command.CreateParameter();
            param.ParameterName = "@id";
            param.Value = cityId;
            command.Parameters.Add(param);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                // Podaci za City
                long id = reader.GetInt64(0);
                string cityName = reader.GetString(1);

                // Podaci za Country (potrebni za City konstruktor)
                long countryId = reader.GetInt64(2);
                string countryName = reader.GetString(3);
                string countryLabel = reader.GetString(4);

                // Kreiramo Country objekat
                Country country = new Country(countryId, countryName, countryLabel);

                // Kreiramo i vraćamo City objekat koristeći tvoj konstruktor:
                // public City(long id, string name, Country country)
                return new City(id, cityName, country);
            }

            return null;
        }
    }
}


