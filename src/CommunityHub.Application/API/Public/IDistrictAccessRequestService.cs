using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;
using System.Collections.Generic;

namespace CommunityHub.Application.API.Public
{
    public interface IDistrictAccessRequestService
    {
        DistrictJoinResultDto SubmitJoinRequest(long citizenId, long districtId);
        List<DistrictAccessRequestDto> GetByCitizenId(long citizenId);
      //  List<DistrictAccessRequestDto> GetByCitizenId(long citizenId);
        List<DistrictAccessRequestDto> GetAll(long coordinatorId, string? statusFilter = null, string sortOrder = "desc");
        int GetCount(long coordinatorId);
        void Delete(long requestId, long citizenId);
        void Approve(long requestId);
        void Reject(long requestId, string reason);
    }
}