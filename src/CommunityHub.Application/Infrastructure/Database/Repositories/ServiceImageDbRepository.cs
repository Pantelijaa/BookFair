using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class ServiceImageDbRepository : BaseDbRepository, IServiceImageRepository
    {
        
        public ServiceImageDbRepository(IUnitOfWork uow) : base(uow) {}

        public void Insert(ServiceImage image, long serviceId)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO servicer_service_image (service_id, path)
                VALUES (@serviceId, @path)");

            AddParameter(command, "@serviceId", serviceId);
            AddParameter(command, "@path", image.Path);
            command.ExecuteNonQuery();
        }
    }
}
