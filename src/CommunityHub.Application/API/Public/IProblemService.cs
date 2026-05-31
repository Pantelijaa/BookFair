using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface IProblemService
    {
        List<ProblemDto> GetAllByBuildingId(long buildingId);
        void MarkAsOptionallyResolved(long problemId);
    }
}
