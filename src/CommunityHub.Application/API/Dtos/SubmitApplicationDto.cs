namespace CommunityHub.Application.API.Dtos
{
    public class SubmitApplicationDto
    {
        public long CitizenId { get; set; }
        public long EventId { get; set; }
        public List<long> SelectedItemIds { get; set; }
    }
}