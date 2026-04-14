using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;

namespace CommunityHub.Application.Infrastructure.Database.Repositories;

public class UserDbRepository : IUserRepository
    {
    private readonly IUnitOfWork _uow;

    public UserDbRepository(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public long? GetIdByCredentials(string username, string password)
    {
        // Oslanja se na konekciju iz UnitOfWork interfejsa umesto preuzimanja lokalne
        IDbCommand command = _uow.Connection.CreateCommand();
        if (_uow.Transaction != null) command.Transaction = _uow.Transaction;
        command.CommandText = "SELECT id FROM users WHERE username = @username AND password = @password";

        // Parametrizovani upiti sprečavaju SQL injection napade
        IDbDataParameter usernameParam = command.CreateParameter();
        usernameParam.ParameterName = "@username";
        usernameParam.Value = username;
        command.Parameters.Add(usernameParam);

        IDbDataParameter passwordParam = command.CreateParameter();
        passwordParam.ParameterName = "@password";
        passwordParam.Value = password;
        command.Parameters.Add(passwordParam);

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
        IDbCommand command = _uow.Connection.CreateCommand();
        if (_uow.Transaction != null) command.Transaction = _uow.Transaction;
        command.CommandText = "SELECT id, username, password, name, surname, birthday, role FROM users WHERE id = @userId";
        IDbDataParameter userIdParam = command.CreateParameter();
        userIdParam.ParameterName = "@userId";
        userIdParam.Value = userId;
        command.Parameters.Add(userIdParam);
        using IDataReader reader = command.ExecuteReader();
        if (reader.Read())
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
        return null;
    }

    public Role? GetRoleById(long userId)
    {
        IDbCommand command = _uow.Connection.CreateCommand();
        if (_uow.Transaction != null) command.Transaction = _uow.Transaction;
        command.CommandText = "SELECT role FROM users WHERE id = @userId";

        IDbDataParameter userIdParam = command.CreateParameter();
        userIdParam.ParameterName = "@userId";
        userIdParam.Value = userId;
        command.Parameters.Add(userIdParam);

        object? result = command.ExecuteScalar();
        if (result != null)
        {
            Enum.TryParse(result.ToString(), true, out Role role);
            return role;
        }
        return null;
    }
}


