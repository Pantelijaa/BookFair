using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.ReadModels;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IAdvertisementRepository
    {
        long Insert(Advertisement advertisement);

        Advertisement? GetById(long id);// Za dohvatanje jednog oglasa (npr. da bi se generisali TimeSlot-ovi ili pronašao matching)

        List<Advertisement> GetActiveByBuildingId(long buildingId); //pregled svih aktivnih oglasa
        List<Advertisement> GetArchivedByBuildingId(long buildingId);

        List<Advertisement> GetMatchingAds(AdvertisementCategory category, AdvertisementType oppositeType, DateOnly startDate,  DateOnly endDate, long buildingId, long excludeId);

        MostActiveResidentReadModel GetMostActiveResidentByBuildingId(long buildingId);

        public int GetActiveCountForCategory(long buildingId, string category);

        DateOnly? GetOldestStartDateInBuilding(long buildingId);
        void UpdateStatus(long Id, AdvertisementStatus status); //arhiviranje jednog oglasa

        void ArchiveExpiredAds(); //poziva se pri svakom ucitavanju oglasne table

        int GetCountByTypeInRange(long buildingId, DateOnly startDate, DateOnly endDate, AdvertisementType type);

        List<BookedTimeslotDto> GetBookedTimeslotsForAd(long advertisementId);
        int GetCountByTypeAndCategoryInRange(long buildingId, DateOnly startDate, DateOnly endDate, AdvertisementType type, AdvertisementCategory category);
    }
}
