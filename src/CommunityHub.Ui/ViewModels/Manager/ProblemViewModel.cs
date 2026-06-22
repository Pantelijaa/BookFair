using CommunityHub.Application.API.Public;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Ui.ViewModels.Base;
using System.Collections.ObjectModel;
using CommunityHub.Ui.Services.Interfaces;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Manager
{
    public class ProblemViewModel : ViewModelBase
    {
        private readonly IProblemService _problemService;
        private readonly IBuildingService _buildingService;
        private readonly ICurrentUserSession _currentUserSession;
        private readonly IPopupService _popupService;
        private readonly ITranslationService _translationService;

        private ObservableCollection<BuildingDto> _buildings;
        public ObservableCollection<BuildingDto> Buildings
        {
            get => _buildings;
            set => SetProperty(ref _buildings, value);
        }

        private BuildingDto _selectedBuilding;
        public BuildingDto SelectedBuilding
        {
            get => _selectedBuilding;
            set
            {
                _selectedBuilding = value;
                OnPropertyChanged(nameof(SelectedBuilding));
                if (_selectedBuilding != null)
                {
                    LoadProblemsForSelectedBuilding(_selectedBuilding.Id);
                }
            }
        }

        private ObservableCollection<ProblemDto> _problems;
        public ObservableCollection<ProblemDto> Problems
        {
            get => _problems;
            set => SetProperty(ref _problems, value);
        }

        public ICommand MarkAsResolvedCommand { get; }

        public ProblemViewModel(
            IProblemService problemService,
            IBuildingService buildingService,
            ICurrentUserSession currentUserSession,
            IPopupService popupService,
            ITranslationService translationService)
        {
            _problemService = problemService;
            _buildingService = buildingService;
            _currentUserSession = currentUserSession;
            _popupService = popupService;
            _translationService = translationService;
            var buildingsList = _buildingService.GetAllByManagerId(_currentUserSession.UserId);
            Buildings = new ObservableCollection<BuildingDto>(buildingsList);
            SelectedBuilding = Buildings.FirstOrDefault() ?? throw new InvalidOperationException("No building found for the current manager.");
            MarkAsResolvedCommand = new RelayCommand(ExecuteMarkAsResolved);
        }

        private void LoadProblemsForSelectedBuilding(long buildingId)
        {
            var problemsList = _problemService.GetAllByBuildingId(SelectedBuilding.Id);
            Problems = new ObservableCollection<ProblemDto>(problemsList);
        }

        private void ExecuteMarkAsResolved(object? parameter)
        {
            if (parameter is long problemId)
            {
                MarkAsResolved(problemId);
            }
        }

        private void MarkAsResolved(long problemId)
        {
            bool confirmed = _popupService.Confirm(
                _translationService["ConfirmMarkProblemResolvedMessage"],
                _translationService["ConfirmMarkProblemResolvedTitle"]);

            if (!confirmed) 
            {
                _popupService.ShowToast(_translationService["MarkProblemResolvedCancelledMessage"], kind: ToastKind.Info);
                return;
            }

            _problemService.MarkAsOptionallyResolved(problemId);
            _popupService.ShowToast(_translationService["MarkProblemResolvedSuccessMessage"], kind: ToastKind.Success);
            LoadProblemsForSelectedBuilding(_selectedBuilding.Id);
        }
    }
}
