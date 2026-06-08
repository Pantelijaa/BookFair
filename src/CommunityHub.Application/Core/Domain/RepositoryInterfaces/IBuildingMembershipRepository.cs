namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IBuildingMembershipRepository
    {
        long Insert(BuildingMembership membership);
        List<BuildingMembership> GetAllByBuildingId(long buildingId);
        bool IsApartmentOccupied(long buildingId, int apartmentNumber);
        int CountByBuildingId(long buildingId);
        List<BuildingMembership> GetAllByUserId(long userId);
    }
}
