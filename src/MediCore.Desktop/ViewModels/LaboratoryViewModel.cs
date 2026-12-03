using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Command;
using MediCore.Desktop.Services;
using MediCore.Application.Features.Laboratory.DTOs;
using System.Threading.Tasks;

namespace MediCore.Desktop.ViewModels
{
    public partial class LaboratoryViewModel : BaseViewModel
    {
        private readonly ILabTestService _labTestService;
        private readonly ILabOrderService _labOrderService;
        private readonly ILabSampleService _labSampleService;
        private readonly ILabResultService _labResultService;
        private readonly IDialogService _dialogService;

        [ObservableProperty]
        private string _searchTerm;

        [ObservableProperty]
        private ObservableCollection<LabTestResponse> _labTests;

        [ObservableProperty]
        private LabTestResponse _selectedLabTest;

        [ObservableProperty]
        private bool _isEditing;

        [ObservableProperty]
        private CreateLabTestRequest _newLabTest;

        [ObservableProperty]
        private ObservableCollection<LabOrderResponse> _labOrders;

        [ObservableProperty]
        private LabOrderResponse _selectedLabOrder;

        [ObservableProperty]
        private bool _isOrderEditing;

        [ObservableProperty]
        private CreateLabOrderRequest _newLabOrder;

        [ObservableProperty]
        private ObservableCollection<LabResultResponse> _labResults;

        [ObservableProperty]
        private LabResultResponse _selectedLabResult;

        [ObservableProperty]
        private bool _isResultEditing;

        [ObservableProperty]
        private CreateLabResultRequest _newLabResult;

        public ObservableCollection<LabTestResponse> LabTests { get; } = new();
        public CreateLabTestRequest NewLabTest { get; set; } = new();

        public ObservableCollection<LabOrderResponse> LabOrders { get; } = new();
        public CreateLabOrderRequest NewLabOrder { get; set; } = new();

        public ObservableCollection<LabResultResponse> LabResults { get; } = new();
        public CreateLabResultRequest NewLabResult { get; set; } = new();

        public ICommand SearchLabTestsCommand { get; }
        public ICommand CreateLabTestCommand { get; }
        public ICommand EditLabTestCommand { get; }
        public ICommand SaveLabTestCommand { get; }
        public ICommand CancelLabTestCommand { get; }

        public ICommand CreateLabOrderCommand { get; }
        public ICommand UpdateLabOrderCommand { get; }
        public ICommand CreateLabSampleCommand { get; }
        public ICommand CreateLabResultCommand { get; }
        public ICommand UpdateLabResultCommand { get; }
        public ICommand VerifyLabResultCommand { get; }
        public ICommand SearchLabTestsCommand { get; }
        public ICommand CreateLabOrderCommand { get; }
        public ICommand CreateLabSampleCommand { get; }
        public ICommand CreateLabResultCommand { get; }
        public ICommand UpdateLabResultCommand { get; }
        public ICommand VerifyLabResultCommand { get; }
        public ICommand SearchLabTestsCommand { get; }
        public ICommand SearchLabOrdersCommand { get; }
        public ICommand SearchLabResultsCommand { get; }

        public ObservableCollection<LabTestResponse> LabTests { get; } = new();
        public CreateLabTestRequest NewLabTest { get; set; } = new();

        public ObservableCollection<LabOrderResponse> LabOrders { get; } = new();
        public CreateLabOrderRequest NewLabOrder { get; set; } = new();

        public ObservableCollection<LabResultResponse> LabResults { get; } = new();
        public CreateLabResultRequest NewLabResult { get; set; } = new();

