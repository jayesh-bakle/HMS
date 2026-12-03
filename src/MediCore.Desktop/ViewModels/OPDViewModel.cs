using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediCore.Desktop.Services;
using MediCore.Application.Features.OPD.DTOs;
using System.Threading.Tasks;

namespace MediCore.Desktop.ViewModels
{
    public partial class OPDViewModel : BaseViewModel
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IDialogService _dialogService;

        [ObservableProperty]
        private string _searchTerm;

        [ObservableProperty]
        private ObservableCollection<AppointmentResponse> _appointments;

        [ObservableProperty]
        private AppointmentResponse _selectedAppointment;

        [ObservableProperty]
        private bool _isEditing;

        [ObservableProperty]
        private CreateAppointmentRequest _newAppointment;

        public ICommand SearchCommand { get; }
        public ICommand CreateAppointmentCommand { get; }
        public ICommand EditAppointmentCommand { get; }
        public ICommand CancelAppointmentCommand { get; }
        public ICommand RescheduleAppointmentCommand { get; }
        public ICommand SaveAppointmentCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand GenerateTokenCommand { get; }
        public ICommand CallNextTokenCommand { get; }
        public ICommand CompleteTokenCommand { get; }
        public ICommand CancelTokenCommand { get; }

        public ObservableCollection<AppointmentResponse> Appointments { get; } = new();

        public CreateAppointmentRequest NewAppointment { get; set; } = new();

        public ICommand SearchCommand { get; }
        public ICommand CreateAppointmentCommand { get; }
        public ICommand EditAppointmentCommand { get; }
        public ICommand CancelAppointmentCommand { get; }
        public ICommand RescheduleAppointmentCommand { get; }
        public ICommand SaveAppointmentCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand GenerateTokenCommand { get; }
        public ICommand CallNextTokenCommand { get; }
        public ICommand CompleteTokenCommand { get; }
        public ICommand CancelTokenCommand { get; }

        public ObservableCollection<AppointmentResponse> Appointments { get; } = new();

        public CreateAppointmentRequest NewAppointment { get; set; } = new();

        public ICommand SearchCommand { get; }
        public ICommand CreateAppointmentCommand { get; }
        public ICommand EditAppointmentCommand { get; }
        public ICommand CancelAppointmentCommand { get; }
        public ICommand RescheduleAppointmentCommand { get; }
        public ICommand SaveAppointmentCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand GenerateTokenCommand { get; }
        public ICommand CallNextTokenCommand { get; }
        public ICommand CompleteTokenCommand { get; }
        public ICommand CancelTokenCommand { get; }

        public OPDViewModel(
            IAppointmentService appointmentService,
            IDialogService dialogService)
        {
            _dialogService = dialogService;
            _dialogService = dialogService;

            Appointments = new ObservableCollection<AppointmentResponse>();
            NewAppointment = new CreateAppointmentRequest();

            SearchCommand = new AsyncRelayCommand(SearchAsync);
            CreateAppointmentCommand = new AsyncRelayCommand(CreateAppointmentAsync);
            EditAppointmentCommand = new AsyncRelayCommand<AppointmentResponse>(EditAppointmentAsync);
            CancelAppointmentCommand = new AsyncRelayCommand<AppointmentResponse>(CancelAppointmentAsync);
            RescheduleAppointmentCommand = new AsyncRelayCommand<AppointmentResponse>(RescheduleAppointmentAsync);
            SaveAppointmentCommand = new AsyncRelayCommand(SaveAppointmentAsync);
            CancelCommand = new RelayCommand(CancelEdit);
            GenerateTokenCommand = new AsyncRelayCommand<AppointmentResponse>(GenerateTokenAsync);
            CallNextTokenCommand = new AsyncRelayCommand<AppointmentResponse>(CallNextTokenAsync);
            CompleteTokenCommand = new AsyncRelayCommand<QueueTokenResponse>(CompleteTokenAsync);
            CancelTokenCommand = new AsyncRelayCommand<QueueTokenResponse>(CancelTokenAsync);

            LoadAppointmentsAsync();
        }

        public ObservableCollection<AppointmentResponse> Appointments { get; } = new();

        public CreateAppointmentRequest NewAppointment { get; set; } = new();

        public ICommand SearchCommand { get; }
        public ICommand CreateAppointmentCommand { get; }
        public ICommand EditAppointmentCommand { get; }
        public ICommand CancelAppointmentCommand { get; }
        public ICommand RescheduleAppointmentCommand { get; }
        public ICommand SaveAppointmentCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand GenerateTokenCommand { get; }
        public ICommand CallNextTokenCommand { get; }
        public ICommand CompleteTokenCommand { get; }
        public ICommand CancelTokenCommand { get; }

        private async Task LoadAppointmentsAsync()
        {
            IsBusy = true;
            BusyMessage = "Loading appointments...";

            try
            {
                // TODO: Load appointments from service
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
            BusyMessage = "Searching appointments...";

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

        private async Task CreateAppointmentAsync()
        {
            if (NewAppointment == null) return;

            IsBusy = true;
            BusyMessage = "Creating appointment...";

            try
            {
                // TODO: Create appointment
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Appointment created successfully");
                NewAppointment = new CreateAppointmentRequest();
                await LoadAppointmentsAsync();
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

        private async Task EditAppointmentAsync(AppointmentResponse appointment)
        {
            if (appointment == null) return;
            IsEditing = true;
            // TODO: Load appointment data for editing
        }

        private async Task CancelAppointmentAsync(AppointmentResponse appointment)
        {
            if (appointment == null) return;

            var result = await App.Current.Services.GetRequiredService<IDialogService>().ShowConfirmationAsync(
                "Cancel Appointment", $"Are you sure you want to cancel appointment {appointment.Id}?");

            if (result)
            {
                IsBusy = true;
                try
                {
                    // TODO: Cancel appointment
                    await LoadAppointmentsAsync();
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

        private async Task RescheduleAppointmentAsync(AppointmentResponse appointment)
        {
            if (appointment == null) return;
            IsEditing = true;
            // TODO: Load appointment data for rescheduling
        }

        private async Task SaveAppointmentAsync()
        {
            IsBusy = true;
            try
            {
                // TODO: Save appointment
                IsEditing = false;
                await LoadAppointmentsAsync();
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

        private async Task GenerateTokenAsync(AppointmentResponse appointment)
        {
            if (appointment == null) return;

            IsBusy = true;
            try
            {
                // TODO: Generate token
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Token Generated", "Token generated successfully");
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

        private async Task CallNextTokenAsync(AppointmentResponse appointment)
        {
            // TODO: Implement call next token
        }

        private async Task CompleteTokenAsync(QueueTokenResponse token)
        {
            // TODO: Implement complete token
        }

        private async Task CancelTokenAsync(QueueTokenResponse token)
        {
            // TODO: Implement cancel token
        }
    }
}
