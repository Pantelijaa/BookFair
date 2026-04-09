using CommunityHub.Application.Domain;
using CommunityHub.Application.Database.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CommunityHub.Application.Database.Repositories
{
    public class BuildingDbRepository
    {
        private readonly IUnitOfWork _uow;
        private readonly UserDbRepository _userRepo;
        private readonly AddressDbRepository _addressRepo;
        private readonly NeighborhoodDbRepository _neighborhoodRepo;

        public BuildingDbRepository(IUnitOfWork uow, UserDbRepository userRepo, AddressDbRepository addressRepo, NeighborhoodDbRepository neighborhoodRepo)
        {
            _uow = uow;
            _userRepo = userRepo;
            _addressRepo = addressRepo;
            _neighborhoodRepo = neighborhoodRepo;
        }


        /*
         * TODO: Ova funkcionalost nije implementirana do kraja!
         */
        public List<Building> GetAllByManagerId(long managerId)
        {
            List<Building> buildings = new List<Building>();
            IDbCommand command = _uow.Connection.CreateCommand();
            command.CommandText = @"
                SELECT b.id, b.address_id, b.neighborhood_id, b.number_of_floors
                FROM building b
                WHERE b.manager_id = @managerId";
            var managerIdParameter = command.CreateParameter();
            managerIdParameter.ParameterName = "@managerId";
            managerIdParameter.Value = managerId;
            command.Parameters.Add(managerIdParameter);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                long id = reader.GetInt64(0);
                long addressId = reader.GetInt64(1);
                long neighborhoodId = reader.GetInt64(2);
                int numberOfFloors = reader.GetInt32(3);

                User? manager = _userRepo.GetById(managerId);
                Address? address = _addressRepo.GetById(addressId);
                Neighborhood? neighborhood = _neighborhoodRepo.GetById(neighborhoodId);
                City? city = neighborhood?.City;

                Building buildind = new Building(id, manager, address, neighborhood, city, numberOfFloors, new List<Floor>(), new List<BuildingImage>());
                buildings.Add(buildind);
            }
            return buildings;
        }

        public long Insert(Building building, long managerId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }

            command.CommandText = @"
                INSERT INTO building (manager_id, address_id, neighborhood_id, city_id, number_of_floors)
                VALUES (@managerId, @addressId, @neighborhoodId, @cityId, @numberOfFloors)
                RETURNING id;";

            IDbDataParameter ManagerIdParam = command.CreateParameter();
            ManagerIdParam.ParameterName = "@managerId";
            ManagerIdParam.Value = managerId;
            command.Parameters.Add(ManagerIdParam);

            IDbDataParameter AddressIdParam = command.CreateParameter();
            AddressIdParam.ParameterName = "@addressId";
            AddressIdParam.Value = building.Address.Id;
            command.Parameters.Add(AddressIdParam);

            IDbDataParameter NeighborhoodIdParam = command.CreateParameter();
            NeighborhoodIdParam.ParameterName = "@neighborhoodId";
            NeighborhoodIdParam.Value = building.Neighborhood.Id;
            command.Parameters.Add(NeighborhoodIdParam);

            IDbDataParameter CityIdParam = command.CreateParameter();
            CityIdParam.ParameterName = "@cityId";
            CityIdParam.Value = building.City.Id;
            command.Parameters.Add(CityIdParam);

            IDbDataParameter NumFloorsParam = command.CreateParameter();
            NumFloorsParam.ParameterName = "@numberOfFloors";
            NumFloorsParam.Value = building.NumberOfFloors;
            command.Parameters.Add(NumFloorsParam);

            return Convert.ToInt64(command.ExecuteScalar());
        }
    }
}