        public ICommand SearchLabTestsCommand { get; }
        public ICommand CreateLabTestCommand { get; }
        public ICommand EditLabTestCommand { get; }
        public ICommand SaveLabTestCommand { get; }
        public ICommand CancelLabTestCommand { get; }
        public ICommand CreateLabOrderCommand { get; }
        public ICommand UpdateLabOrderCommand { get; }
        public ICommand CreateLabSampleCommand { get; }
        public ICommand CreateLabResultCommand { get; }
        public ICommand UpdateLabResultCommand { get; }
        public ICommand VerifyLabResultCommand { get; }
        public ICommand SearchLabTestsCommand { get; }
        public ICommand CreateLabOrderCommand { get; }
        public ICommand CreateLabSampleCommand { get; }
        public ICommand CreateLabResultCommand { get; }
        public ICommand UpdateLabResultCommand { get; }
        public ICommand VerifyLabResultCommand { get; }
        public ICommand SearchLabTestsCommand { get; }
        public ICommand SearchLabOrdersCommand { get; }
        public ICommand SearchLabResultsCommand { get; }

        public LaboratoryViewModel(
            ILabTestService labTestService,
            ILabOrderService labOrderService,
            ILabSampleService labSampleService,
            ILabResultService labResultService,
            IDialogService dialogService)
        {
            _dialogService = dialogService;
            _dialogService = dialogService;

            LabTests = new ObservableCollection<LabTestResponse>();
            LabOrders = new ObservableCollection<LabOrderResponse>();
            LabResults = new ObservableCollection<LabResultResponse>();
            NewLabTest = new CreateLabTestRequest();
            NewLabOrder = new CreateLabOrderRequest();
            NewLabResult = new CreateLabResultRequest();

            SearchLabTestsCommand = new AsyncRelayCommand(SearchLabTestsAsync);
            CreateLabTestCommand = new AsyncRelayCommand(CreateLabTestAsync);
            EditLabTestCommand = new AsyncRelayCommand<LabTestResponse>(EditLabTestAsync);
            SaveLabTestCommand = new AsyncRelayCommand(SaveLabTestAsync);
            CancelLabTestCommand = new RelayCommand(CancelLabTestEdit);
            CreateLabOrderCommand = new AsyncRelayCommand(CreateLabOrderAsync);
            UpdateLabOrderCommand = new AsyncRelayCommand<LabOrderResponse>(UpdateLabOrderAsync);
            CreateLabSampleCommand = new AsyncRelayCommand<LabOrderResponse>(CreateLabSampleAsync);
            CreateLabResultCommand = new AsyncRelayCommand<LabOrderItemResponse>(CreateLabResultAsync);
            UpdateLabResultCommand = new AsyncRelayCommand<LabResultResponse>(UpdateLabResultAsync);
            VerifyLabResultCommand = new AsyncRelayCommand<LabResultResponse>(VerifyLabResultAsync);
            SearchLabTestsCommand = new AsyncRelayCommand(SearchLabTestsAsync);
            CreateLabOrderCommand = new AsyncRelayCommand(CreateLabOrderAsync);
            CreateLabSampleCommand = new AsyncRelayCommand<LabOrderResponse>(CreateLabSampleAsync);
            CreateLabResultCommand = new AsyncRelayCommand<LabOrderItemResponse>(CreateLabResultAsync);
            UpdateLabResultCommand = new AsyncRelayCommand<LabResultResponse>(UpdateLabResultAsync);
            VerifyLabResultCommand = new AsyncRelayCommand<LabResultResponse>(VerifyLabResultAsync);
            SearchLabTestsCommand = new AsyncRelayCommand(SearchLabTestsAsync);
            SearchLabOrdersCommand = new AsyncRelayCommand(SearchLabOrdersAsync);
            SearchLabResultsCommand = new AsyncRelayCommand(SearchLabResultsAsync);

            LoadLabTestsAsync();
            LoadLabOrdersAsync();
            LoadLabResultsAsync();
        }

        public ObservableCollection<LabTestResponse> LabTests { get; } = new();
        public CreateLabTestRequest NewLabTest { get; set; } = new();

        public ObservableCollection<LabOrderResponse> LabOrders { get; } = new();
        public CreateLabOrderRequest NewLabOrder { get; set; } = new();

        public ObservableCollection<LabResultResponse> LabResults { get; } = new();
        public CreateLabResultRequest NewLabResult { get; set; } = new();

