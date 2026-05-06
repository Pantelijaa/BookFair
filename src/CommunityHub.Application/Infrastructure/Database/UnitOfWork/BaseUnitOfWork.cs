using System;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.UnitOfWork
{
    public class BaseUnitOfWork : IUnitOfWork
    {
        private IDbConnection? _connection;

        public IDbConnection Connection
        {
            get
            {
                _connection ??= PostgresConnection.CreateConnection();
                if (_connection.State != ConnectionState.Open)
                {
                    _connection.Open();
                }
                return _connection;
            }
        }

        public void Dispose()
        {
            _connection?.Dispose();
        }
    }
}

