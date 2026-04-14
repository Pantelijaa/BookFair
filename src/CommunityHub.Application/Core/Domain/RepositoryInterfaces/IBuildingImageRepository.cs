namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IBuildingImageRepository
    {
        void Insert(BuildingImage img, long buildingId);
    }
}
