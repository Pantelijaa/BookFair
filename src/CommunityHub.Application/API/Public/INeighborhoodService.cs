using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface INeighborhoodService
    {
        List<NeighborhoodDto> GetNeighborhoodsByCityId(long cityId);
    }
}
