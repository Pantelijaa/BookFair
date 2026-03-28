using CommunityHub.Application.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CommunityHub.Application.Database.Repositories
{
    public class CountryDbRepository
    {
        /*
         * Vraca sve pojave zemalja u bazi.
         */
        public List<Country> GetAll()
        {
            using IDbConnection connection = PostgresConnection.CreateConnection();
            List<Country> allCountries = new List<Country>();

            IDbCommand command = connection.CreateCommand();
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
            using IDbConnection connection = PostgresConnection.CreateConnection();
            List<Country> allCountries = new List<Country>();

            IDbCommand command = connection.CreateCommand();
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
                    City city = new City(cityId, cityName, currentCountry);
                    currentCountry.AddCity(city);
                }
            }

            return allCountries;
        }

        /*
         * Dodaje novu zemlju u bazu.
         */
        public Country Create(Country country)
        {
            using IDbConnection connection = PostgresConnection.CreateConnection();
            IDbCommand command = connection.CreateCommand();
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
