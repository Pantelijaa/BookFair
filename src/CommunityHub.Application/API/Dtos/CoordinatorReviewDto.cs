namespace CommunityHub.Application.API.Dtos
{
    public class CoordinatorReviewDto
    {
        public long Id { get; set; }
        public long CitizenId { get; set; }
        public string CitizenFirstName { get; set; }
        public string CitizenLastName { get; set; }
        public long DistrictId { get; set; }
        public int Rating { get; set; }
        public string? Explanation { get; set; }
        public DateTime CreatedAt { get; set; }
        public int ReportCount { get; set; }
        public bool IsRemoved { get; set; }
    }

    public class CreateCoordinatorReviewDto
    {
        public long CitizenId { get; set; }
        public long DistrictId { get; set; }
        public int Rating { get; set; }
        public string? Explanation { get; set; }
    }
}