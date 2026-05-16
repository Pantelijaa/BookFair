using System;
using System.Collections.Generic;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IDistrictAccessRequestRepository
    {
        long Insert(DistrictAccessRequest request);
        DistrictAccessRequest? GetById(long requestId);
        List<DistrictAccessRequest> GetByCitizenId(long citizenId);
        List<DistrictAccessRequest> GetByCoordinatorId(long coordinatorId, string? statusFilter = null, string sortOrder = "desc");
        bool Delete(long requestId);
        void UpdateStatus(long requestId, DistrictAccessRequestStatus status, string? rejectionReason = null);
    }
}
