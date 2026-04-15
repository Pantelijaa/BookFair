namespace CommunityHub.Application.Core.Domain
{
    public class Forum
    {
        public long Id { get; private set; }
        public ServiceProvider Creator { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public DateTime CreationTime { get; private set; }
        public ForumStatus Status { get; private set; }
        public List<ForumComment> Comments { get; private set; }

        public Forum(long id, ServiceProvider creator, string title, string description, DateTime creationTime, ForumStatus status)
        {
            Id = id;
            Creator = creator;
            Title = title;
            Description = description;
            CreationTime = creationTime;
            Status = status;
            Comments = new List<ForumComment>();
        }

        public Forum(ServiceProvider creator, string title, string description)
        {
            Id = 0;
            Creator = creator;
            Title = title;
            Description = description;
            CreationTime = DateTime.Now;
            Status = ForumStatus.Open;
            Comments = new List<ForumComment>();
        }

        public void AddComment(ForumComment comment)
        {
            Comments.Add(comment);
        }

        public bool CanCloseForum(long serviceProviderId)
        {
            return Creator.Id == serviceProviderId;
        }

        public void Close()
        {
            Status = ForumStatus.Closed;
        }
    }
}
