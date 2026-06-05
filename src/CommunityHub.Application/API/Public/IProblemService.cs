using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface IProblemService
    {
        List<ProblemDto> GetAllByBuildingId(long buildingId);
        void MarkAsOptionallyResolved(long problemId);

        long ReportProblem(ReportProblemDto dto);
        List<ProblemDto> GetAllByReporterId(long reporterId);
        void ConfirmResolved(long problemId, long reporterUserId);
    }
}
