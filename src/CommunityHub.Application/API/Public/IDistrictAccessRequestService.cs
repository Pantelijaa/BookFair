using CommunityHub.Application.API.Dtos;
using System.Collections.Generic;

namespace CommunityHub.Application.API.Public
{
    public interface IDistrictAccessRequestService
    {
        DistrictJoinResultDto SubmitJoinRequest(long citizenId, long districtId);
      //  List<DistrictAccessRequestDto> GetByCitizenId(long citizenId);
        void Delete(long requestId, long citizenId);
        void Approve(long requestId);
        void Reject(long requestId, string reason);
    }
}