using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class DistrictMembershipDbRepository : BaseDbRepository, IDistrictMembershipRepository
    {
        private readonly ICitizenRepository _citizenRepo;
        private readonly IDistrictRepository _districtRepo;

        public DistrictMembershipDbRepository(
            IUnitOfWork uow,
            ICitizenRepository citizenRepo,
            IDistrictRepository districtRepo) : base(uow)
        {
            _citizenRepo = citizenRepo;
            _districtRepo = districtRepo;
        }

        /// <summary>
        /// Kreira novo clanstvo
        /// </summary>
        public long Insert(DistrictMembership membership)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO district_membership (citizen_id, district_id, join_date)
                VALUES (@citizenId, @districtId, @joinDate)
                RETURNING id");

            AddParameter(command, "@citizenId", membership.Citizen.Id);
            AddParameter(command, "@districtId", membership.District.Id);
            AddParameter(command, "@joinDate", membership.JoiningDate);

            var result = command.ExecuteScalar();
            return Convert.ToInt64(result);
        }

        /// <summary>
        /// Vraca clanstvo po citizen_id
        /// </summary>
        public DistrictMembership? GetByCitizenId(long citizenId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT id, citizen_id, district_id, join_date
                FROM district_membership
                WHERE citizen_id = @citizenId");

            AddParameter(command, "@citizenId", citizenId);

            return ReadSingle<DistrictMembership?>(command, reader =>
            {
                long id = reader.GetInt64(0);
                long citizenIdFromDb = reader.GetInt64(1);
                long districtIdFromDb = reader.GetInt64(2);
                DateTime joinDate = reader.GetDateTime(3);

                var citizen = _citizenRepo.GetByIdWithAddress(citizenIdFromDb);
                var district = _districtRepo.GetById(districtIdFromDb);

                if (citizen == null || district == null)
                    return null;

                return new DistrictMembership(id, citizen, district, joinDate);
            });
        }

        public List<DistrictMembership> GetByCoordinatorId(long coordinatorId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT dm.id, dm.citizen_id, dm.district_id, dm.join_date
                FROM district_membership dm
                JOIN district d ON dm.district_id = d.id
                WHERE d.coordinator_id = @coordinatorId");

            AddParameter(command, "@coordinatorId", coordinatorId);

            return ReadList<DistrictMembership>(command, reader =>
            {
                long id = reader.GetInt64(0);
                long citizenId = reader.GetInt64(1);
                long districtId = reader.GetInt64(2);
                DateTime joinDate = reader.GetDateTime(3);

                var citizen = _citizenRepo.GetByIdWithAddress(citizenId);
                var district = _districtRepo.GetById(districtId);

                if (citizen == null || district == null)
                    return null;

                return new DistrictMembership(id, citizen, district, joinDate);
            });
        }

        /// <summary>
        /// Briše clanstvo
        /// </summary>
        public void Delete(long membershipId)
        {
            IDbCommand command = CreateCommand("DELETE FROM district_membership WHERE id = @membershipId");
            AddParameter(command, "@membershipId", membershipId);
            command.ExecuteNonQuery();
        }
    }
}