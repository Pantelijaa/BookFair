namespace CommunityHub.Application.Core.Domain;

public enum Role
{
    BuildingManager,
    Resident,
    NeighborhoodCoordinator,
    Citizen,
    Servicer
}

public class User
{
    public long Id { get; private set; }
    public string Username { get; private set; }
    public string Password { get; private set; }
    public string Name { get; private set; }
    public string Surname { get; private set; }
    public DateTime BirthDay { get; private set; }
    public Role Role { get; set; }

    public User(long id,  string name, string surname)
    {
        Id = id;
        Name = name;
        Surname = surname;
        Username = string.Empty;
        Password = string.Empty;
    }

    public User(long id, string username, string password, string name, string surname, DateTime birthDay, Role role)
    {
        Id = id;
        Username = username;
        Password = password;
        Name = name;
        Surname = surname;
        BirthDay = birthDay;
        Role = role;
    }
}