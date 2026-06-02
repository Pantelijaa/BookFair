using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.API.Dtos
{
    public class DonationDto
    {
        public long Id { get; set; }
        public long CitizenId { get; set; }
        public long DistrictId { get; set; }
        public decimal Amount { get; set; }
        public DonationCategory Category { get; set; }
        public string CategoryDisplay { get; set; }
        public DateTime DonatedAt { get; set; }
    }

    public class CreateDonationDto
    {
        public long CitizenId { get; set; }
        public long DistrictId { get; set; }
        public decimal Amount { get; set; }
        public DonationCategory Category { get; set; }
    }

    public class DistrictBudgetDto
    {
        public decimal TotalBudget { get; set; }
        public List<CategoryBudgetDto> CategoryBudgets { get; set; } = new();
    }

    public class CategoryBudgetDto
    {
        public DonationCategory Category { get; set; }
        public string CategoryDisplay { get; set; }
        public decimal TotalDonated { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal Available => TotalDonated - TotalSpent;
    }

    public class DistrictExpenseDto
    {
        public long Id { get; set; }
        public long DistrictId { get; set; }
        public decimal Amount { get; set; }
        public DonationCategory Category { get; set; }
        public string CategoryDisplay { get; set; }
        public string Description { get; set; }
        public DateTime RecordedAt { get; set; }
    }
}