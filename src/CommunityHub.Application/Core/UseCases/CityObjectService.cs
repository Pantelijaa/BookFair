using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Attributes;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;

namespace CommunityHub.Application.Core.UseCases
{
    public class CityObjectService : ICityObjectService
    {
        private readonly ICityObjectRepository _cityObjectRepo;
        private readonly ICityObjectVoteRepository _voteRepo;
        private readonly ICityObjectReservationRepository _reservationRepo;
        private readonly IMapper _mapper;

        public CityObjectService(
            ICityObjectRepository cityObjectRepo,
            ICityObjectVoteRepository voteRepo,
            ICityObjectReservationRepository reservationRepo,
            IMapper mapper)
        {
            _cityObjectRepo = cityObjectRepo;
            _voteRepo = voteRepo;
            _reservationRepo = reservationRepo;
            _mapper = mapper;
        }

        public List<CityObjectDto> GetCityObjectsByDistrict(long districtId)
        {
            var objects = _cityObjectRepo.GetByDistrictId(districtId);
            return _mapper.Map<List<CityObjectDto>>(objects);
        }

        public List<CityObjectDto> GetCityObjectsByCoordinator(long coordinatorId)
        {
            var objects = _cityObjectRepo.GetByCoordinatorId(coordinatorId);
            return _mapper.Map<List<CityObjectDto>>(objects);
        }

        [Transactional]
        public bool VoteForCityObject(long citizenId, long cityObjectId)
        {
            if (_voteRepo.HasVoted(citizenId, cityObjectId))
                return false;

            var vote = new CityObjectVote(citizenId, cityObjectId);
            _voteRepo.Insert(vote);

            // Koristimo domensku metodu UpdateVoteCount
            var cityObject = _cityObjectRepo.GetById(cityObjectId);
            if (cityObject != null)
            {
                cityObject.UpdateVoteCount(cityObject.VoteCount + 1);
                _cityObjectRepo.UpdateVoteCount(cityObjectId, cityObject.VoteCount);
            }

            return true;
        }

        public CityObjectReservationStatisticsDto GetMonthlyStatistics(long districtId, int year, int month)
        {
            var allReservations = _reservationRepo.GetAllByDistrict(districtId);

            // Filtriraj rezervacije samo za zadati mesec i godinu
            var reservations = allReservations
                .Where(r => r.ReservationDateStart.Year == year && r.ReservationDateStart.Month == month)
                .ToList();

            var stats = BuildStatistics(reservations);

            var monthNames = new[] { "", "Januar", "Februar", "Mart", "April", "Maj", "Jun",
                                         "Jul", "Avgust", "Septembar", "Oktobar", "Novembar", "Decembar" };
            for (int m = 1; m <= 12; m++)
            {
                stats.PeriodBreakdown.Add(new PeriodVisitCountDto
                {
                    PeriodLabel = monthNames[m],
                    VisitCount = allReservations.Count(r =>
                        r.ReservationDateStart.Year == year && r.ReservationDateStart.Month == m)
                });
            }
            return stats;
        }

        public CityObjectReservationStatisticsDto GetYearlyStatistics(long districtId, int year)
        {
            var allReservations = _reservationRepo.GetAllByDistrict(districtId);

            // Filtriraj rezervacije samo za zadatu godinu
            var reservations = allReservations
                .Where(r => r.ReservationDateStart.Year == year)
                .ToList();

            var stats = BuildStatistics(reservations);

            var years = allReservations
                .Select(r => r.ReservationDateStart.Year)
                .Distinct()
                .OrderBy(y => y);

            foreach (var y in years)
            {
                stats.PeriodBreakdown.Add(new PeriodVisitCountDto
                {
                    PeriodLabel = y.ToString(),
                    VisitCount = allReservations.Count(r => r.ReservationDateStart.Year == y)
                });
            }
            return stats;
        }

        public List<CityObjectReservationDto> GetReservationHistory(long cityObjectId, long districtId)
        {
            var reservations = _reservationRepo.GetHistoryForCityObject(cityObjectId, districtId);
            return _mapper.Map<List<CityObjectReservationDto>>(reservations);
        }

        private CityObjectReservationStatisticsDto BuildStatistics(List<CityObjectReservation> reservations)
        {
            var stats = new CityObjectReservationStatisticsDto
            {
                TotalReservations = reservations.Count
            };

            // Grupisemo direktno po podacima iz rezervacije (ne idemo ponovo u bazu)
            var groupedByObject = reservations
                .GroupBy(r => new { r.CityObject.Id, r.CityObject.Name });

            foreach (var group in groupedByObject)
            {
                stats.ObjectVisitCounts.Add(new CityObjectVisitCountDto
                {
                    CityObjectId = group.Key.Id,
                    CityObjectName = group.Key.Name,
                    VisitCount = group.Count()
                });
            }

            return stats;
        }
    }
}
