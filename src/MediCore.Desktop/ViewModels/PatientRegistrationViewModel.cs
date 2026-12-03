using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediCore.Desktop.Services;
using MediCore.Application.Features.PatientRegistration.DTOs;
using System.Threading.Tasks;

namespace MediCore.Desktop.ViewModels
{
    public partial class PatientRegistrationViewModel : BaseViewModel
    {
        private readonly IPatientService _patientService;
        private readonly IDialogService _dialogService;

        [ObservableProperty]
        private string _searchTerm;

        [ObservableProperty]
        private ObservableCollection<PatientResponse> _patients;

        [ObservableProperty]
        private PatientResponse _selectedPatient;

        [ObservableProperty]
        private bool _isEditing;

        [ObservableProperty]
        private CreatePatientRequest _newPatient;

        public ICommand SearchCommand { get; }
        public ICommand CreatePatientCommand { get; }
        public ICommand EditPatientCommand { get; }
        public ICommand DeletePatientCommand { get; }
        public ICommand SavePatientCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand GenerateUHIDCommand { get; }

        public PatientRegistrationViewModel(
            IPatientService patientService,
            IDialogService dialogService)
        {
            _dialogService = dialogService;
            _dialogService = dialogService;

            Patients = new ObservableCollection<PatientResponse>();
            NewPatient = new CreatePatientRequest();

            SearchCommand = new AsyncRelayCommand(SearchAsync);
            CreatePatientCommand = new AsyncRelayCommand(CreatePatientAsync);
            EditPatientCommand = new AsyncRelayCommand<PatientResponse>(EditPatientAsync);
            DeletePatientCommand = new AsyncRelayCommand<PatientResponse>(DeletePatientAsync);
            SavePatientCommand = new AsyncRelayCommand(SavePatientAsync);
            CancelCommand = new RelayCommand(CancelEdit);
            GenerateUHIDCommand = new AsyncRelayCommand(GenerateUHIDAsync);

            LoadPatientsAsync();
        }

        public ObservableCollection<PatientResponse> Patients { get; } = new();

        public CreatePatientRequest NewPatient { get; set; } = new();

        public ICommand SearchCommand { get; }
        public ICommand CreatePatientCommand { get; }
        public ICommand EditPatientCommand { get; }
        public ICommand DeletePatientCommand { get; }
        public ICommand SavePatientCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand GenerateUHIDCommand { get; }

        private async Task LoadPatientsAsync()
        {
            IsBusy = true;
            BusyMessage = "Loading patients...";

            try
            {
                // TODO: Implement patient loading from service
                Patients.Clear();
                // TODO: Load from service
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
            BusyMessage = "Searching patients...";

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

        private async Task CreatePatientAsync()
        {
            if (NewPatient == null) return;

            IsBusy = true;
            BusyMessage = "Creating patient...";

            try
            {
                // TODO: Validate and create patient
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Patient created successfully");
                NewPatient = new();
                await LoadPatientsAsync();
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

        private void EditPatientAsync(PatientResponse patient)
        {
            if (patient == null) return;
            IsEditing = true;
            // TODO: Load patient data for editing
        }

        private async Task DeletePatientAsync(PatientResponse patient)
        {
            if (patient == null) return;

            var result = await App.Current.Services.GetRequiredService<IDialogService>().ShowConfirmationAsync(
                "Delete Patient", $"Are you sure you want to delete patient {patient.FullName}?");

            if (result)
            {
                IsBusy = true;
                try
                {
                    // TODO: Delete patient
                    await LoadPatientsAsync();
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

        private async Task SavePatientAsync()
        {
            IsBusy = true;
            try
            {
                // TODO: Save patient
                IsEditing = false;
                await LoadPatientsAsync();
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

        private async Task GenerateUHIDAsync()
        {
            // TODO: Generate UHID
            await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                "UHID Generated", "UHID generated successfully");
        }
    }
}
