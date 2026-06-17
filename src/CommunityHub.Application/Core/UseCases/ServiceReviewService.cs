using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Attributes;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.UseCases
{
    public class ServiceReviewService : IServiceReviewService
    {
        private readonly IServicerReviewRepository _reviewRepo;
        private readonly IServiceAppointmentRepository _appointmentRepo;
        private readonly IMapper _mapper;

        public ServiceReviewService(IServicerReviewRepository reviewRepo, IServiceAppointmentRepository appointmentRepo, IMapper mapper)
        {
            _reviewRepo = reviewRepo;
            _appointmentRepo = appointmentRepo;
            _mapper = mapper;
        }
        public List<ServiceReviewDto> GetReviewsForCoordinator(long coordinatorId)
        {
            var reviews = _reviewRepo.GetReviewsByCoordinatorId(coordinatorId);
            return _mapper.Map<List<ServiceReviewDto>>(reviews);
        }
        public ServiceReviewDto GetById(long reviewId)
        {
            var review = _reviewRepo.GetById(reviewId);
            return _mapper.Map<ServiceReviewDto>(review);
        }
        [Transactional]
        public bool AddServiceReview(ServiceReviewDto dto)
        {
            var review = _mapper.Map<ServicerReview>(dto);
            var appointment = _appointmentRepo.GetById(dto.ServiceAppointmentId);

            review.CreatedAt = DateTime.UtcNow;
            if (review.isValid(appointment.ScheduledDate) && !doesReviewExist(dto.ServiceAppointmentId))
            {
                _reviewRepo.Insert(review);
                return true;
            }
            return false;
        }
        [Transactional]
        public bool UpdateServiceReview(ServiceReviewDto dto)
        {
            var review = _mapper.Map<ServicerReview>(dto);
            var oldReview = _reviewRepo.GetById(dto.Id);
           if(oldReview.isEditable(DateTime.UtcNow))
            {
                review.CreatedAt = oldReview.CreatedAt; // Preserve original creation date
                _reviewRepo.Update(review);
                return true;
            }
           return false;
        }
        private bool doesReviewExist(long appointmentId)
        {
            return _reviewRepo.GetByAppointmentId(appointmentId) != null;
        }
    }
}