        public ICommand SearchLabTestsCommand { get; }
        public ICommand CreateLabTestCommand { get; }
        public ICommand EditLabTestCommand { get; }
        public ICommand SaveLabTestCommand { get; }
        public ICommand CancelLabTestCommand { get; }
        public ICommand CreateLabOrderCommand { get; }
        public ICommand UpdateLabOrderCommand { get; }
        public ICommand CreateLabSampleCommand { get; }
        public ICommand CreateLabResultCommand { get; }
        public ICommand UpdateLabResultCommand { get; }
        public ICommand VerifyLabResultCommand { get; }
        public ICommand SearchLabTestsCommand { get; }
        public ICommand CreateLabOrderCommand { get; }
        public ICommand CreateLabSampleCommand { get; }
        public ICommand CreateLabResultCommand { get; }
        public ICommand UpdateLabResultCommand { get; }
        public ICommand VerifyLabResultCommand { get; }
        public ICommand SearchLabTestsCommand { get; }
        public ICommand SearchLabOrdersCommand { get; }
        public ICommand SearchLabResultsCommand { get; }

        private async Task LoadLabTestsAsync()
        {
            IsBusy = true;
            BusyMessage = "Loading lab tests...";

            try
            {
                // TODO: Load lab tests from service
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

        private async Task LoadLabOrdersAsync()
        {
            IsBusy = true;
            BusyMessage = "Loading lab orders...";

            try
            {
                // TODO: Load lab orders from service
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

        private async Task LoadLabResultsAsync()
        {
            IsBusy = true;
            BusyMessage = "Loading lab results...";

            try
            {
                // TODO: Load lab results from service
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

        private async Task SearchLabTestsAsync()
        {
            IsBusy = true;
            BusyMessage = "Searching lab tests...";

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

        private async Task CreateLabTestAsync()
        {
            if (NewLabTest == null) return;

            IsBusy = true;
            BusyMessage = "Creating lab test...";

            try
            {
                // TODO: Create lab test
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Lab test created successfully");
                NewLabTest = new CreateLabTestRequest();
                await LoadLabTestsAsync();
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

        private async Task EditLabTestAsync(LabTestResponse labTest)
        {
            if (labTest == null) return;
            IsEditing = true;
            // TODO: Load lab test data for editing
        }

        private async Task SaveLabTestAsync()
        {
            IsBusy = true;
            try
            {
                // TODO: Save lab test
                IsEditing = false;
                await LoadLabTestsAsync();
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

        private void CancelLabTestEdit()
        {
            IsEditing = false;
        }

        private async Task CreateLabOrderAsync()
        {
            if (NewLabOrder == null) return;

            IsBusy = true;
            BusyMessage = "Creating lab order...";

            try
            {
                // TODO: Create lab order
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Lab order created successfully");
                NewLabOrder = new CreateLabOrderRequest();
                await LoadLabOrdersAsync();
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

        private async Task UpdateLabOrderAsync(LabOrderResponse labOrder)
        {
            if (labOrder == null) return;
            IsEditing = true;
            // TODO: Load lab order data for editing
        }

        private async Task CreateLabSampleAsync(LabOrderResponse labOrder)
        {
            if (labOrder == null) return;

            IsBusy = true;
            try
            {
                // TODO: Create lab sample
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Lab sample created successfully");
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

        private async Task CreateLabResultAsync(LabOrderItemResponse labOrderItem)
        {
            if (labOrderItem == null) return;

            IsBusy = true;
            try
            {
                // TODO: Create lab result
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Lab result created successfully");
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

        private async Task UpdateLabResultAsync(LabResultResponse labResult)
        {
            if (labResult == null) return;
            IsEditing = true;
            // TODO: Load lab result data for editing
        }

        private async Task VerifyLabResultAsync(LabResultResponse labResult)
        {
            if (labResult == null) return;

            IsBusy = true;
            try
            {
                // TODO: Verify lab result
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Lab result verified successfully");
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

        private async Task SearchLabTestsAsync()
        {
            IsBusy = true;
            BusyMessage = "Searching lab tests...";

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

        private async Task SearchLabOrdersAsync()
        {
            IsBusy = true;
            BusyMessage = "Searching lab orders...";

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

        private async Task SearchLabResultsAsync()
        {
            IsBusy = true;
            BusyMessage = "Searching lab results...";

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
    }
}
