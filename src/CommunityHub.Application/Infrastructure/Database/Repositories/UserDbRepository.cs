using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;

namespace CommunityHub.Application.Infrastructure.Database.Repositories;

public class UserDbRepository : BaseDbRepository, IUserRepository
{
    public UserDbRepository(IDbSession dbSession) : base(dbSession) { }

    public long? GetIdByCredentials(string username, string password)
    {
        // Oslanja se na konekciju iz UnitOfWork interfejsa umesto preuzimanja lokalne
        IDbCommand command = CreateCommand("SELECT id FROM users WHERE username = @username AND password = @password");

        // Parametrizovani upiti sprečavaju SQL injection napade
        AddParameter(command, "@username", username);
        AddParameter(command, "@password", password);

        // ExecuteScalar vraća prvu kolonu prvog reda (id u ovom slučaju)
        object? result = command.ExecuteScalar();

        if (result != null)
        {
            return Convert.ToInt64(result);
        }

        return null;
    }

    public User? GetById(long userId)
    {
        IDbCommand command = CreateCommand("SELECT id, username, password, name, surname, birthday, role FROM users WHERE id = @userId");
        AddParameter(command, "@userId", userId);

        return ReadSingle(command, MapReaderToUser);
    }

    public Role? GetRoleById(long userId)
    {
        // role je Postgres ENUM (user_role) - Npgsql ne ume da ga pročita kao
        // System.Object preko ExecuteScalar bez eksplicitnog mapiranja tipa,
        // pa ga eksplicitno kastujemo u text u samom upitu.
        IDbCommand command = CreateCommand("SELECT role::text FROM users WHERE id = @userId");

        AddParameter(command, "@userId", userId);

        object? result = command.ExecuteScalar();
        if (result != null)
        {
            Enum.TryParse(result.ToString(), true, out Role role);
            return role;
        }
        return null;
    }

    private User MapReaderToUser(IDataReader reader)
    {
        long id = reader.GetInt64(0);
        string username = reader.GetString(1);
        string password = reader.GetString(2);
        string name = reader.GetString(3);
        string surname = reader.GetString(4);
        DateTime birthday = reader.GetDateTime(5);
        Enum.TryParse(reader.GetString(6), true, out Role role);
        return new User(id, username, password, name, surname, birthday, role);
    }
}