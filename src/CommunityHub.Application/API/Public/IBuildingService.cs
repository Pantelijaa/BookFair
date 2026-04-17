using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.API.Public
{
    public interface IBuildingService
    {
        List<BuildingDto> GetAllByManagerId(long managerId);
        List<BuildingDto> GetAll(string? addressFilter, string? neighborhoodFilter, string? cityFilter, string? countryFilter);
        Building GetById(long id);
        void Register(RegisterBuildingDto building, long managerId);
        int? GetApartmentFloorNumber(long buildingId, int apartmentNumber);
        List<FloorDto> GetAllFloorsInBuilding(long buildingId);
    }
}