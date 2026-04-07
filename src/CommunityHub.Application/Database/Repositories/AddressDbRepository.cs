using CommunityHub.Application.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CommunityHub.Application.Database.Repositories
{
    public class AddressDbRepository
    {

        public long Insert(Address address, IDbConnection connection, IDbTransaction transaction)
        {
            IDbCommand command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"
                INSERT INTO address (street, number)
                VALUES (@street, @number)
                RETURNING id;";

            IDbDataParameter NameParam = command.CreateParameter();
            NameParam.ParameterName = "@street";
            NameParam.Value = address.Street;
            command.Parameters.Add(NameParam);

            IDbDataParameter floorNumberParam = command.CreateParameter();
            floorNumberParam.ParameterName = "@number";
            floorNumberParam.Value = address.Number;
            command.Parameters.Add(floorNumberParam);

            return Convert.ToInt64(command.ExecuteScalar());
        }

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
