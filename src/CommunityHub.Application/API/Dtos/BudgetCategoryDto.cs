namespace CommunityHub.Application.API.Dtos
{
    public class BudgetCategoryDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public long DistrictId { get; set; }
        public string DistrictName { get; set; }
        public decimal AmountCollected { get; set; }
        public decimal AmountSpent { get; set; }
        public decimal FreeFunds => AmountCollected - AmountSpent;
    }
}
