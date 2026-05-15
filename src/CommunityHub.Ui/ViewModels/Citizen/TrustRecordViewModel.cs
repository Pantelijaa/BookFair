using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Base;

namespace CommunityHub.Ui.ViewModels.Citizen
{
    public class TrustRecordViewModel : ViewModelBase
    {
        private readonly ITrustRecordService _trustRecordService;
        private readonly ICitizenService _citizenService;
        private readonly long _userId;

        private long _citizenId;
        private long _districtId;

        // --- Own trust record ---

        private TrustRecordDto? _myRecord;
        public TrustRecordDto? MyRecord
        {
            get => _myRecord;
            set => SetProperty(ref _myRecord, value);
        }

        // --- All district members trust records ---

        private ObservableCollection<TrustRecordDto> _districtRecords = new();
        public ObservableCollection<TrustRecordDto> DistrictRecords
        {
            get => _districtRecords;
            set => SetProperty(ref _districtRecords, value);
        }

        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public ICommand RefreshCommand { get; }

        public TrustRecordViewModel(ITrustRecordService trustRecordService, ICitizenService citizenService, long userId)
        {
            _trustRecordService = trustRecordService;
            _citizenService = citizenService;
            _userId = userId;

            RefreshCommand = new RelayCommand(_ => LoadData());

            InitializeCitizen();
        }

        private void InitializeCitizen()
        {
            try
            {
                var citizen = _citizenService.GetByUserId(_userId);
                if (citizen == null)
                {
                    ErrorMessage = "Nije moguće učitati podatke o građaninu.";
                    return;
                }
                _citizenId = citizen.Id;
                _districtId = citizen.CurrentDistrictId ?? 0;

                if (_districtId == 0)
                {
                    ErrorMessage = "Niste član nijednog kvarta.";
                    return;
                }

                LoadData();
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        private void LoadData()
        {
            if (_districtId == 0) return;
            try
            {
                MyRecord = _trustRecordService.GetForCitizen(_citizenId, _districtId);
                var all = _trustRecordService.GetAllForDistrict(_districtId);
                DistrictRecords = new ObservableCollection<TrustRecordDto>(all);
                ErrorMessage = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }
    }
}