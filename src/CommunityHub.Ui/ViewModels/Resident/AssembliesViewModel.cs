using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Resident
{
    public class AssembliesViewModel : ViewModelBase
    {
        private readonly IAssemblyService _assemblyService;
        private readonly IBuildingMembershipService _membershipService;
        private readonly long _userId;

        // Zgrade u kojima stanar ima članstvo
        public ObservableCollection<ResidentMembershipDto> UserMemberships { get; } = new();

        private ResidentMembershipDto? _selectedMembership;
        public ResidentMembershipDto? SelectedMembership
        {
            get => _selectedMembership;
            set
            {
                SetProperty(ref _selectedMembership, value);
                LoadAssemblies();
            }
        }

        // Sada je lista novih ViewModela, a ne sirovih DTO-ova
        public ObservableCollection<AssemblyItemViewModel> Assemblies { get; } = new();

        private AssemblyItemViewModel? _selectedAssembly;
        public AssemblyItemViewModel? SelectedAssembly
        {
            get => _selectedAssembly;
            set
            {
                SetProperty(ref _selectedAssembly, value);
                OnPropertyChanged(nameof(CanRegister));
                OnPropertyChanged(nameof(CanCancel));
                OnPropertyChanged(nameof(CanSuggestTheme));
            }
        }

        // Predlaganje teme
        private string _suggestedThemeText = string.Empty;
        public string SuggestedThemeText
        {
            get => _suggestedThemeText;
            set { SetProperty(ref _suggestedThemeText, value); OnPropertyChanged(nameof(CanSuggestTheme)); }
        }

        // svaki put kada se selektuje neka skups, proveravamo da li je moguće registrovati prisustvo,
        // otkazati ili predložiti temu i osvežavamo CanExecute stanja komandi
        public bool CanRegister => SelectedAssembly != null
            && SelectedAssembly.CanRegisterOrCancel
            && !SelectedAssembly.IsWithin24Hours
            && !SelectedAssembly.MyApartmentAccepted;

        public bool CanCancel => SelectedAssembly != null
            && SelectedAssembly.CanRegisterOrCancel
            && !SelectedAssembly.IsWithin24Hours
            && SelectedAssembly.MyApartmentAccepted;

        public bool CanSuggestTheme => SelectedAssembly != null
            && SelectedAssembly.CanRegisterOrCancel
            && !SelectedAssembly.IsWithin24Hours
            && !string.IsNullOrWhiteSpace(SuggestedThemeText);

        public ICommand RegisterAttendanceCommand { get; }
        public ICommand CancelAttendanceCommand { get; }
        public ICommand SuggestThemeCommand { get; }

        public AssembliesViewModel(IAssemblyService assemblyService,
                                   IBuildingMembershipService membershipService,
                                   long userId)
        {
            _assemblyService = assemblyService;
            _membershipService = membershipService;
            _userId = userId;

            RegisterAttendanceCommand = new RelayCommand(_ => RegisterAttendance(), _ => CanRegister);
            CancelAttendanceCommand = new RelayCommand(_ => CancelAttendance(), _ => CanCancel);
            SuggestThemeCommand = new RelayCommand(_ => SuggestTheme(), _ => CanSuggestTheme);

            LoadMemberships();
        }

        private void LoadMemberships()
        {
            var memberships = _membershipService.GetMembershipsByResident(_userId);
            UserMemberships.Clear();
            foreach (var m in memberships)
                UserMemberships.Add(m);
            SelectedMembership = UserMemberships.FirstOrDefault();
        }

        private void LoadAssemblies()
        {
            Assemblies.Clear();
            if (SelectedMembership == null) return; //da li smo selektovali zgradu
            try
            {
                // Pozivamo servis koji vraća sirovu listu DTO-ova
                var list = _assemblyService.GetAssembliesForBuilding(
                    SelectedMembership.BuildingId,
                    SelectedMembership.ApartmentNumber);

                // Mapiramo svaki DTO iz baze u naš novokreirani ViewModel
                foreach (var a in list)
                {
                    var assemblyItemVm = new AssemblyItemViewModel(a, SelectedMembership.ApartmentNumber);
                    Assemblies.Add(assemblyItemVm);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju skupština: {ex.Message}",
                    "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RegisterAttendance()
        {
            if (SelectedAssembly == null || SelectedMembership == null) return;
            try
            {
                _assemblyService.RegisterAttendance(new RegisterAttendanceDto
                {
                    AssemblyId = SelectedAssembly.Id,
                    UserId = _userId,
                    BuildingId = SelectedMembership.BuildingId,
                    IsAttending = true
                });
                MessageBox.Show("Prisustvo je uspešno prijavljeno.", "Uspeh",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                LoadAssemblies();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška: {ex.Message}", "Greška",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelAttendance()
        {
            if (SelectedAssembly == null || SelectedMembership == null) return;
            try
            {
                _assemblyService.RegisterAttendance(new RegisterAttendanceDto
                {
                    AssemblyId = SelectedAssembly.Id,
                    UserId = _userId,
                    BuildingId = SelectedMembership.BuildingId,
                    IsAttending = false
                });
                MessageBox.Show("Prisustvo je uspešno otkazano.", "Uspeh",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                LoadAssemblies();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška: {ex.Message}", "Greška",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SuggestTheme()
        {
            if (SelectedAssembly == null || SelectedMembership == null) return;
            try
            {
                _assemblyService.SuggestTheme(new SuggestThemeDto
                {
                    AssemblyId = SelectedAssembly.Id,
                    BuildingId = SelectedMembership.BuildingId,
                    UserId = _userId,
                    Description = SuggestedThemeText.Trim()
                });
                SuggestedThemeText = string.Empty;
                MessageBox.Show("Tema je uspešno predložena.", "Uspeh",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                LoadAssemblies();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška: {ex.Message}", "Greška",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}