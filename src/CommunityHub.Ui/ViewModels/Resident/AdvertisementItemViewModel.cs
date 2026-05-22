using CommunityHub.Application.API.Dtos;
using CommunityHub.Ui.ViewModels.Base;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Resident
{
    public class AdvertisementItemViewModel : ViewModelBase
    {
        private readonly AdvertisementBoardViewModel _parent;

        public AdvertisementItemViewModel(AdvertisementDto dto, long currentResidentId,
                                          AdvertisementBoardViewModel parent)
        {
            _parent = parent;

            Id = dto.Id;
            BuildingId = dto.BuildingId;
            ResidentId = dto.ResidentID;
            FullName = $"{dto.ResidentName} {dto.ResidentSurname}";
            TypeLabel = dto.Type == "Offering" ? "Nudi pomoć" : "Traži pomoć";
            DateRange = $"{dto.StartDate} – {dto.EndDate}";
            Category = dto.Category;
            Description = dto.Description;
            IsOwn = dto.ResidentID == currentResidentId;

            ArchiveCommand = new RelayCommand(
                _ => _parent.ArchiveAd(this),
                _ => IsOwn);
        }

        public long Id { get; }
        public long BuildingId { get; }
        public long ResidentId { get; }
        public string FullName { get; }
        public string TypeLabel { get; }
        public string DateRange { get; }
        public string Category { get; }
        public string Description { get; }

        //True ako je oglas trenutno prijavljenog stanara.
        public bool IsOwn { get; }

        //Arhiviraj oglas, aktivan samo na sopstvenim oglasima
        public ICommand ArchiveCommand { get; }
    }
}