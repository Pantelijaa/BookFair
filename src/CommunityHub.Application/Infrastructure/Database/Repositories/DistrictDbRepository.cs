using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class DistrictDbRepository
    {
        private readonly IUnitOfWork _uow;
        private readonly UserDbRepository _userDbRepository;
        private readonly StreetDbRepository _streetDbRepository;
        private readonly CityDbRepository _cityDbRepository;

        public DistrictDbRepository(IUnitOfWork uow, UserDbRepository userDbRepository, StreetDbRepository streetDbRepository, CityDbRepository cityDbRepository)
        {
            _uow = uow;
            _userDbRepository = userDbRepository;
            _streetDbRepository = streetDbRepository;
            _cityDbRepository = cityDbRepository;
        }
        /*
        public List<District> GetAllByCoordinatorId(long coordinatorId)
        {
            using IDbConnection connection = PostgresConnection.CreateConnection();
            List<District> districts = new List<District>();
            IDbCommand command = connection.CreateCommand();
            command.CommandText = @"
                SELECT d.id, d.name, d.description, d.city_id, d.budget
                FROM district d
                WHERE d.coordinator_id = @coordinatorId";
            var coordinatorIdParameter = command.CreateParameter();
            coordinatorIdParameter.ParameterName = "@coordinatorId";
            coordinatorIdParameter.Value = coordinatorId;
            command.Parameters.Add(coordinatorIdParameter);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                long id = reader.GetInt64(0);
                string name = reader.GetString(1);
                string description = reader.GetString(2);
                long cityId = reader.GetInt64(3);
                decimal budget = reader.GetDecimal(4);
                User? coordinator = _userDbRepository.GetById(coordinatorId);
                City? city = _cityDbRepository.GetById(cityId);
                District district = new District(id, coordinator, name, description, null, city, new List<DistrictImage>());
                districts.Add(district);
            }
            return districts;
        }*/
        public long Insert(District district, long coordinatorId)
        {
            district.Id = InsertDistrict(district, coordinatorId) ?? throw new InvalidOperationException("Failed to insert district");
            InsertStreets(district.DistrictStreets);
            InsertDistrictStreets(district.DistrictStreets, district.Id);
            InsertImages(district.Images, district.Id);
            return district.Id;
        }
        private long? InsertDistrict(District district, long coordinatorId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }
            command.CommandText = @"
                INSERT INTO district (coordinator_id, name, description, city_id, budget)
                VALUES (@coordinatorId, @name, @description,@cityId, @budget)
                RETURNING id";
            var coordinatorIdParam = command.CreateParameter();
            coordinatorIdParam.ParameterName = "@coordinatorId";
            coordinatorIdParam.Value = coordinatorId;
            command.Parameters.Add(coordinatorIdParam);

            var nameParam = command.CreateParameter();
            nameParam.ParameterName = "@name";
            nameParam.Value = district.Name;
            command.Parameters.Add(nameParam);

            var descriptionParam = command.CreateParameter();
            descriptionParam.ParameterName = "@description";
            descriptionParam.Value = district.Description;
            command.Parameters.Add(descriptionParam);

            var cityIdParam = command.CreateParameter();
            cityIdParam.ParameterName = "@cityId";
            cityIdParam.Value = district.City.Id;
            command.Parameters.Add(cityIdParam);

            var budgetParam = command.CreateParameter();
            budgetParam.ParameterName = "@budget";
            budgetParam.Value = district.Budget;
            command.Parameters.Add(budgetParam);

            object? result = command.ExecuteScalar();
            if (result != null)
            {
                return Convert.ToInt64(result);
            }
            throw new Exception("Failed to insert district");
        }
        private void InsertImages(List<DistrictImage> images, long districtId)
        {
            DistrictImageDbRepository districtImageDbRepository = new DistrictImageDbRepository(_uow);
            foreach (var img in images)
            {
                districtImageDbRepository.Insert(img, districtId);
            }
        }
        private void InsertStreets(List<Street>? streets)
        {
            if (streets == null) return;
            
            StreetDbRepository streetDbRepository = new StreetDbRepository(_uow);
            foreach (var street in streets)
            {
                street.Id = streetDbRepository.Insert(street);
            }
        }
        private void InsertDistrictStreets(List<Street>? streets, long districtId)
        {
            if (streets == null) return;
            
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }

            command.CommandText = @"
                INSERT INTO district_street (district_id, street_id)
                VALUES (@districtId, @streetId)";

            IDbDataParameter districtIdParam = command.CreateParameter();
            districtIdParam.ParameterName = "@districtId";
            districtIdParam.Value = districtId;
            command.Parameters.Add(districtIdParam);

            IDbDataParameter streetIdParam = command.CreateParameter();
            streetIdParam.ParameterName = "@streetId";
            command.Parameters.Add(streetIdParam);

            foreach (var street in streets)
            {
                streetIdParam.Value = street.Id;
                command.ExecuteNonQuery();
            }
        }
    
    }
}