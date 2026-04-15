using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class DistrictMembershipDbRepository : IDistrictMembershipRepository
    {
        private readonly IUnitOfWork _uow;
        private readonly ICitizenRepository _citizenRepo;
        private readonly IDistrictRepository _districtRepo;

        public DistrictMembershipDbRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        /// <summary>
        /// Kreira novo članstvo
        /// </summary>
        public long Insert(DistrictMembership membership)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            command.Transaction = _uow.Transaction;
            command.CommandText = @"
                INSERT INTO district_membership (citizen_id, district_id, join_date)
                VALUES (@citizenId, @districtId, @joinDate)
                RETURNING id";

            var citizenIdParam = command.CreateParameter();
            citizenIdParam.ParameterName = "@citizenId";
            citizenIdParam.Value = membership.Citizen.Id;
            command.Parameters.Add(citizenIdParam);

            var districtIdParam = command.CreateParameter();
            districtIdParam.ParameterName = "@districtId";
            districtIdParam.Value = membership.District.Id;
            command.Parameters.Add(districtIdParam);

            var joinDateParam = command.CreateParameter();
            joinDateParam.ParameterName = "@joinDate";
            joinDateParam.Value = membership.JoiningDate;
            command.Parameters.Add(joinDateParam);

            var result = command.ExecuteScalar();
            return Convert.ToInt64(result);
        }

        /// <summary>
        /// Vraća članstvo po citizen_id
        /// </summary>
        public DistrictMembership? GetByCitizenId(long citizenId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            command.Transaction = _uow.Transaction;
            command.CommandText = @"
                SELECT id, citizen_id, district_id, join_date
                FROM district_membership
                WHERE citizen_id = @citizenId";

            var param = command.CreateParameter();
            param.ParameterName = "@citizenId";
            param.Value = citizenId;
            command.Parameters.Add(param);

            using var reader = command.ExecuteReader();
            if (!reader.Read())
                return null;

            long id = reader.GetInt64(0);
            var citizen = _citizenRepo.GetByIdWithAddress(reader.GetInt64(1));
            var district = _districtRepo.GetById(reader.GetInt64(2));
            DateTime joinDate = reader.GetDateTime(3);

            return new DistrictMembership(id, citizen, district, joinDate);
        }

        public List<DistrictMembership> GetByCoordinatorId(long coordinatorId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            command.Transaction = _uow.Transaction;
            command.CommandText = @"
                SELECT dm.id, dm.citizen_id, dm.district_id, dm.join_date
                FROM district_membership dm
                JOIN district d ON dm.district_id = d.id
                WHERE d.coordinator_id = @coordinatorId";
            var param = command.CreateParameter();
            param.ParameterName = "@coordinatorId";
            param.Value = coordinatorId;
            command.Parameters.Add(param);
            var memberships = new List<DistrictMembership>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                long id = reader.GetInt64(0);
                var citizen = _citizenRepo.GetByIdWithAddress(reader.GetInt64(1));
                var district = _districtRepo.GetById(reader.GetInt64(2));
                DateTime joinDate = reader.GetDateTime(3);
                memberships.Add(new DistrictMembership(id, citizen, district, joinDate));
            }
            return memberships;
        }

        /// <summary>
        /// Briše članstvo
        /// </summary>
        public void Delete(long membershipId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            command.Transaction = _uow.Transaction;
            command.CommandText = "DELETE FROM district_membership WHERE id = @membershipId";

            var param = command.CreateParameter();
            param.ParameterName = "@membershipId";
            param.Value = membershipId;
            command.Parameters.Add(param);

            command.ExecuteNonQuery();
        }
    }
}