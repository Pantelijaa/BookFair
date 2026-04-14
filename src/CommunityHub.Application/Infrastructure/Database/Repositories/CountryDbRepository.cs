using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class CountryDbRepository : ICountryRepository
    {
        private readonly IUnitOfWork _uow;

        public CountryDbRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        /*
         * Vraca sve pojave zemalja u bazi.
         */
        public List<Country> GetAll()
        {
            List<Country> allCountries = new();

            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }
            command.CommandText = "SELECT id, name, label FROM country";

            using IDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                long id = reader.GetInt64(0);
                string name = reader.GetString(1);
                string label = reader.GetString(2);

                allCountries.Add(new Country(id, name, label));
            }

            return allCountries;
        }
        /// <summary>
        /// Vraca sve pojave zemalja u bazi zajedno sa njihovim gradovima.
        /// </summary>
        /// <returns></returns>
        public List<Country> GetAllWithCities()
        {
            List<Country> allCountries = new();

            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }
            command.CommandText = @"
                SELECT cntry.id, cntry.name, cntry.label, cty.id, cty.name
                FROM country cntry 
                LEFT JOIN city cty ON cntry.id = cty.country_id
                ORDER BY cntry.id";

            using IDataReader reader = command.ExecuteReader();
            Country? currentCountry = null;

            while (reader.Read())
            {
                long countryId = reader.GetInt64(0);
                string countryName = reader.GetString(1);
                string countryLabel = reader.GetString(2);

                if (currentCountry == null || currentCountry.Id != countryId)
                {
                    currentCountry = new Country(countryId, countryName, countryLabel);
                    allCountries.Add(currentCountry);
                }

                if (!reader.IsDBNull(3))
                {
                    long cityId = reader.GetInt64(3);
                    string cityName = reader.GetString(4);
                    City city = new(cityId, cityName, currentCountry);
                    currentCountry.AddCity(city);
                }
            }

            return allCountries;
        }

        public Country? GetById(long id)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }
            command.CommandText = "SELECT id, name, label FROM country WHERE id = @id";
            IDbDataParameter idParam = command.CreateParameter();
            idParam.ParameterName = "@id";
            idParam.Value = id;
            command.Parameters.Add(idParam);
            using IDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                long countryId = reader.GetInt64(0);
                string name = reader.GetString(1);
                string label = reader.GetString(2);
                return new Country(countryId, name, label);
            }
            return null;
        }

        /*
         * Dodaje novu zemlju u bazu.
         */
        public Country Create(Country country)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }
            command.CommandText = @"
                INSERT INTO country (name, label)
                VALUES (@name, @label)
                RETURNING id";
            IDbDataParameter nameParam = command.CreateParameter();
            nameParam.ParameterName = "@name";
            nameParam.Value = country.Name;
            command.Parameters.Add(nameParam);
            IDbDataParameter labelParam = command.CreateParameter();
            labelParam.ParameterName = "@label";
            labelParam.Value = country.Label;
            command.Parameters.Add(labelParam);

            long id = Convert.ToInt64(command.ExecuteScalar());

            return new Country(id, country.Name, country.Label);
        }
    }
}



