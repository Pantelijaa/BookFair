namespace CommunityHub.Application.API.Dtos
{
    public class ProblemDto
    {
        public long Id { get; set; }
        public string ResidentName { get; set; }
        public string ResidentSurname { get; set; }
        public string BuiuldingStreet { get; set; }
        public int BuildingNumber { get; set; }
        public string Description { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; } 
        public DateOnly CreatedAt { get; set; }
    }
}
