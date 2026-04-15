namespace CommunityHub.Application.Core.Domain
{
    public class ServiceProvider : User
    {
        public ServiceProvider(long id, string username, string password, string name, string surname, DateTime birthDay)
            : base(id, username, password, name, surname, birthDay, Role.Servicer)
        {
        }
    }
}
