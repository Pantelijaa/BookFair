using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Base;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace CommunityHub.Ui.ViewModels.Manager
{
    public class AssemblyReportViewModel : ViewModelBase
    {
        private readonly IBuildingService _buildingService;
        private readonly ICurrentUserSession _currentUserSession;
        private readonly IAssemblyPrintService _assemblyPrintService;
        private readonly IPopupService _popupService;
        private readonly ITranslationService _translationService;

        private ObservableCollection<BuildingDto> _buildings;
        public ObservableCollection<BuildingDto> Buildings
        {
            get => _buildings;
            set { _buildings = value; OnPropertyChanged(nameof(Buildings)); }
        }

        private BuildingDto? _selectedBuilding;
        public BuildingDto? SelectedBuilding
        {
            get => _selectedBuilding;
            set { _selectedBuilding = value; OnPropertyChanged(nameof(SelectedBuilding)); }
        }

        private DateTime? _dateFrom;
        public DateTime? DateFrom
        {
            get => _dateFrom;
            set { _dateFrom = value; OnPropertyChanged(nameof(DateFrom)); }
        }

        private DateTime? _dateTo;
        public DateTime? DateTo
        {
            get => _dateTo;
            set { _dateTo = value; OnPropertyChanged(nameof(DateTo)); }
        }

        public ICommand GenerateReportCommand { get; }

        public AssemblyReportViewModel(
            IBuildingService buildingService,
            ICurrentUserSession currentUserSession,
            IAssemblyPrintService assemblyPrintService,
            IPopupService popupService,
            ITranslationService translationService)
        {
            _buildingService = buildingService;
            _currentUserSession = currentUserSession;
            _assemblyPrintService = assemblyPrintService;
            _popupService = popupService;
            _translationService = translationService;

            var list = _buildingService.GetAllByManagerId(_currentUserSession.UserId);
            Buildings = new ObservableCollection<BuildingDto>(list);

            GenerateReportCommand = new RelayCommand(
                _ => ExecuteGenerate(),
                _ => CanGenerate());
        }

        private bool CanGenerate() =>
            SelectedBuilding != null
            && DateFrom.HasValue
            && DateTo.HasValue
            && DateFrom.Value.Date <= DateTo.Value.Date;

        private void ExecuteGenerate()
        {
            bool confirmed = _popupService.Confirm(
                _translationService["ConfirmGenerateReportMessage"],
                _translationService["ConfirmGenerateReportTitle"]);

            if (!confirmed)
            {
                _popupService.ShowToast(_translationService["GenerateReportCancelledMessage"], kind: ToastKind.Info);
                return;
            }

            try
            {
                _assemblyPrintService.GenerateAndPreview(
                    SelectedBuilding!.Id,
                    DateFrom!.Value,
                    DateTo!.Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Greška pri generisanju izveštaja:\n{ex.Message}",
                    "Greška",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
