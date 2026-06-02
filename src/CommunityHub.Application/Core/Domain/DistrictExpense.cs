namespace CommunityHub.Application.Core.Domain
{
    public class DistrictExpense
    {
        public long Id { get; private set; }
        public long DistrictId { get; private set; }
        public District District { get; set; }
        public decimal Amount { get; private set; }
        public DonationCategory Category { get; private set; }
        public string Description { get; private set; }
        public DateTime RecordedAt { get; private set; }

        public DistrictExpense(long id, long districtId, decimal amount,
            DonationCategory category, string description, DateTime recordedAt)
        {
            Id = id;
            DistrictId = districtId;
            Amount = amount;
            Category = category;
            Description = description;
            RecordedAt = recordedAt;
        }

        public DistrictExpense(long districtId, decimal amount, DonationCategory category, string description)
        {
            if (amount <= 0)
                throw new InvalidOperationException("Iznos troška mora biti veći od 0.");

            Id = 0;
            DistrictId = districtId;
            Amount = amount;
            Category = category;
            Description = description;
            RecordedAt = DateTime.UtcNow;
        }
    }
}