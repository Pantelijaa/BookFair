namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IBuildingRepository
    {
        
        List<Building> GetAll(string? addressFilter, string? neighborhoodFilter, string? cityFilter, string? countryFilter);
        Building? GetById(long buildingId);
        List<Building> GetAllByManagerId(long managerId);
        long Insert(Building building, long managerId);
    }
}
