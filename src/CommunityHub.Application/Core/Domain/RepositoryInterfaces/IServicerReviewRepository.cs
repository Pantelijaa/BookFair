using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IServicerReviewRepository
    {
        long Insert(ServicerReview servicerReview);
        List<ServicerReview> GetReviewsByCoordinatorId(long coordinatorId);
        ServicerReview? GetById(long id);
        void Update(ServicerReview servicerReview);
        ServicerReview? GetByAppointmentId(long appointmentId);
    }
}
