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
