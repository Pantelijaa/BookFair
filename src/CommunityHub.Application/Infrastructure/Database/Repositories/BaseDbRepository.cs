using System;
using System.Collections.Generic;
using System.Data;
using CommunityHub.Application.Infrastructure.Session;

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

        protected List<TParent> ReadListGrouped<TParent, TChild>(
            IDbCommand command, 
            Func<IDataReader, TParent> parentMap, 
            Func<IDataReader, TParent, TChild?> childMap,
            Action<TParent, List<TChild>> setChild)
            where TParent : class
            where TChild : class
        {
            Dictionary<long, TParent> lookup = new Dictionary<long, TParent>();
            Dictionary<long, List<TChild>> childLists = new Dictionary<long, List<TChild>>();
            var order = new List<long>();

            using IDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                long id = Convert.ToInt64(reader["id"]);
                if (!lookup.TryGetValue(id, out var parent))
                {
                    parent = parentMap(reader);
                    lookup[id] = parent;
                    childLists[id] = new List<TChild>();
                    order.Add(id);
                }
                var child = childMap(reader, parent);
                if (child != null)
                    childLists[id].Add(child);
            }

            foreach (var (id, parent) in lookup)
                setChild(parent, childLists[id]);

            return order.Select(id => lookup[id]).ToList();
        }
    }
}