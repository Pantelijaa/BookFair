using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class NeighborhoodDbRepository : INeighborhoodRepository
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
                Country country = new(countryId, countryName, countryLabel);
                City city = new(cityIdFromDb, cityName, country);
                Neighborhood neighborhood = new(neighborhoodId, neighborhoodName, city);
                return neighborhood;
            }
            return null;

        }
        public List<Neighborhood> GetNeighborhoodsByCityId(long cityId)
        {
            List<Neighborhood> neighborhoods = new();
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
                Country country = new(countryId, countryName, countryLabel);
                City city = new(cityIdFromDb, cityName, country);
                Neighborhood neighborhood = new(neighborhoodId, neighborhoodName, city);
                neighborhoods.Add(neighborhood);
            }
            return neighborhoods;
        }
    }
}



