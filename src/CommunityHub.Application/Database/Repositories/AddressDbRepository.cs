using CommunityHub.Application.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CommunityHub.Application.Database.Repositories
{
    public class AddressDbRepository
    {

        public Address? GetById(long id)
        {
            using IDbConnection connection = PostgresConnection.CreateConnection();
            IDbCommand command = connection.CreateCommand();
            command.CommandText = "SELECT street, number FROM address WHERE id = @addressId";
            IDbDataParameter addressIdParam = command.CreateParameter();
            addressIdParam.ParameterName = "@addressId";
            addressIdParam.Value = id;
            command.Parameters.Add(addressIdParam);

            using IDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                string street = reader.GetString(0);
                int number = reader.GetInt32(1);
                return new Address(id, street, number);
            }
            return null;
        }
    }
}
