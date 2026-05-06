using System;
using System.Collections.Generic;
using System.Data;
using CommunityHub.Application.Infrastructure.Connections;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public abstract class BaseDbRepository
    {
        protected readonly IDbSession _dbSession;

        protected BaseDbRepository(IDbSession dbSession)
        {
            _dbSession = dbSession;
        }

        protected IDbCommand CreateCommand(string commandText)
        {
            IDbCommand command = _dbSession.Connection.CreateCommand();
            command.CommandText = commandText;
            return command;
        }

        protected void AddParameter(IDbCommand command, string parameterName, object? value)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = parameterName;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }

        protected T? ReadSingle<T>(IDbCommand command, Func<IDataReader, T> mapFunc) where T : class
        {
            using IDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                return mapFunc(reader);
            }
            return null;
        }

        protected List<T> ReadList<T>(IDbCommand command, Func<IDataReader, T> mapFunc) where T : class
        {
            var results = new List<T>();
            using IDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                results.Add(mapFunc(reader));
            }
            return results;
        }
    }
}