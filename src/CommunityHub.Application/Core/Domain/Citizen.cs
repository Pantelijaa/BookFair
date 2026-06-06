namespace CommunityHub.Application.Core.Domain
{
    public class Citizen
    {
        public long Id { get; set; }
        public User User { get; set; }
        public long AddressId { get; private set; }
        public Address Address { get; set; }
        public long? CurrentDistrictId { get; private set; }
        public District? CurrentDistrict { get; set; }

        public Citizen(long id, User user, Address address, long? currentDistrictId = null)
        {
            Id = id;
            User = user;
            Address = address;
            AddressId = address?.Id ?? 0;
            CurrentDistrictId = currentDistrictId;
        }

        /// <summary>
        /// Koristi se samo za rekonstrukciju iz baze kada je potreban samo CitizenId
        /// (npr. u Donation, bez potrebe za punjenjem Address/User).
        /// </summary>
        internal Citizen(long id)
        {
            Id = id;
        }

        public Citizen(User user, Address address)
        {
            Id = 0;
            User = user;
            Address = address;
            AddressId = address.Id;
            CurrentDistrictId = null;
        }

        public bool IsMemberOfAnyDistrict()
        {
            return CurrentDistrictId != null;
        }
    }
}
