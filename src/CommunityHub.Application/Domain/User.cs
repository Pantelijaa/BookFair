using System.Xml.Linq;

namespace CommunityHub.Application.Domain;

public enum Role
{
    Manager,
    Resident,
    Coordinator,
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
    public List<Post>? Posts { get; private set; }

    public User(long id, string username, string password, string name, string surname, DateTime birthDay, Role role)
    {
        Id = id;
        Username = username;
        Password = password;
        Name = name;
        Surname = surname;
        BirthDay = birthDay;
        Role = role;
        Posts = null;
    }

    public User(long id, Role role)
    {
        Id = id;
        Role = role;
        Username = "";
        Password = "";
        Name = "";
        Surname = "";
    }

    public void AddPost(Post post)
    {
        if (Posts == null)
        {
            Posts = new List<Post>();
        }

        Posts.Add(post);
        post.User = this;
    }
}
