using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface ICityObjectService
    {
        List<CityObjectDto> GetCityObjectsByDistrict(long districtId);
        List<CityObjectDto> GetCityObjectsByCoordinator(long coordinatorId);
        bool VoteForCityObject(long citizenId, long cityObjectId);
        CityObjectReservationStatisticsDto GetMonthlyStatistics(long districtId, int year, int month);
        CityObjectReservationStatisticsDto GetYearlyStatistics(long districtId, int year);
        List<CityObjectReservationDto> GetReservationHistory(long cityObjectId, long districtId);
    }
}