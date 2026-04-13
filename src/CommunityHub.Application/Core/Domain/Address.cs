namespace CommunityHub.Application.Core.Domain
{
    public class Address
    {
        public long Id { get; set; }
        public string Street { get; private set; }
        public int Number { get; private set; }

        public Address(long id, string street, int number)
        {
            Id = id;
            Street = street;
            Number = number;
        }

        public Address(string street, int number)
        {
            Id = 0;
            Street = street;
            Number = number;
        }
        public string GetNormalizedStreet()
        {
            return Domain.Street.NormalizeStreetName(this.Street);
        }

    }
}