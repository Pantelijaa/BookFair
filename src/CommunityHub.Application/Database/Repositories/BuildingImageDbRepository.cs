using CommunityHub.Application.Domain;
using System.Data;

namespace CommunityHub.Application.Database.Repositories
{
    public class BuildingImageDbRepository
    {
        public void Insert(BuildingImage img, long buildingId, IDbConnection connection, IDbTransaction transaction)
        {
            IDbCommand imgCmd = connection.CreateCommand();
            imgCmd.Transaction = transaction;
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