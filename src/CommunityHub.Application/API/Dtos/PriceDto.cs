namespace CommunityHub.Application.API.Dtos
{
    public class PriceDto
    {
        public long Id { get; set; }
        public decimal Amount { get; set; }
        public DateOnly ValidFrom { get; set; }
        public DateOnly ValidTo { get; set; }
        public string DisplayText { get; set; } = string.Empty;
    }
}
