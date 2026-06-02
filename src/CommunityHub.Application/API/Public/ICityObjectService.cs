using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface ICityObjectService
    {
        List<CityObjectDto> GetCityObjectsByDistrict(long districtId);
        bool VoteForCityObject(long citizenId, long cityObjectId);
        CityObjectReservationStatisticsDto GetMonthlyStatistics(long districtId, int year, int month);
        CityObjectReservationStatisticsDto GetYearlyStatistics(long districtId, int year);
        List<CityObjectReservationHistoryDto> GetReservationHistory(long cityObjectId, long districtId);
    }
}