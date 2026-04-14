using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.UseCases;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Data;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class CitizenDbRepository : ICitizenRepository
    {
        private readonly IUnitOfWork _uow;
        private readonly IUserRepository _userRepo;
        private readonly IAddressRepository _addressRepo;

        public CitizenDbRepository(
            IUnitOfWork uow,
            IUserRepository userRepo,
            IAddressRepository addressRepo)
        {
            _uow = uow;
            _addressRepo = addressRepo;
            _userRepo = userRepo;
        }

        /// <summary>
        /// Vraća građanina po ID-u sa učitanom adresom
        /// </summary>
        public Citizen? GetByIdWithAddress(long citizenId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }
            command.CommandText = @"
                SELECT c.id, c.user_id, c.address_id, c.current_district_id
                FROM citizen c
                WHERE c.id = @citizenId";

            var param = command.CreateParameter();
            param.ParameterName = "@citizenId";
            param.Value = citizenId;
            command.Parameters.Add(param);

            using var reader = command.ExecuteReader();
            if (!reader.Read())
                return null;

            long id = reader.GetInt64(0);
            long userId = reader.GetInt64(1);
            long addressId = reader.GetInt64(2);
            long? currentDistrictId = reader.IsDBNull(3) ? null : reader.GetInt64(3);

            reader.Close();

            var user = _userRepo.GetById(userId);
            var address = _addressRepo.GetById(addressId);

            var citizen = new Citizen(id, user, address, currentDistrictId);
            citizen.Address = address!;

            return citizen;
        }

        /// <summary>
        /// Vraća građanina po User ID-u
        /// </summary>
        public Citizen? GetByUserId(long userId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }
            command.CommandText = "SELECT id FROM citizen WHERE user_id = @userId";

            var param = command.CreateParameter();
            param.ParameterName = "@userId";
            param.Value = userId;
            command.Parameters.Add(param);

            var result = command.ExecuteScalar();
            if (result == null)
                return null;

            long citizenId = Convert.ToInt64(result);
            return GetByIdWithAddress(citizenId);
        }

        /*public Citizen? GetById(long citizenId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            command.Transaction = _uow.Transaction;
            command.CommandText = "SELECT id, user_id, address_id, current_district_id FROM citizen WHERE id = @citizenId";
            var param = command.CreateParameter();
            param.ParameterName = "@citizenId";
            param.Value = citizenId;
            command.Parameters.Add(param);
            using var reader = command.ExecuteReader();
            if (!reader.Read())
                return null;
            long id = reader.GetInt64(0);
            var user = _userRepo.GetById(reader.GetInt64(1));
            var address = _addressRepo.GetById(reader.GetInt64(2));
            long? currentDistrictId = reader.IsDBNull(3) ? null : reader.GetInt64(3);
            return new Citizen(id, user, address, currentDistrictId);
        }*/

        /// <summary>
        /// Ažurira CurrentDistrictId građanina
        /// </summary>
        public void UpdateCurrentDistrict(long citizenId, long districtId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }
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

        /// <summary>
        /// Kreira novog građanina
        /// </summary>
        public long Insert(Citizen citizen)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }
            command.CommandText = @"
                INSERT INTO citizen (user_id, address_id, current_district_id)
                VALUES (@userId, @addressId, @currentDistrictId)
                RETURNING id";

            var userIdParam = command.CreateParameter();
            userIdParam.ParameterName = "@userId";
            userIdParam.Value = citizen.User.Id;
            command.Parameters.Add(userIdParam);

            var addressIdParam = command.CreateParameter();
            addressIdParam.ParameterName = "@addressId";
            addressIdParam.Value = citizen.AddressId;
            command.Parameters.Add(addressIdParam);

            var districtParam = command.CreateParameter();
            districtParam.ParameterName = "@currentDistrictId";
            districtParam.Value = (object?)citizen.CurrentDistrictId ?? DBNull.Value;
            command.Parameters.Add(districtParam);

            var result = command.ExecuteScalar();
            return Convert.ToInt64(result);
        }
    }
}