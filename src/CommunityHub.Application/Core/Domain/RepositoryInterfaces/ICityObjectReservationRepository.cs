namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface ICityObjectReservationRepository
    {
        long Insert(CityObjectReservation reservation);
        List<CityObjectReservation> GetByDistrictAndMonth(long districtId, int year, int month);
        List<CityObjectReservation> GetByDistrictAndYear(long districtId, int year);
        List<CityObjectReservation> GetAllByDistrict(long districtId);
        List<CityObjectReservation> GetHistoryForCityObject(long cityObjectId, long districtId);
        List<CityObjectReservation> GetReservationsByCoordinator(long coordinatorId);
    }
}
