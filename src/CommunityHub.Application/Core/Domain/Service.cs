namespace CommunityHub.Application.Core.Domain
{
    public class Service
    {
        public long Id { get; private set; }
        public ServiceProvider Provider { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public PaymentType PaymentType { get; private set; }
        public City City { get; private set; }
        public List<Price> Prices { get; private set; }
        public List<ServiceImage> Images { get; private set; }

        public Service(long id, ServiceProvider provider, string name, string description, PaymentType paymentType, City city, List<Price> prices, List<ServiceImage> images)
        {
            Id = id;
            Provider = provider;
            Name = name;
            Description = description;
            PaymentType = paymentType;
            City = city;
            Prices = prices;
            Images = images;
        }

        public Service(ServiceProvider provider, string name, string description, PaymentType paymentType, City city, List<Price> prices, List<ServiceImage> images)
        {
            Id = 0;
            Provider = provider;
            Name = name;
            Description = description;
            PaymentType = paymentType;
            City = city;
            Prices = prices;
            Images = images;
        }
    }
}
