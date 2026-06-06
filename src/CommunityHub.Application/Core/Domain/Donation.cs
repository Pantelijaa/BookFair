namespace CommunityHub.Application.Core.Domain
{
    public class Donation
    {
        public long Id { get; private set; }
        public Citizen Citizen { get; set; }
        public decimal Amount { get; private set; }
        public BudgetCategory Category { get; private set; }
        public DateTime DonatedAt { get; private set; }

        // Rekonstrukcija iz baze
        public Donation(long id, long citizenId, decimal amount,
            BudgetCategory category, DateTime donatedAt)
        {
            Id = id;
            Citizen = new Citizen(citizenId);
            Amount = amount;
            Category = category;
            DonatedAt = donatedAt;
        }

        // Kreiranje nove donacije
        public Donation(long citizenId, decimal amount, BudgetCategory category)
        {
            if (amount <= 0)
                throw new InvalidOperationException("Iznos donacije mora biti veći od 0.");

            Id = 0;
            Citizen = new Citizen(citizenId);
            Amount = amount;
            Category = category;
            DonatedAt = DateTime.UtcNow;
        }
    }
}
