using System.Collections.ObjectModel;
using System.Windows.Input;
using MediCore.Desktop.Services;

namespace MediCore.Desktop.ViewModels
{
    public class ClinicalNoteViewModel : BaseViewModel
    {
        private readonly ApiClient _api = new();
        public ObservableCollection<ClinicalNoteDto> ClinicalNotes { get; } = new();
        public string PatientId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;

        public ICommand LoadCommand => new RelayCommand(async () => await LoadAsync());
        public ICommand CreateCommand => new RelayCommand(async () => await CreateAsync());

        private async Task LoadAsync()
        {
            var data = await _api.GetAsync<List<ClinicalNoteDto>>("api/clinical/notes");
            if (data != null)
            {
                ClinicalNotes.Clear();
                foreach (var p in data) ClinicalNotes.Add(p);
            }
        }

        private async Task CreateAsync()
        {
            var result = await _api.PostAsync<ClinicalNoteDto>("api/clinical/notes", new
            {
                PatientId, Title, Content
            });
            if (result != null)
            {
                ClinicalNotes.Add(result);
                Message = "Clinical note created successfully";
            }
        }
    }

    public class ClinicalNoteDto
    {
        public string Id { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
