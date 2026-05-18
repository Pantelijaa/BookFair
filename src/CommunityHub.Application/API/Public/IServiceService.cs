using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface IServiceService
    {
        void Register(RegisterServiceDto dto, long serviceProviderId);
        List<ServiceListItemDto> GetByProviderId(long serviceProviderId);
        List<ServiceDto> GetServicesByCoordinatorId(long coordinatorId);
    }
}
