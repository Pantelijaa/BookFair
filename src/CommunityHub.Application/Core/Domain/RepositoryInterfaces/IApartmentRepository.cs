namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IApartmentRepository
    {
        void Insert(Apartment apt, long floorId);
        public List<Apartment> GetAllByBuildingId(long buildingId);
        int? GetFloorNumber(long buildingId, int apartmentNumber);
        long? GetIdByBuildingAndNumber(long buildingId, int apartmentNumber);
    }
}
