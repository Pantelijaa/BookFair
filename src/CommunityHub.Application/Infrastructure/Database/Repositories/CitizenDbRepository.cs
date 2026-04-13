using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class CitizenDbRepository
    {
        private readonly IUnitOfWork _uow;
        private readonly AddressDbRepository _addressRepo;
        private readonly CityDbRepository _cityRepo;
        private readonly CountryDbRepository _countryRepo;

        public CitizenDbRepository(
            IUnitOfWork uow,
            AddressDbRepository addressRepo,
            CityDbRepository cityRepo,
            CountryDbRepository countryRepo)
        {
            _uow = uow;
            _addressRepo = addressRepo;
            _cityRepo = cityRepo;
            _countryRepo = countryRepo;
        }

        public Citizen? GetByIdWithAddress(long citizenId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
                command.Transaction = _uow.Transaction;

            command.CommandText = @"
                SELECT c.id, c.user_id, c.address_id, c.current_district_id
                FROM citizen c
                WHERE c.id = @citizenId";

            var param = command.CreateParameter();
            param.ParameterName = "@citizenId";
            param.Value = citizenId;
            command.Parameters.Add(param);

            using var reader = command.ExecuteReader();
            if (!reader.Read()) return null;

            long id = reader.GetInt64(0);
            long userId = reader.GetInt64(1);
            long addressId = reader.GetInt64(2);
            long? districtId = reader.IsDBNull(3) ? null : reader.GetInt64(3);

            Address? address = _addressRepo.GetById(addressId);

            var citizen = new Citizen(id, userId, addressId, districtId);
            citizen.Address = address;
            return citizen;
        }

        public Citizen? GetByUserId(long userId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            command.CommandText = "SELECT id FROM citizen WHERE user_id = @userId";

            var param = command.CreateParameter();
            param.ParameterName = "@userId";
            param.Value = userId;
            command.Parameters.Add(param);

            var result = command.ExecuteScalar();
            if (result == null) return null;

            long citizenId = Convert.ToInt64(result);
            return GetByIdWithAddress(citizenId);
        }

        public void UpdateCurrentDistrict(long citizenId, long districtId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
                command.Transaction = _uow.Transaction;

            command.CommandText = "UPDATE citizen SET current_district_id = @districtId WHERE id = @citizenId";

            var districtParam = command.CreateParameter();
            districtParam.ParameterName = "@districtId";
            districtParam.Value = districtId;
            command.Parameters.Add(districtParam);

            var citizenParam = command.CreateParameter();
            citizenParam.ParameterName = "@citizenId";
            citizenParam.Value = citizenId;
            command.Parameters.Add(citizenParam);

            command.ExecuteNonQuery();
        }

        public long Insert(Citizen citizen)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
                command.Transaction = _uow.Transaction;

            command.CommandText = @"
                INSERT INTO citizen (user_id, address_id, current_district_id)
                VALUES (@userId, @addressId, @currentDistrictId)
                RETURNING id";

            var userParam = command.CreateParameter();
            userParam.ParameterName = "@userId";
            userParam.Value = citizen.UserId;
            command.Parameters.Add(userParam);

            var addressParam = command.CreateParameter();
            addressParam.ParameterName = "@addressId";
            addressParam.Value = citizen.AddressId;
            command.Parameters.Add(addressParam);

            var districtParam = command.CreateParameter();
            districtParam.ParameterName = "@currentDistrictId";
            districtParam.Value = citizen.CurrentDistrictId ?? (object)DBNull.Value;
            command.Parameters.Add(districtParam);

            long id = Convert.ToInt64(command.ExecuteScalar());
            return id;
        }
    }
}
