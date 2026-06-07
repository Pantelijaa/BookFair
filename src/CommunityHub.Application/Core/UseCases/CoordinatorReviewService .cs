using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Attributes;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;

namespace CommunityHub.Application.Core.UseCases
{
    public class CoordinatorReviewService : ICoordinatorReviewService
    {
        private const int MaxRemovedReviews = 3;

        private readonly ICoordinatorReviewRepository _reviewRepo;
        private readonly ITrustRecordRepository _trustRecordRepo;
        private readonly ICitizenRepository _citizenRepo;
        private readonly IMapper _mapper;

        public CoordinatorReviewService(
            ICoordinatorReviewRepository reviewRepo,
            ITrustRecordRepository trustRecordRepo,
            ICitizenRepository citizenRepo,
            IMapper mapper)
        {
            _reviewRepo = reviewRepo;
            _trustRecordRepo = trustRecordRepo;
            _citizenRepo = citizenRepo;
            _mapper = mapper;
        }

        [Transactional]
        public void AddReview(CreateCoordinatorReviewDto dto)
        {
            // Provjera: građanin nije previše puta uklonjen
            int removedCount = _reviewRepo.GetRemovedReviewCountByCitizen(dto.CitizenId);
            if (removedCount >= MaxRemovedReviews)
                throw new InvalidOperationException(
                    "Ne možete ostavljati recenzije jer su vam uklonjene 3 ili više recenzija.");

            // Provjera: samo jednom mesečno
            var existing = _reviewRepo.GetByCitizenAndDistrictInCurrentMonth(dto.CitizenId, dto.DistrictId);
            if (existing != null)
                throw new InvalidOperationException(
                    "Već ste ostavili recenziju za koordinatora ovog kvarta ovog meseca.");

            // Domenski konstruktor validira ocenu i obrazloženje
            var review = new CoordinatorReview(dto.CitizenId, dto.DistrictId, dto.Rating, dto.Explanation);
            _reviewRepo.Insert(review);
        }

        public double GetAverageRatingForCoordinator(long coordinatorId)
        {
            return _reviewRepo.GetAverageRatingForCoordinator(coordinatorId);
        }

        public List<CoordinatorReviewDto> GetReviewsByDistrict(long districtId)
        {
            var reviews = _reviewRepo.GetByDistrictId(districtId)
                .Where(r => !r.IsRemoved)
                .ToList();
            return _mapper.Map<List<CoordinatorReviewDto>>(reviews);
        }

        public List<AnonymousReveiwDto> GetReviewsForCoordinator(long coordinatorId)
        {
            var reviews = _reviewRepo.GetByCoordinatorId(coordinatorId)
                .Where(r => !r.IsRemoved)
                .ToList();
            return _mapper.Map<List<AnonymousReveiwDto>>(reviews);
        }

        [Transactional]
        public bool ReportReview(long reviewId, long reporterCitizenId)
        {
            var review = _reviewRepo.GetById(reviewId);
            if (review == null || review.IsRemoved)
                return false;

            // Isti citizen ne može prijaviti istu recenziju dva puta
            if (_reviewRepo.HasCitizenReported(reviewId, reporterCitizenId))
                throw new InvalidOperationException("Već ste prijavili ovu recenziju.");

            // Evidentiramo prijavu u posebnoj tabeli
            _reviewRepo.InsertReport(reviewId, reporterCitizenId);

            // Dobavi nivo prijavljivača koristeći njegov kvart
            var citizen = _citizenRepo.GetByIdWithAddress(reporterCitizenId);
            CitizenLevel reporterLevel = CitizenLevel.NewInDistrict;

            if (citizen?.CurrentDistrictId != null)
            {
                var trustRecord = _trustRecordRepo.GetByCitizenAndDistrict(
                    reporterCitizenId, citizen.CurrentDistrictId.Value);
                reporterLevel = trustRecord?.ComputeLevel() ?? CitizenLevel.NewInDistrict;
            }

            review.AddReport(reporterLevel);
            _reviewRepo.Update(review);

            return review.IsRemoved;
        }
    }
}