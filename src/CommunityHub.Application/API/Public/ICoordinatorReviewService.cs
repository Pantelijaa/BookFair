using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface ICoordinatorReviewService
    {
        /// <summary>Dodaje recenziju. Bacа izuzetak ako građanin nije u kvartu, već je ocenjivao ovaj mesec, ili mu je oduzeto više od 3 recenzije.</summary>
        void AddReview(CreateCoordinatorReviewDto dto);

        /// <summary>Vraća sve (neuklonjene) recenzije za koordinatora kvarta.</summary>
        List<CoordinatorReviewDto> GetReviewsByDistrict(long districtId);

        /// <summary>Vraća prosečnu ocenu za koordinatora.</summary>
        double GetAverageRatingForCoordinator(long coordinatorId);

        /// <summary>Prijavljuje recenziju. Vraća true ako je recenzija uklonjena zbog broja prijava.</summary>
        bool ReportReview(long reviewId, long reporterCitizenId);
        List<AnonymousReveiwDto> GetReviewsForCoordinator(long coordinatorId);
    }
}