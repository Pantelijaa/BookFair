namespace CommunityHub.Application.Core.Domain
{
    public class Price
    {
        public long Id { get; private set; }
        public decimal Amount { get; private set; }
        public DateOnly ValidFrom { get; private set; }
        public DateOnly ValidTo { get; private set; }

        public Price(long id, decimal amount, DateOnly validFrom, DateOnly validTo)
        {
            Id = id;
            Amount = amount;
            ValidFrom = validFrom;
            ValidTo = validTo;
        }

        public Price(decimal amount, DateOnly validFrom, DateOnly validTo)
        {
            Id = 0;
            Amount = amount;
            ValidFrom = validFrom;
            ValidTo = validTo;
        }

        public string ToDisplayText()
        {
            return $"{Amount:0.##} RSD | {ValidFrom:dd.MM.yyyy.} - {ValidTo:dd.MM.yyyy.}";
        }
    }
}
