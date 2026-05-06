using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.UseCases;
using System;
using System.Collections.Generic;
using System.Data;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Connections;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class CitizenDbRepository : BaseDbRepository, ICitizenRepository
    {
        private readonly IUserRepository _userRepo;
        private readonly IAddressRepository _addressRepo;

        public CitizenDbRepository(
            IDbSession dbSession,
            IUserRepository userRepo,
            IAddressRepository addressRepo) : base(dbSession)
        {
            _addressRepo = addressRepo;
            _userRepo = userRepo;
        }

        /// <summary>
        /// Maps data reader to Citizen entity with related User and Address
        /// </summary>
        private Citizen MapReaderToEntity(IDataReader reader)
        {
            // Citizen columns (0-3)
            long citizenId = reader.GetInt64(0);
            long? currentDistrictId = reader.IsDBNull(3) ? null : reader.GetInt64(3);

            // User columns (4-10)
            long userId = reader.GetInt64(4);
            string username = reader.GetString(5);
            string password = reader.GetString(6);
            string name = reader.GetString(7);
            string surname = reader.GetString(8);
            DateTime birthDay = reader.GetDateTime(9);
            string roleString = reader.GetString(10);

            // Address columns (11-13)
            long addressId = reader.GetInt64(11);
            string street = reader.GetString(12);
            int number = reader.GetInt32(13);

            var user = new User(userId, username, password, name, surname, birthDay, Enum.Parse<Role>(roleString));
            var address = new Address(addressId, street, number);
            var citizen = new Citizen(citizenId, user, address, currentDistrictId);

            return citizen;
        }

        /// <summary>
        /// Vraca gradanina po ID-u sa ucitanom adresom
        /// </summary>
        public Citizen? GetByIdWithAddress(long citizenId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT c.id, c.user_id, c.address_id, c.current_district_id,
                       u.id, u.username, u.password, u.name, u.surname, u.birthday, u.role,
                       a.id, a.street, a.number
                FROM citizen c
                JOIN users u ON c.user_id = u.id
                JOIN address a ON c.address_id = a.id
                WHERE c.id = @citizenId");

            AddParameter(command, "@citizenId", citizenId);

            return ReadSingle<Citizen?>(command, MapReaderToEntity);
        }

        /// <summary>
        /// Vraca gradanina po User ID-u
        /// </summary>
        public Citizen? GetByUserId(long userId)
        {
            IDbCommand command = CreateCommand("SELECT id FROM citizen WHERE user_id = @userId");
            AddParameter(command, "@userId", userId);

            var result = command.ExecuteScalar();
            if (result == null)
                return null;

            long citizenId = Convert.ToInt64(result);
            return GetByIdWithAddress(citizenId);
        }

        /*public Citizen? GetById(long citizenId)
        {
            IDbCommand command = _dbSession.Connection.CreateCommand();
            command.Transaction = _dbSession.Transaction;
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
        /// Ažurira CurrentDistrictId gradanina
        /// </summary>
        public void UpdateCurrentDistrict(long citizenId, long districtId)
        {
            IDbCommand command = CreateCommand("UPDATE citizen SET current_district_id = @districtId WHERE id = @citizenId");
            AddParameter(command, "@districtId", districtId);
            AddParameter(command, "@citizenId", citizenId);
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// Kreira novog gradanina
        /// </summary>
        public long Insert(Citizen citizen)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO citizen (user_id, address_id, current_district_id)
                VALUES (@userId, @addressId, @currentDistrictId)
                RETURNING id");

            AddParameter(command, "@userId", citizen.User.Id);
            AddParameter(command, "@addressId", citizen.AddressId);
            AddParameter(command, "@currentDistrictId", citizen.CurrentDistrictId);

            var result = command.ExecuteScalar();
            return Convert.ToInt64(result);
        }
    }
}