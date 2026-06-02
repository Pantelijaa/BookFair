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

        [Transactional]
        public bool VoteForCityObject(long citizenId, long cityObjectId)
        {
            if (_voteRepo.HasVoted(citizenId, cityObjectId))
                return false;

            var vote = new CityObjectVote(citizenId, cityObjectId);
            _voteRepo.Insert(vote);

            // Update vote count
            var cityObject = _cityObjectRepo.GetById(cityObjectId);
            if (cityObject != null)
            {
                _cityObjectRepo.UpdateVoteCount(cityObjectId, cityObject.VoteCount + 1);
            }

            return true;
        }

        public CityObjectReservationStatisticsDto GetMonthlyStatistics(long districtId, int year, int month)
        {
            var reservations = _reservationRepo.GetByDistrictAndMonth(districtId, year, month);
            return BuildStatistics(reservations);
        }

        public CityObjectReservationStatisticsDto GetYearlyStatistics(long districtId, int year)
        {
            var reservations = _reservationRepo.GetByDistrictAndYear(districtId, year);
            return BuildStatistics(reservations);
        }

        public List<CityObjectReservationHistoryDto> GetReservationHistory(long cityObjectId, long districtId)
        {
            var reservations = _reservationRepo.GetHistoryForCityObject(cityObjectId, districtId);
            return _mapper.Map<List<CityObjectReservationHistoryDto>>(reservations);
        }

        private CityObjectReservationStatisticsDto BuildStatistics(List<CityObjectReservation> reservations)
        {
            var stats = new CityObjectReservationStatisticsDto
            {
                TotalReservations = reservations.Count
            };

            var groupedByObject = reservations.GroupBy(r => r.CityObjectId);

            foreach (var group in groupedByObject)
            {
                var cityObject = _cityObjectRepo.GetById(group.Key);
                if (cityObject != null)
                {
                    stats.ObjectVisitCounts.Add(new CityObjectVisitCountDto
                    {
                        CityObjectId = cityObject.Id,
                        CityObjectName = cityObject.Name,
                        VisitCount = group.Count()
                    });
                }
            }

            return stats;
        }
    }
}