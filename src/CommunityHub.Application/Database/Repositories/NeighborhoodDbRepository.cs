using CommunityHub.Application.Domain;
using CommunityHub.Application.Database.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CommunityHub.Application.Database.Repositories
{
    public class NeighborhoodDbRepository
    {
        private readonly IUnitOfWork _uow;

        public NeighborhoodDbRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public Neighborhood? GetById(long id)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }
            command.CommandText = @"
                SELECT n.id, n.name, c.id, c.name, cntry.id, cntry.name, cntry.label
                FROM neighborhood n
                JOIN city c ON n.city_id = c.id
                JOIN country cntry ON c.country_id = cntry.id
                WHERE n.id = @id";
            IDbDataParameter idParam = command.CreateParameter();
            idParam.ParameterName = "@id";
            idParam.Value = id;
            command.Parameters.Add(idParam);
            using IDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                long neighborhoodId = reader.GetInt64(0);
                string neighborhoodName = reader.GetString(1);
                long cityIdFromDb = reader.GetInt64(2);
                string cityName = reader.GetString(3);
                long countryId = reader.GetInt64(4);
                string countryName = reader.GetString(5);
                string countryLabel = reader.GetString(6);
                Country country = new Country(countryId, countryName, countryLabel);
                City city = new City(cityIdFromDb, cityName, country);
                Neighborhood neighborhood = new Neighborhood(neighborhoodId, neighborhoodName, city);
                return neighborhood;
            }
            return null;

        }
        public List<Neighborhood> GetNeighborhoodsByCityId(long cityId)
        {
            List<Neighborhood> neighborhoods = new List<Neighborhood>();
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }
            command.CommandText = @"
                SELECT n.id, n.name, c.id, c.name, cntry.id, cntry.name, cntry.label
                FROM neighborhood n
                JOIN city c ON n.city_id = c.id
                JOIN country cntry ON c.country_id = cntry.id
                WHERE c.id = @cityId";
            IDbDataParameter cityIdParam = command.CreateParameter();
            cityIdParam.ParameterName = "@cityId";
            cityIdParam.Value = cityId;
            command.Parameters.Add(cityIdParam);
            using IDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                long neighborhoodId = reader.GetInt64(0);
                string neighborhoodName = reader.GetString(1);
                long cityIdFromDb = reader.GetInt64(2);
                string cityName = reader.GetString(3);
                long countryId = reader.GetInt64(4);
                string countryName = reader.GetString(5);
                string countryLabel = reader.GetString(6);
                Country country = new Country(countryId, countryName, countryLabel);
                City city = new City(cityIdFromDb, cityName, country);
                Neighborhood neighborhood = new Neighborhood(neighborhoodId, neighborhoodName, city);
                neighborhoods.Add(neighborhood);
            }
            return neighborhoods;
        }
    }
}
