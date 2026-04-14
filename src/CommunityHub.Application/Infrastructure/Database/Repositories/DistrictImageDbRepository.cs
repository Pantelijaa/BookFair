using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class DistrictImageDbRepository : IDistrictImageRepository
    {
        private readonly IUnitOfWork _uow;
        public DistrictImageDbRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }
        public void Insert(DistrictImage img, long districtId)
        {
            IDbCommand imgCmd = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                imgCmd.Transaction = _uow.Transaction;
            }
            imgCmd.CommandText = @"
                INSERT INTO district_image (district_id, url)
                VALUES (@district_id, @url);";
            
            IDbDataParameter districtIdParam = imgCmd.CreateParameter();
            districtIdParam.ParameterName = "@district_id";
            districtIdParam.Value = districtId;
            imgCmd.Parameters.Add(districtIdParam);

            IDbDataParameter urlParam = imgCmd.CreateParameter();
            urlParam.ParameterName = "@url";
            urlParam.Value = img.Url;
            imgCmd.Parameters.Add(urlParam);

            imgCmd.ExecuteNonQuery();
        }
    }
}

