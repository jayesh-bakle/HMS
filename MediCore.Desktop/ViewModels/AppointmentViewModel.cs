using System.Collections.ObjectModel;
using System.Windows.Input;
using MediCore.Desktop.Services;

namespace MediCore.Desktop.ViewModels
{
    public class AppointmentViewModel : BaseViewModel
    {
        private readonly ApiClient _api = new();
        public ObservableCollection<AppointmentDto> Appointments { get; } = new();
        public string PatientId { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string DepartmentId { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; } = DateTime.Now;
        public string Priority { get; set; } = "Normal";
        public string Message { get; set; } = string.Empty;

        public ICommand LoadCommand => new RelayCommand(async () => await LoadAsync());
        public ICommand CreateCommand => new RelayCommand(async () => await CreateAsync());

        private async Task LoadAsync()
        {
            var data = await _api.GetAsync<List<AppointmentDto>>("api/opd/appointments");
            if (data != null)
            {
                Appointments.Clear();
                foreach (var p in data) Appointments.Add(p);
            }
        }

        private async Task CreateAsync()
        {
            var result = await _api.PostAsync<AppointmentDto>("api/opd/appointments", new
            {
                PatientId, DoctorId, DepartmentId, AppointmentDate, Priority
            });
            if (result != null)
            {
                Appointments.Add(result);
                Message = "Appointment created successfully";
            }
        }
    }

    public class AppointmentDto
    {
        public string Id { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string DepartmentId { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
    }
}
