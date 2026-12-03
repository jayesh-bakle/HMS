using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Command;
using MediCore.Desktop.Services;
using MediCore.Application.Features.Clinical.DTOs;
using System.Threading.Tasks;

namespace MediCore.Desktop.ViewModels
{
    public partial class ClinicalViewModel : BaseViewModel
    {
        private readonly IClinicalService _clinicalService;
        private readonly IDialogService _dialogService;

        [ObservableProperty]
        private string _searchTerm;

        [ObservableProperty]
        private ObservableCollection<ClinicalNoteResponse> _clinicalNotes;

        [ObservableProperty]
        private ClinicalNoteResponse _selectedClinicalNote;

        [ObservableProperty]
        private bool _isEditing;

        [ObservableProperty]
        private CreateClinicalNoteRequest _newClinicalNote;

        public ObservableCollection<ClinicalNoteResponse> ClinicalNotes { get; } = new();
        public CreateClinicalNoteRequest NewClinicalNote { get; set; } = new();

        public ICommand SearchCommand { get; }
        public ICommand CreateClinicalNoteCommand { get; }
        public ICommand EditClinicalNoteCommand { get; }
        public ICommand SaveClinicalNoteCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand CreatePrescriptionCommand { get; }
        public ICommand CreateAmendmentCommand { get; }

        public ClinicalViewModel(
            IClinicalService clinicalService,
            IDialogService dialogService)
        {
            _dialogService = dialogService;
            _dialogService = dialogService;

            ClinicalNotes = new ObservableCollection<ClinicalNoteResponse>();
            NewClinicalNote = new CreateClinicalNoteRequest();

            SearchCommand = new AsyncRelayCommand(SearchAsync);
            CreateClinicalNoteCommand = new AsyncRelayCommand(CreateClinicalNoteAsync);
            EditClinicalNoteCommand = new AsyncRelayCommand<ClinicalNoteResponse>(EditClinicalNoteAsync);
            SaveClinicalNoteCommand = new AsyncRelayCommand(SaveClinicalNoteAsync);
            CancelCommand = new RelayCommand(CancelEdit);
            CreatePrescriptionCommand = new AsyncRelayCommand<ClinicalNoteResponse>(CreatePrescriptionAsync);
            CreateAmendmentCommand = new AsyncRelayCommand<ClinicalNoteResponse>(CreateAmendmentAsync);

            LoadClinicalNotesAsync();
        }

        public ObservableCollection<ClinicalNoteResponse> ClinicalNotes { get; } = new();
        public CreateClinicalNoteRequest NewClinicalNote { get; set; } = new();

        public ICommand SearchCommand { get; }
        public ICommand CreateClinicalNoteCommand { get; }
        public ICommand EditClinicalNoteCommand { get; }
        public ICommand SaveClinicalNoteCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand CreatePrescriptionCommand { get; }
        public ICommand CreateAmendmentCommand { get; }

        private async Task LoadClinicalNotesAsync()
        {
            IsBusy = true;
            BusyMessage = "Loading clinical notes...";

            try
            {
                // TODO: Load clinical notes from service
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
            BusyMessage = "Searching clinical notes...";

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

        private async Task CreateClinicalNoteAsync()
        {
            if (NewClinicalNote == null) return;

            IsBusy = true;
            BusyMessage = "Creating clinical note...";

            try
            {
                // TODO: Create clinical note
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Clinical note created successfully");
                NewClinicalNote = new CreateClinicalNoteRequest();
                await LoadClinicalNotesAsync();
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

        private async Task EditClinicalNoteAsync(ClinicalNoteResponse clinicalNote)
        {
            if (clinicalNote == null) return;
            IsEditing = true;
            // TODO: Load clinical note data for editing
        }

        private async Task SaveClinicalNoteAsync()
        {
            IsBusy = true;
            try
            {
                // TODO: Save clinical note
                IsEditing = false;
                await LoadClinicalNotesAsync();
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

        private async Task CreatePrescriptionAsync(ClinicalNoteResponse clinicalNote)
        {
            if (clinicalNote == null) return;

            IsBusy = true;
            try
            {
                // TODO: Create prescription
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Prescription created successfully");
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

        private async Task CreateAmendmentAsync(ClinicalNoteResponse clinicalNote)
        {
            if (clinicalNote == null) return;

            IsBusy = true;
            try
            {
                // TODO: Create amendment
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Amendment created successfully");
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
}
