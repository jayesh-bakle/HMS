using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Command;
using MediCore.Desktop.Services;
using MediCore.Application.Features.IPD.DTOs;
using System.Threading.Tasks;

namespace MediCore.Desktop.ViewModels
{
    public partial class IPDViewModel : BaseViewModel
    {
        private readonly IAdmissionService _admissionService;
        private readonly IBedService _bedService;
        private readonly IWardService _wardService;
        private readonly IDialogService _dialogService;

        [ObservableProperty]
        private string _searchTerm;

        [ObservableProperty]
        private ObservableCollection<AdmissionResponse> _admissions;

        [ObservableProperty]
        private AdmissionResponse _selectedAdmission;

        [ObservableProperty]
        private bool _isEditing;

        [ObservableProperty]
        private CreateAdmissionRequest _newAdmission;

        public ObservableCollection<AdmissionResponse> Admissions { get; } = new();
        public CreateAdmissionRequest NewAdmission { get; set; } = new();

        public ICommand SearchCommand { get; }
        public ICommand CreateAdmissionCommand { get; }
        public ICommand EditAdmissionCommand { get; }
        public ICommand DischargePatientCommand { get; }
        public ICommand TransferPatientCommand { get; }
        public ICommand SaveAdmissionCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand CreateBedCommand { get; }
        public ICommand CreateWardCommand { get; }
        public ICommand DischargePatientCommand { get; }
        public ICommand TransferPatientCommand { get; }
        public ICommand CreateBedCommand { get; }
        public ICommand CreateWardCommand { get; }
        public ICommand AssignBedCommand { get; }
        public ICommand ReleaseBedCommand { get; }
        public ICommand CreateWardCommand { get; }
        public ICommand DischargePatientCommand { get; }
        public ICommand TransferPatientCommand { get; }
        public ICommand CreateBedCommand { get; }
        public ICommand CreateWardCommand { get; }

        public ObservableCollection<AdmissionResponse> Admissions { get; } = new();
        public CreateAdmissionRequest NewAdmission { get; set; } = new();

        public ICommand SearchCommand { get; }
        public ICommand CreateAdmissionCommand { get; }
        public ICommand EditAdmissionCommand { get; }
        public ICommand DischargePatientCommand { get; }
        public ICommand TransferPatientCommand { get; }
        public ICommand SaveAdmissionCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand CreateBedCommand { get; }
        public ICommand CreateWardCommand { get; }
        public ICommand DischargePatientCommand { get; }
        public ICommand TransferPatientCommand { get; }
        public ICommand CreateBedCommand { get; }
        public ICommand CreateWardCommand { get; }

        public ObservableCollection<AdmissionResponse> Admissions { get; } = new();
        public CreateAdmissionRequest NewAdmission { get; set; } = new();

        public IPDViewModel(
            IAdmissionService admissionService,
            IBedService bedService,
            IWardService wardService,
            IDialogService dialogService)
        {
            _dialogService = dialogService;
            _dialogService = dialogService;

            Admissions = new ObservableCollection<AdmissionResponse>();
            NewAdmission = new CreateAdmissionRequest();

            SearchCommand = new AsyncRelayCommand(SearchAsync);
            CreateAdmissionCommand = new AsyncRelayCommand(CreateAdmissionAsync);
            EditAdmissionCommand = new AsyncRelayCommand<AdmissionResponse>(EditAdmissionAsync);
            DischargePatientCommand = new AsyncRelayCommand<AdmissionResponse>(DischargePatientAsync);
            TransferPatientCommand = new AsyncRelayCommand<AdmissionResponse>(TransferPatientAsync);
            SaveAdmissionCommand = new AsyncRelayCommand(SaveAdmissionAsync);
            CancelCommand = new RelayCommand(CancelEdit);
            CreateBedCommand = new AsyncRelayCommand(CreateBedAsync);
            CreateWardCommand = new AsyncRelayCommand(CreateWardAsync);
            AssignBedCommand = new AsyncRelayCommand<AdmissionResponse>(AssignBedAsync);
            ReleaseBedCommand = new AsyncRelayCommand<BedResponse>(ReleaseBedAsync);
            CreateWardCommand = new AsyncRelayCommand(CreateWardAsync);

            LoadAdmissionsAsync();
        }

        public ObservableCollection<AdmissionResponse> Admissions { get; } = new();
        public CreateAdmissionRequest NewAdmission { get; set; } = new();

        public ICommand SearchCommand { get; }
        public ICommand CreateAdmissionCommand { get; }
        public ICommand EditAdmissionCommand { get; }
        public ICommand DischargePatientCommand { get; }
        public ICommand TransferPatientCommand { get; }
        public ICommand SaveAdmissionCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand CreateBedCommand { get; }
        public ICommand CreateWardCommand { get; }
        public ICommand AssignBedCommand { get; }
        public ICommand ReleaseBedCommand { get; }
        public ICommand CreateWardCommand { get; }

        private async Task LoadAdmissionsAsync()
        {
            IsBusy = true;
            BusyMessage = "Loading admissions...";

            try
            {
                // TODO: Load admissions from service
            }
            catch (Exception ex)
            {
                // Log error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task SearchAsync()
        {
            IsBusy = true;
            BusyMessage = "Searching admissions...";

            try
            {
                // TODO: Implement search
            }
            catch (Exception ex)
            {
                // Log error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task CreateAdmissionAsync()
        {
            if (NewAdmission == null) return;

            IsBusy = true;
            BusyMessage = "Creating admission...";

            try
            {
                // TODO: Create admission
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Admission created successfully");
                NewAdmission = new CreateAdmissionRequest();
                await LoadAdmissionsAsync();
            }
            catch (Exception ex)
            {
                // Show error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task EditAdmissionAsync(AdmissionResponse admission)
        {
            if (admission == null) return;
            IsEditing = true;
            // TODO: Load admission data for editing
        }

        private async Task DischargePatientAsync(AdmissionResponse admission)
        {
            if (admission == null) return;

            var result = await App.Current.Services.GetRequiredService<IDialogService>().ShowConfirmationAsync(
                "Discharge Patient", $"Are you sure you want to discharge patient {admission.PatientName}?");

            if (result)
            {
                IsBusy = true;
                try
                {
                    // TODO: Discharge patient
                    await LoadAdmissionsAsync();
                }
                catch (Exception ex)
                {
                    // Show error
                }
                finally
                {
                    IsBusy = false;
                }
            }
        }

        private async Task TransferPatientAsync(AdmissionResponse admission)
        {
            if (admission == null) return;
            IsEditing = true;
            // TODO: Load transfer data
        }

        private async Task SaveAdmissionAsync()
        {
            IsBusy = true;
            try
            {
                // TODO: Save admission
                IsEditing = false;
                await LoadAdmissionsAsync();
            }
            catch (Exception ex)
            {
                // Show error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void CancelEdit()
        {
            IsEditing = false;
        }
    }
}
