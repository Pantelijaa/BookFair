using Npgsql;
using System;
using System.Data;
using System.Diagnostics.Metrics;
using System.Text.Json;

namespace CommunityHub.Application.Infrastructure.Session
{
    public class PostgresSession : IDbSession
    {
        private static readonly string ConnectionString = LoadConnectionString();
        private IDbConnection? _connection;

        public IDbConnection Connection
        {
            get
            {
                _connection ??= CreateConnection();
                if (_connection.State != ConnectionState.Open)
                {
                    _connection.Open();
                }
                return _connection;
            }
        }
        private static IDbConnection CreateConnection()
        {
            var connection = new NpgsqlConnection(ConnectionString);
            return connection;
        }

        private static string LoadConnectionString()
        {
            var configPath = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");

            if (!File.Exists(configPath))
            {
                throw new FileNotFoundException($"Configuration file not found at: {configPath}");
            }

            var json = File.ReadAllText(configPath);
            using var document = JsonDocument.Parse(json);

            var connectionString = document.RootElement
                .GetProperty("ConnectionStrings")
                .GetProperty("DefaultConnection")
                .GetString();

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found in configuration.");
            }

            return connectionString;
        }

        public void Dispose()
        {
            if (_connection != null)
            {
                if (_connection.State == ConnectionState.Open)
                    _connection.Close();
                _connection.Dispose();
                _connection = null;
            }
        }

    }
}

