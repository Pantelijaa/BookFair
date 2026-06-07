namespace CommunityHub.Application.Core.Domain
{
    public class BuildingManager : User
    {
        public List<Assembly> Assemblies { get; private set; }

        public BuildingManager(long id, string username, string password, string name, string surname, DateTime birthDay, Role role, List<Assembly> assemblies)
            : base(id, username, password, name, surname, birthDay, role)
        {
            Assemblies = assemblies;
        }

        public BuildingManager(long id, string name, string surname, List<Assembly> assemblies)
            : base(id, name, surname)
        {
            Assemblies = assemblies;
        }

        public bool HasConflictingAssembly(DateTime scheduledTime)
        {
            return Assemblies.Any(a =>
                a.ScheduledTime == scheduledTime &&
                a.IsConfirmedOrScheduled());
        }
    }
}
