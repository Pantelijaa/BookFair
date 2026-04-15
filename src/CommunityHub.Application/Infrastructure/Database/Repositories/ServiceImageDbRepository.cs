using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class ServiceImageDbRepository : IServiceImageRepository
    {
        private readonly IUnitOfWork _uow;

        public ServiceImageDbRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public void Insert(ServiceImage image, long serviceId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }

            command.CommandText = @"
                INSERT INTO servicer_service_image (service_id, path)
                VALUES (@serviceId, @path)";

            AddParameter(command, "@serviceId", serviceId);
            AddParameter(command, "@path", image.Path);
            command.ExecuteNonQuery();
        }

        private void AddParameter(IDbCommand command, string name, object value)
        {
            IDbDataParameter parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value;
            command.Parameters.Add(parameter);
        }
    }
}
