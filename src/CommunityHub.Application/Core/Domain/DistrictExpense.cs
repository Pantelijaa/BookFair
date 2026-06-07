namespace CommunityHub.Application.Core.Domain
{
    public class DistrictExpense
    {
        public long Id { get; private set; }
        public decimal Amount { get; private set; }
        public BudgetCategory Category { get; private set; }
        public string Description { get; private set; }
        public DateTime RecordedAt { get; private set; }

        public DistrictExpense(long id, decimal amount,
            BudgetCategory category, string description, DateTime recordedAt)
        {
            Id = id;
            Amount = amount;
            Category = category;
            Description = description;
            RecordedAt = recordedAt;
        }

        public DistrictExpense(decimal amount, BudgetCategory category, string description)
        {
            if (amount <= 0)
                throw new InvalidOperationException("Iznos troška mora biti veći od 0.");

            Id = 0;
            Amount = amount;
            Category = category;
            Description = description;
            RecordedAt = DateTime.UtcNow;
        }
        public bool CanAdd(BudgetCategory category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category));
            decimal available = category.AmountCollected - category.AmountSpent;
            return Amount <= available;
        }
    }
}