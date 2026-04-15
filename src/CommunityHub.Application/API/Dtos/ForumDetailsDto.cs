namespace CommunityHub.Application.API.Dtos
{
    public class ForumDetailsDto
    {
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CreatorName { get; set; } = string.Empty;
        public DateTime CreationTime { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool CanClose { get; set; }
        public List<ForumCommentDto> Comments { get; set; } = new();
    }
}
