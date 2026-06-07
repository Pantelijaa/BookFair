namespace CommunityHub.Application.Core.Domain
{
    public class BudgetCategory
    {
        public long Id { get; set; }
        public District District { get; set; }
        public string Name { get; set; }
        public decimal AmountCollected { get; set; }
        public decimal AmountSpent { get; set; }

        public BudgetCategory(long id, District district, string name, decimal amountCollected, decimal amountSpent)
        {
            Id = id;
            District = district;
            Name = name;
            AmountCollected = amountCollected;
            AmountSpent = amountSpent;
        }
    }
}
