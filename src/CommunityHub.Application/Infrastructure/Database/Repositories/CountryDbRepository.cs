using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class CountryDbRepository : BaseDbRepository, ICountryRepository
    {
        public CountryDbRepository(IUnitOfWork uow) : base(uow) {}

        /*
         * Vraca sve pojave zemalja u bazi.
         */
        public List<Country> GetAll()
        {
            IDbCommand command = CreateCommand("SELECT id, name, label FROM country");
            return ReadList(command, MapReaderToEntity);
        }

        /// <summary>
        /// Vraca sve pojave zemalja u bazi zajedno sa njihovim gradovima.
        /// </summary>
        /// <returns></returns>
        public List<Country> GetAllWithCities()
        {
            IDbCommand command = CreateCommand(@"
                SELECT cntry.id, cntry.name, cntry.label, cty.id, cty.name
                FROM country cntry 
                LEFT JOIN city cty ON cntry.id = cty.country_id
                ORDER BY cntry.id");

            var mappedData = ReadList(command, MapCountryWithCity);

            List<Country> allCountries = new();
            Country? currentCountry = null;

            foreach (var (country, city) in mappedData)
            {
                if (currentCountry == null || currentCountry.Id != country.Id)
                {
                    currentCountry = country;
                    allCountries.Add(currentCountry);
                }

                if (city != null)
                {
                    currentCountry.AddCity(city);
                }
            }

            return allCountries;
        }

        public Country? GetById(long id)
        {
            IDbCommand command = CreateCommand("SELECT id, name, label FROM country WHERE id = @id");
            AddParameter(command, "@id", id);
            
            return ReadSingle(command, MapReaderToEntity);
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

        private Country MapReaderToEntity(IDataReader reader)
        {
            return new Country(
                reader.GetInt64(0),
                reader.GetString(1),
                reader.GetString(2)
            );
        }

        private (Country Country, City? City) MapCountryWithCity(IDataReader reader)
        {
            Country country = MapReaderToEntity(reader);
            City? city = null;

            if (!reader.IsDBNull(3))
            {
                city = new City(reader.GetInt64(3), reader.GetString(4), country);
            }

            return (country, city);
        }
    }
}