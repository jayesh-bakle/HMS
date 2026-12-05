using System.Collections.ObjectModel;
using System.Windows.Input;
using MediCore.Desktop.Services;

namespace MediCore.Desktop.ViewModels
{
    public class AdmissionViewModel : BaseViewModel
    {
        private readonly ApiClient _api = new();
        public ObservableCollection<AdmissionDto> Admissions { get; } = new();
        public string PatientId { get; set; } = string.Empty;
        public string WardId { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public DateTime AdmissionDate { get; set; } = DateTime.Now;
        public string AdmissionType { get; set; } = "Emergency";
        public string Message { get; set; } = string.Empty;

        public ICommand LoadCommand => new RelayCommand(async () => await LoadAsync());
        public ICommand CreateCommand => new RelayCommand(async () => await CreateAsync());

        private async Task LoadAsync()
        {
            var data = await _api.GetAsync<List<AdmissionDto>>("api/ipd/admissions");
            if (data != null)
            {
                Admissions.Clear();
                foreach (var p in data) Admissions.Add(p);
            }
        }

        private async Task CreateAsync()
        {
            var result = await _api.PostAsync<AdmissionDto>("api/ipd/admissions", new
            {
                PatientId, WardId, DoctorId, AdmissionDate, AdmissionType
            });
            if (result != null)
            {
                Admissions.Add(result);
                Message = "Admission created successfully";
            }
        }
    }

    public class AdmissionDto
    {
        public string Id { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string WardId { get; set; } = string.Empty;
        public string WardName { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public DateTime AdmissionDate { get; set; }
        public DateTime? DischargeDate { get; set; }
        public string AdmissionType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
