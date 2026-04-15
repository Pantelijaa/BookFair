namespace CommunityHub.Application.API.Dtos
{
    public class RegisterServiceDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string PaymentType { get; set; } = string.Empty;
        public long CityId { get; set; }
        public List<PriceDto> Prices { get; set; } = new();
        public List<string> ImagePaths { get; set; } = new();
    }
}
