using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class CountryDbRepository : BaseDbRepository, ICountryRepository
    {
        public CountryDbRepository(IDbSession dbSession) : base(dbSession) {}

        /*
         * Vraca sve pojave zemalja u bazi.
         */
        public List<Country> GetAll()
        {
            IDbCommand command = CreateCommand("SELECT id, name, label FROM country");
            return ReadList(command, MapReaderToCountry);
        }

        /// <summary>
        /// Vraca sve pojave zemalja u bazi zajedno sa njihovim gradovima.
        /// </summary>
        /// <returns></returns>
        public List<Country> GetAllWithCities()
        {
            IDbCommand command = CreateCommand(@"
                SELECT cntry.id, cntry.name AS country_name, cntry.label,
                    cty.id AS city_id, cty.name AS city_name
                FROM country cntry
                LEFT JOIN city cty ON cntry.id = cty.country_id
                ORDER BY cntry.id");

            return ReadListGrouped(
                command,
                MapReaderToCountry,
                MapReaderToCity,
                (country, cities) => cities.ForEach(country.AddCity)
                );
                
        }

        public Country? GetById(long id)
        {
            IDbCommand command = CreateCommand("SELECT id, name, label FROM country WHERE id = @id");
            AddParameter(command, "@id", id);
            
            return ReadSingle(command, MapReaderToCountry);
        }

        /*
         * Dodaje novu zemlju u bazu.
         */
        public Country Create(Country country)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO country (name, label)
                VALUES (@name, @label)
                RETURNING id");
            AddParameter(command, "@name", country.Name);
            AddParameter(command, "@label", country.Label);

            long id = Convert.ToInt64(command.ExecuteScalar());

            return new Country(id, country.Name, country.Label);
        }

        private Country MapReaderToCountry(IDataReader reader)
        {
            return new Country(
                id: Convert.ToInt64(reader["id"]),
                name: reader["country_name"].ToString()!,
                label: reader["label"].ToString()!
            );
        }

        private City? MapReaderToCity(IDataReader reader, Country country)
        {
            if (reader["city_id"] == DBNull.Value)
                return null;

            return new City(
                id: Convert.ToInt64(reader["city_id"]),
                name: reader["city_name"].ToString()!,
                country: country
            );
        }
    }
}