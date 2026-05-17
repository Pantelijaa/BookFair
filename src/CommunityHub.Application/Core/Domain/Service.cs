namespace CommunityHub.Application.Core.Domain
{
    public class Service
    {
        public long Id { get; private set; }
        public ServiceProvider Provider { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public PaymentType PaymentType { get; private set; }
        public District District { get; private set; }
        public List<Price> Prices { get; private set; }
        public List<ServiceImage> Images { get; private set; }

        public Service(long id, ServiceProvider provider, string name, string description, PaymentType paymentType, District district, List<Price> prices, List<ServiceImage> images)
        {
            Id = id;
            Provider = provider;
            Name = name;
            Description = description;
            PaymentType = paymentType;
            District = district;
            Prices = prices;
            Images = images;
        }

        public Service(ServiceProvider provider, string name, string description, PaymentType paymentType, District district, List<Price> prices, List<ServiceImage> images)
        {
            Id = 0;
            Provider = provider;
            Name = name;
            Description = description;
            PaymentType = paymentType;
            District = district;
            Prices = prices;
            Images = images;
        }
        public string GetPaymentTypeLabel()
        {
            return PaymentType == PaymentType.PerHour ? "Po satu" : "Po usluzi";
        }
        public void UpdatePrices(List<Price> newPrices)
        {
            Prices = newPrices;
        }
        public Price GetCurrentPrice()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            var price = Prices.FirstOrDefault(p => p.ValidFrom <= today && p.ValidTo >= today);
            return price ?? new Price(0, DateOnly.MinValue, DateOnly.MaxValue);
        }
    }
}
