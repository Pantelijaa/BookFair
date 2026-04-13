using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.API.Public
{
    public interface IBuildingService
    {
        List<Building> GetAllByManagerId(long managerId);
        void Register(RegisterBuildingDto building, long managerId);
        int? GetApartmentFloorNumber(long buildingId, int apartmentNumber);
        List<Building> GetAll(string? addressFilter, string? neighborhoodFilter, string? cityFilter, string? countryFilter);
    }
}