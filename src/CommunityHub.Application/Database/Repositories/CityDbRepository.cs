using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using CommunityHub.Application.Domain;

namespace CommunityHub.Application.Database.Repositories
{
    public class CityDbRepository
    {
        /*
         * Vraca sve pojave gradova u bazi.
         */
        public List<City> GetAllWithCountry()
        {
            using IDbConnection connection = PostgresConnection.CreateConnection();
            List<City> allCities = new List<City>();
            IDbCommand command = connection.CreateCommand();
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
