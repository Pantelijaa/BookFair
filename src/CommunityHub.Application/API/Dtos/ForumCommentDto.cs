namespace CommunityHub.Application.API.Dtos
{
    public class ForumCommentDto
    {
        public long Id { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public string? AuthorCityName { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreationTime { get; set; }
        public int LikeCount { get; set; }
        public int DislikeCount { get; set; }
        public bool CurrentUserLiked { get; set; }
        public bool CurrentUserDisliked { get; set; }
    }
}
