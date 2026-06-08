using CommunityHub.Application.API.Dtos;
using CommunityHub.Ui.ViewModels.Base;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Resident
{
    /// <summary>
    /// ViewModel koji predstavlja pojedinačni oglas na oglasnoj tabli. Sadrži sve informacije potrebne za prikaz oglasa
    /// </summary>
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
            ValidFrom = dto.StartDate;
            ValidTo = dto.EndDate;
            Category = dto.Category;
            CategoryLabel = dto.Category switch //lokalizacija
            {
                "Moving" => "Selidba",
                "ApplianceRepair" => "Popravke",
                "Lending" => "Pozajmljivanje",
                "Cleaning" => "Čišćenje",
                "Other" => "Ostalo",
                _ => dto.Category
            };
            Description = dto.Description;
            IsOwn = dto.ResidentID == currentResidentId;

            ArchiveCommand = new RelayCommand( 
                _ => _parent.ArchiveAd(this), //arhiviraj
                _ => IsOwn); //ako je ovo ispunjeno

            BookCommand = new RelayCommand(
                _ => _parent.BookHelp(this),
                _ => !IsOwn);
        }

        public long Id { get; }
        public long BuildingId { get; }
        public long ResidentId { get; }
        public string FullName { get; }
        public string TypeLabel { get; }
        public string DateRange { get; }
        public string ValidFrom { get; }
        public string ValidTo { get; }
        public string Category { get; }
        public string CategoryLabel { get; }
        public string Description { get; }

        //True ako je oglas trenutno prijavljenog stanara.
        public bool IsOwn { get; }

        //Arhiviraj oglas, aktivan samo na sopstvenim oglasima
        public ICommand ArchiveCommand { get; }
        public ICommand BookCommand { get; }
    }
}