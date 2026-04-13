using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{
    public class Citizen
    {
        public long Id { get; set; }
        public long UserId { get; private set; }
        public User User { get; set; }
        public long AddressId { get; private set; }
        public Address Address { get; set; }
        public long? CurrentDistrictId { get; private set; }
        public District? CurrentDistrict { get; set; }

        public Citizen(long id, long userId, long addressId, long? currentDistrictId = null)
        {
            Id = id;
            UserId = userId;
            AddressId = addressId;
            CurrentDistrictId = currentDistrictId;
        }

        public Citizen(long userId, long addressId)
        {
            Id = 0;
            UserId = userId;
            AddressId = addressId;
            CurrentDistrictId = null;
        }

        public bool IsMemberOfAnyDistrict()
        {
            return CurrentDistrictId != null;
        }

        public void JoinDistrict(long districtId)
        {
            CurrentDistrictId = districtId;
        }

        public void LeaveDistrict()
        {
            CurrentDistrictId = null;
            CurrentDistrict = null;
        }
    }
}
