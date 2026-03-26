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
            List<Country> AllCountries = new List<Country>();

            IDbCommand command = connection.CreateCommand();
            command.CommandText = "SELECT id, name, label FROM country";

            using IDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                long id = reader.GetInt64(0);
                string name = reader.GetString(1);
                string label = reader.GetString(2);

                AllCountries.Add(new Country(id, name, label));
            }

            return AllCountries;
        }
    }
}
