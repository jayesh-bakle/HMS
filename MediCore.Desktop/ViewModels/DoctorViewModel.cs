using System.Collections.ObjectModel;
using System.Windows.Input;
using MediCore.Desktop.Services;

namespace MediCore.Desktop.ViewModels
{
    public class DoctorViewModel : BaseViewModel
    {
        private readonly ApiClient _api = new();
        public ObservableCollection<DoctorDto> Doctors { get; } = new();
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public string Qualification { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string HospitalId { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;

        public ICommand LoadCommand => new RelayCommand(async () => await LoadAsync());
        public ICommand CreateCommand => new RelayCommand(async () => await CreateAsync());

        private async Task LoadAsync()
        {
            var data = await _api.GetAsync<List<DoctorDto>>("api/hr/doctors");
            if (data != null)
            {
                Doctors.Clear();
                foreach (var p in data) Doctors.Add(p);
            }
        }

        private async Task CreateAsync()
        {
            var result = await _api.PostAsync<DoctorDto>("api/hr/doctors", new
            {
                FirstName, LastName, Specialization, Qualification, Email, HospitalId
            });
            if (result != null)
            {
                Doctors.Add(result);
                Message = "Doctor created successfully";
            }
        }
    }

    public class DoctorDto
    {
        public string Id { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public string Qualification { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string HospitalId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
