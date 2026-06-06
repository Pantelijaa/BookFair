using CommunityHub.Application.API.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Public
{
    public interface IServiceReviewService
    {
        List<ServiceReviewDto> GetReviewsForCoordinator(long coordinatorId);
        ServiceReviewDto GetById(long id);
        void AddServiceReview(ServiceReviewDto dto);
        void UpdateServiceReview(ServiceReviewDto dto);
    }
}
