using System.Collections.ObjectModel;
using System.Net.Http.Json;
using System.Windows.Input;
using MediCore.Desktop.Services;

namespace MediCore.Desktop.ViewModels
{
    public class PatientViewModel : BaseViewModel
    {
        private readonly ApiClient _api = new();
        public ObservableCollection<PatientDto> Patients { get; } = new();
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string UHID { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;

        public ICommand LoadCommand => new RelayCommand(async () => await LoadAsync());
        public ICommand CreateCommand => new RelayCommand(async () => await CreateAsync());

        private async Task LoadAsync()
        {
            var data = await _api.GetAsync<List<PatientDto>>("api/patients");
            if (data != null)
            {
                Patients.Clear();
                foreach (var p in data) Patients.Add(p);
            }
        }

        private async Task CreateAsync()
        {
            var result = await _api.PostAsync<PatientDto>("api/patients", new
            {
                FirstName, LastName, PhoneNumber, Email, UHID
            });
            if (result != null)
            {
                Patients.Add(result);
                Message = "Patient created successfully";
            }
        }
    }

    public class PatientDto
    {
        public string Id { get; set; } = string.Empty;
        public string UHID { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string MobileNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
