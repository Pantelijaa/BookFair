namespace CommunityHub.Application.Core.Domain
{
    public enum DonationCategory
    {
        StreetArrangement,
        ParkArrangement,
        Lighting,
        Cleanliness,
        Greenery,
        EmergencyRepairs,
        Other
    }

    public class Donation
    {
        public long Id { get; private set; }
        public long CitizenId { get; private set; }
        public Citizen Citizen { get; set; }
        public long DistrictId { get; private set; }
        public District District { get; set; }
        public decimal Amount { get; private set; }
        public DonationCategory Category { get; private set; }
        public DateTime DonatedAt { get; private set; }

        public Donation(long id, long citizenId, long districtId, decimal amount,
            DonationCategory category, DateTime donatedAt)
        {
            Id = id;
            CitizenId = citizenId;
            DistrictId = districtId;
            Amount = amount;
            Category = category;
            DonatedAt = donatedAt;
        }

        public Donation(long citizenId, long districtId, decimal amount, DonationCategory category)
        {
            if (amount <= 0)
                throw new InvalidOperationException("Iznos donacije mora biti veći od 0.");

            Id = 0;
            CitizenId = citizenId;
            DistrictId = districtId;
            Amount = amount;
            Category = category;
            DonatedAt = DateTime.UtcNow;
        }
    }
}