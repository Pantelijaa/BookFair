namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IApartmentRepository
    {
        void Insert(Apartment apt, long floorId);
        int? GetFloorNumber(long buildingId, int apartmentNumber);
        long? GetIdByBuildingAndNumber(long buildingId, int apartmentNumber);
    }
}
