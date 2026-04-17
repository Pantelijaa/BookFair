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
            return ReadList(command, MapReaderToCountry);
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

            foreach (var rowCountry in mappedData)
            {
                if (currentCountry == null || currentCountry.Id != rowCountry.Id)
                {
                    currentCountry = rowCountry;
                    allCountries.Add(currentCountry);
                }
                else
                {
                    var city = rowCountry.Cities.FirstOrDefault();
                    if (city != null)
                    {
                        currentCountry.AddCity(city);
                    }
                }
            }

            return allCountries;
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
                reader.GetInt64(0),
                reader.GetString(1),
                reader.GetString(2)
            );
        }

        private Country MapCountryWithCity(IDataReader reader)
        {
            Country country = MapReaderToCountry(reader);

            if (!reader.IsDBNull(3))
            {
                City city = new City(reader.GetInt64(3), reader.GetString(4), country);
                country.AddCity(city);
            }

            return country;
        }
    }
}