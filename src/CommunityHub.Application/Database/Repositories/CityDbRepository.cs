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
        public List<City> GetAll()
        {
            using IDbConnection connection = PostgresConnection.CreateConnection();
            List<City> allCountries = new List<City>();
            IDbCommand command = connection.CreateCommand();
            command.CommandText = "SELECT id, name, country_id FROM city";

            using IDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                long id = reader.GetInt64(0);
                string name = reader.GetString(1);
                string label = reader.GetString(2);

                allCountries.Add(new Country(id, name, label));
            }

            return AllCountries;
        }
    }
}
