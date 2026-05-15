namespace CommunityHub.Application.API.Dtos
{
    public class FloorDto
    {
        public long Id { get; set; }
        public int Number { get; set; }
        public List<int> ApartmentNumbers { get; set; }
    }
}
