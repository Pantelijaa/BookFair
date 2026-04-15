namespace CommunityHub.Application.Core.Domain
{
    public class ServiceImage
    {
        public long Id { get; private set; }
        public string Path { get; private set; }

        public ServiceImage(long id, string path)
        {
            Id = id;
            Path = path;
        }

        public ServiceImage(string path)
        {
            Id = 0;
            Path = path;
        }
    }
}
