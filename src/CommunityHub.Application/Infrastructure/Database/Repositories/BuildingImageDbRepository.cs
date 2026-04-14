using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class BuildingImageDbRepository : IBuildingImageRepository
    {
        private readonly IUnitOfWork _uow;

        public BuildingImageDbRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public void Insert(BuildingImage img, long buildingId)
        {
            IDbCommand imgCmd = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                imgCmd.Transaction = _uow.Transaction;
            }
            imgCmd.CommandText = @"
                INSERT INTO building_image (building_id, url)
                VALUES (@building_id, @url);";
            
            IDbDataParameter buildingIdParam = imgCmd.CreateParameter();
            buildingIdParam.ParameterName = "@building_id";
            buildingIdParam.Value = buildingId;
            imgCmd.Parameters.Add(buildingIdParam);

            IDbDataParameter urlParam = imgCmd.CreateParameter();
            urlParam.ParameterName = "@url";
            urlParam.Value = img.Url;
            imgCmd.Parameters.Add(urlParam);

            imgCmd.ExecuteNonQuery();
        }
    }
}

