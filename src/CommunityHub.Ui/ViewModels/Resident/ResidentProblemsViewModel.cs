using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Resident
{
    public class ResidentProblemsViewModel : ViewModelBase
    {
        private readonly IProblemService _problemService;
        private readonly IBuildingMembershipService _membershipService;
        private readonly long _userId;

        public ObservableCollection<ProblemDto> Problems { get; } = new();

        // Zgrade u kojima stanar ima članstvo — ComboBox za izbor pri prijavi problema
        public ObservableCollection<ResidentMembershipDto> UserMemberships { get; } = new();

        // Forma za prijavu problema (Spec 2.7)

        private ResidentMembershipDto? _selectedMembership;
        public ResidentMembershipDto? SelectedMembership
        {
            get => _selectedMembership;
            set { SetProperty(ref _selectedMembership, value); OnPropertyChanged(nameof(CanSubmit)); }
        }

        private string _description = string.Empty;
        public string Description
        {
            get => _description;
            set { SetProperty(ref _description, value); OnPropertyChanged(nameof(CanSubmit)); }
        }

        private PriorityItem _selectedPriority;
        public PriorityItem SelectedPriority
        {
            get => _selectedPriority;
            set => SetProperty(ref _selectedPriority, value);
        }

        // Lista prioriteta za ComboBox
        public List<PriorityItem> Priorities { get; } = new()
        {
            new PriorityItem("Low",    "Može da čeka"),
            new PriorityItem("Medium", "Treba rešiti u narednom periodu"),
            new PriorityItem("High",   "Potrebno hitno rešavanje")
        };

        public bool CanSubmit => !string.IsNullOrWhiteSpace(Description) && SelectedMembership != null;

        public ICommand SubmitProblemCommand { get; }

        // Spec 2.7: Stanar potvrđuje da je problem rešen — CommandParameter = problemId (long)
        public ICommand ConfirmResolvedCommand { get; }

        public ResidentProblemsViewModel(IProblemService problemService,
                                         IBuildingMembershipService membershipService,
                                         long userId)
        {
            _problemService = problemService;
            _membershipService = membershipService;
            _userId = userId;

            _selectedPriority = Priorities[0]; // Default: Low

            SubmitProblemCommand = new RelayCommand(_ => SubmitProblem(), _ => CanSubmit);

            ConfirmResolvedCommand = new RelayCommand(
                param => ConfirmResolved(param),
                param => param != null);

            LoadMemberships();
            LoadProblems();
        }

        private void LoadMemberships()
        {
            // GetMembershipsByResident vraća zgrade u kojima stanar ima članstvo
            var memberships = _membershipService.GetMembershipsByResident(_userId);
            UserMemberships.Clear();
            foreach (var m in memberships)
                UserMemberships.Add(m);
            SelectedMembership = UserMemberships.FirstOrDefault();
        }

        private void LoadProblems()
        {
           
            var list = _problemService.GetAllByReporterId(_userId);
            Problems.Clear();
            foreach (var p in list)
                Problems.Add(p);
        }

        // Spec 2.7: "Za zgradu u kojoj ima članstvo, stanar može prijaviti problem,
        // pri čemu navodi opis problema i prioritet."
        // "Datum prijavljivanja se automatski beleži." (rade servis/domen)
        // "Problem na početku ima status 'nerešen'." (rade servis/domen)
        private void SubmitProblem()
        {
            if (SelectedMembership == null) return;
            try
            {
                var dto = new ReportProblemDto
                {
                    ReporterUserId = _userId,
                    BuildingId = SelectedMembership.BuildingId,
                    Description = Description,
                    Priority = SelectedPriority.Value   // "Low"/"Medium"/"High"
                };
                _problemService.ReportProblem(dto);
                Description = string.Empty; //ocisti mjesto za unosenje opisa
                LoadProblems();
                MessageBox.Show("Problem je uspešno prijavljen.", "Uspeh",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška: {ex.Message}", "Greška",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Spec 2.7: "Stanar koji je prijavio problem mora potvrditi da je rešen,
        // pa tek onda prijava problema dobija status 'rešen'."
        private void ConfirmResolved(object? param)  // CommandParameter = problemId (long)
        {
            if (param is not long problemId) return;
            try
            {
                _problemService.ConfirmResolved(problemId, _userId);  
                LoadProblems();
                MessageBox.Show("Rešenje je potvrđeno. Problem je zatvoren.", "Uspeh",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška: {ex.Message}", "Greška",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class PriorityItem
    {
        public string Value { get; }
        public string Label { get; }
        public PriorityItem(string value, string label) { Value = value; Label = label; }
        public override string ToString() => Label;
    }
}
