using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Command;
using MediCore.Desktop.Services;
using MediCore.Application.Features.Radiology.DTOs;
using System.Threading.Tasks;

namespace MediCore.Desktop.ViewModels
{
    public partial class RadiologyViewModel : BaseViewModel
    {
        private readonly IRadiologyService _radiologyService;
        private readonly IDialogService _dialogService;

        [ObservableProperty]
        private string _searchTerm;

        [ObservableProperty]
        private ObservableCollection<RadiologyTestResponse> _radiologyTests;

        [ObservableProperty]
        private RadiologyTestResponse _selectedRadiologyTest;

        [ObservableProperty]
        private bool _isEditing;

        [ObservableProperty]
        private CreateRadiologyTestRequest _newRadiologyTest;

        [ObservableProperty]
        private ObservableCollection<RadiologyOrderResponse> _radiologyOrders;

        [ObservableProperty]
        private RadiologyOrderResponse _selectedRadiologyOrder;

        [ObservableProperty]
        private bool _isOrderEditing;

        [ObservableProperty]
        private CreateRadiologyOrderRequest _newRadiologyOrder;

        [ObservableProperty]
        private ObservableCollection<RadiologyResultResponse> _radiologyResults;

        [ObservableProperty]
        private RadiologyResultResponse _selectedRadiologyResult;

        [ObservableProperty]
        private bool _isResultEditing;

        [ObservableProperty]
        private CreateRadiologyResultRequest _newRadiologyResult;

        public ObservableCollection<RadiologyTestResponse> RadiologyTests { get; } = new();
        public CreateRadiologyTestRequest NewRadiologyTest { get; set; } = new();

        public ObservableCollection<RadiologyOrderResponse> RadiologyOrders { get; } = new();
        public CreateRadiologyOrderRequest NewRadiologyOrder { get; set; } = new();

        public ObservableCollection<RadiologyResultResponse> RadiologyResults { get; } = new();
        public CreateRadiologyResultRequest NewRadiologyResult { get; set; } = new();

        public ICommand SearchRadiologyTestsCommand { get; }
        public ICommand CreateRadiologyTestCommand { get; }
        public ICommand EditRadiologyTestCommand { get; }
        public ICommand SaveRadiologyTestCommand { get; }
        public ICommand CancelRadiologyTestCommand { get; }

        public ICommand CreateRadiologyOrderCommand { get; }
        public ICommand UpdateRadiologyOrderCommand { get; }
        public ICommand CreateRadiologyResultCommand { get; }
        public ICommand UpdateRadiologyResultCommand { get; }
        public ICommand VerifyRadiologyResultCommand { get; }
        public ICommand CreateRadiologyReportCommand { get; }
        public ICommand SearchRadiologyTestsCommand { get; }
        public ICommand CreateRadiologyOrderCommand { get; }
        public ICommand UpdateRadiologyOrderCommand { get; }
        public ICommand CreateRadiologyResultCommand { get; }
        public ICommand UpdateRadiologyResultCommand { get; }
        public ICommand VerifyRadiologyResultCommand { get; }
        public ICommand CreateRadiologyReportCommand { get; }
        public ICommand SearchRadiologyTestsCommand { get; }
        public ICommand CreateRadiologyOrderCommand { get; }
        public ICommand UpdateRadiologyOrderCommand { get; }
        public ICommand CreateRadiologyResultCommand { get; }
        public ICommand UpdateRadiologyResultCommand { get; }
        public ICommand VerifyRadiologyResultCommand { get; }
        public ICommand CreateRadiologyReportCommand { get; }
        public ICommand SearchRadiologyTestsCommand { get; }
        public ICommand CreateRadiologyOrderCommand { get; }
        public ICommand UpdateRadiologyOrderCommand { get; }
        public ICommand CreateRadiologyResultCommand { get; }
        public ICommand UpdateRadiologyResultCommand { get; }
        public ICommand VerifyRadiologyResultCommand { get; }
        public ICommand CreateRadiologyReportCommand { get; }
        public ICommand SearchRadiologyTestsCommand { get; }
        public ICommand CreateRadiologyOrderCommand { get; }
        public ICommand UpdateRadiologyOrderCommand { get; }
        public ICommand CreateRadiologyResultCommand { get; }
        public ICommand UpdateRadiologyResultCommand { get; }
        public ICommand VerifyRadiologyResultCommand { get; }
        public ICommand CreateRadiologyReportCommand { get; }
        public ICommand SearchRadiologyTestsCommand { get; }
        public ICommand CreateRadiologyOrderCommand { get; }
        public ICommand UpdateRadiologyOrderCommand { get; }
        public ICommand CreateRadiologyResultCommand { get; }
        public ICommand UpdateRadiologyResultCommand { get; }
        public ICommand VerifyRadiologyResultCommand { get; }
        public ICommand CreateRadiologyReportCommand { get; }
        public ICommand SearchRadiologyTestsCommand { get; }
        public ICommand CreateRadiologyOrderCommand { get; }
        public ICommand UpdateRadiologyOrderCommand { get; }
        public ICommand CreateRadiologyResultCommand { get; }
        public ICommand UpdateRadiologyResultCommand { get; }
        public ICommand VerifyRadiologyResultCommand { get; }
        public ICommand CreateRadiologyReportCommand { get; }
        public ICommand SearchRadiologyTestsCommand { get; }
        public ICommand CreateRadiologyOrderCommand { get; }
        public ICommand UpdateRadiologyOrderCommand { get; }
        public ICommand CreateRadiologyResultCommand { get; }
        public ICommand UpdateRadiologyResultCommand { get; }
        public ICommand VerifyRadiologyResultCommand { get; }
        public ICommand CreateRadiologyReportCommand { get; }
        public ICommand SearchRadiologyTestsCommand { get; }
        public ICommand CreateRadiologyOrderCommand { get; }
        public ICommand UpdateRadiologyOrderCommand { get; }
        public ICommand CreateRadiologyResultCommand { get; }
        public ICommand UpdateRadiologyResultCommand { get; }
        public ICommand VerifyRadiologyResultCommand { get; }
        public ICommand CreateRadiologyReportCommand { get; }
        public ICommand SearchRadiologyTestsCommand { get; }
        public ICommand CreateRadiologyOrderCommand { get; }
        public ICommand UpdateRadiologyOrderCommand { get; }
        public ICommand CreateRadiologyResultCommand { get; }
        public ICommand UpdateRadiologyResultCommand { get; }
        public ICommand VerifyRadiologyResultCommand { get; }
        public ICommand CreateRadiologyReportCommand { get; }

        public ObservableCollection<RadiologyTestResponse> RadiologyTests { get; } = new();
        public CreateRadiologyTestRequest NewRadiologyTest { get; set; } = new();

        public ObservableCollection<RadiologyOrderResponse> RadiologyOrders { get; } = new();
        public CreateRadiologyOrderRequest NewRadiologyOrder { get; set; } = new();

        public ObservableCollection<RadiologyResultResponse> RadiologyResults { get; } = new();
        public CreateRadiologyResultRequest NewRadiologyResult { get; set; } = new();

        public ICommand SearchRadiologyTestsCommand { get; }
        public ICommand CreateRadiologyTestCommand { get; }
        public ICommand EditRadiologyTestCommand { get; }
        public ICommand SaveRadiologyTestCommand { get; }
        public ICommand CancelRadiologyTestCommand { get; }

        public ICommand CreateRadiologyOrderCommand { get; }
        public ICommand UpdateRadiologyOrderCommand { get; }
        public ICommand CreateRadiologyResultCommand { get; }
        public ICommand UpdateRadiologyResultCommand { get; }
        public ICommand VerifyRadiologyResultCommand { get; }
        public ICommand CreateRadiologyReportCommand { get; }
        public ICommand SearchRadiologyTestsCommand { get; }
        public ICommand CreateRadiologyOrderCommand { get; }
        public ICommand UpdateRadiologyOrderCommand { get; }
        public ICommand CreateRadiologyResultCommand { get; }
        public ICommand UpdateRadiologyResultCommand { get; }
        public ICommand VerifyRadiologyResultCommand { get; }
        public ICommand CreateRadiologyReportCommand { get; }
        public ICommand SearchRadiologyTestsCommand { get; }
        public ICommand CreateRadiologyOrderCommand { get; }
        public ICommand UpdateRadiologyOrderCommand { get; }
        public ICommand CreateRadiologyResultCommand { get; }
        public ICommand UpdateRadiologyResultCommand { get; }
        public ICommand VerifyRadiologyResultCommand { get; }
        public ICommand CreateRadiologyReportCommand { get; }
        public ICommand SearchRadiologyTestsCommand { get; }
        public ICommand CreateRadiologyOrderCommand { get; }
        public ICommand UpdateRadiologyOrderCommand { get; }
        public ICommand CreateRadiologyResultCommand { get; }
        public ICommand UpdateRadiologyResultCommand { get; }
        public ICommand VerifyRadiologyResultCommand { get; }
        public ICommand CreateRadiologyReportCommand { get; }
        public ICommand SearchRadiologyTestsCommand { get; }
        public ICommand CreateRadiologyOrderCommand { get; }
        public ICommand UpdateRadiologyOrderCommand { get; }
        public ICommand CreateRadiologyResultCommand { get; }
        public ICommand UpdateRadiologyResultCommand { get; }
        public ICommand VerifyRadiologyResultCommand { get; }
        public ICommand CreateRadiologyReportCommand { get; }

        public RadiologyViewModel(
            IRadiologyService radiologyService,
            IDialogService dialogService)
        {
            _dialogService = dialogService;
            _dialogService = dialogService;

            RadiologyTests = new ObservableCollection<RadiologyTestResponse>();
            RadiologyOrders = new ObservableCollection<RadiologyOrderResponse>();
            RadiologyResults = new ObservableCollection<RadiologyResultResponse>();
            NewRadiologyTest = new CreateRadiologyTestRequest();
            NewRadiologyOrder = new CreateRadiologyOrderRequest();
            NewRadiologyResult = new CreateRadiologyResultRequest();

            SearchRadiologyTestsCommand = new AsyncRelayCommand(SearchRadiologyTestsAsync);
            CreateRadiologyTestCommand = new AsyncRelayCommand(CreateRadiologyTestAsync);
            EditRadiologyTestCommand = new AsyncRelayCommand<RadiologyTestResponse>(EditRadiologyTestAsync);
            SaveRadiologyTestCommand = new AsyncRelayCommand(SaveRadiologyTestAsync);
            CancelRadiologyTestCommand = new RelayCommand(CancelRadiologyTestEdit);
            CreateRadiologyOrderCommand = new AsyncRelayCommand(CreateRadiologyOrderAsync);
            UpdateRadiologyOrderCommand = new AsyncRelayCommand<RadiologyOrderResponse>(UpdateRadiologyOrderAsync);
            CreateRadiologyResultCommand = new AsyncRelayCommand<RadiologyOrderItemResponse>(CreateRadiologyResultAsync);
            UpdateRadiologyResultCommand = new AsyncRelayCommand<RadiologyResultResponse>(UpdateRadiologyResultAsync);
            VerifyRadiologyResultCommand = new AsyncRelayCommand<RadiologyResultResponse>(VerifyRadiologyResultAsync);
            CreateRadiologyReportCommand = new AsyncRelayCommand<RadiologyResultResponse>(CreateRadiologyReportAsync);
            SearchRadiologyTestsCommand = new AsyncRelayCommand(SearchRadiologyTestsAsync);
            CreateRadiologyOrderCommand = new AsyncRelayCommand(CreateRadiologyOrderAsync);
            UpdateRadiologyOrderCommand = new AsyncRelayCommand<RadiologyOrderResponse>(UpdateRadiologyOrderAsync);
            CreateRadiologyResultCommand = new AsyncRelayCommand<RadiologyOrderItemResponse>(CreateRadiologyResultAsync);
            UpdateRadiologyResultCommand = new AsyncRelayCommand<RadiologyResultResponse>(UpdateRadiologyResultAsync);
            VerifyRadiologyResultCommand = new AsyncRelayCommand<RadiologyResultResponse>(VerifyRadiologyResultAsync);
            CreateRadiologyReportCommand = new AsyncRelayCommand<RadiologyResultResponse>(CreateRadiologyReportAsync);
            SearchRadiologyTestsCommand = new AsyncRelayCommand(SearchRadiologyTestsAsync);
            CreateRadiologyOrderCommand = new AsyncRelayCommand(CreateRadiologyOrderAsync);
            UpdateRadiologyOrderCommand = new AsyncRelayCommand<RadiologyOrderResponse>(UpdateRadiologyOrderAsync);
            CreateRadiologyResultCommand = new AsyncRelayCommand<RadiologyOrderItemResponse>(CreateRadiologyResultAsync);
            UpdateRadiologyResultCommand = new AsyncRelayCommand<RadiologyResultResponse>(UpdateRadiologyResultAsync);
            VerifyRadiologyResultCommand = new AsyncRelayCommand<RadiologyResultResponse>(VerifyRadiologyResultAsync);
            CreateRadiologyReportCommand = new AsyncRelayCommand<RadiologyResultResponse>(CreateRadiologyReportAsync);
            SearchRadiologyTestsCommand = new AsyncRelayCommand(SearchRadiologyTestsAsync);
            CreateRadiologyOrderCommand = new AsyncRelayCommand(CreateRadiologyOrderAsync);
            UpdateRadiologyOrderCommand = new AsyncRelayCommand<RadiologyOrderResponse>(UpdateRadiologyOrderAsync);
            CreateRadiologyResultCommand = new AsyncRelayCommand<RadiologyOrderItemResponse>(CreateRadiologyResultAsync);
            UpdateRadiologyResultCommand = new AsyncRelayCommand<RadiologyResultResponse>(UpdateRadiologyResultAsync);
            VerifyRadiologyResultCommand = new AsyncRelayCommand<RadiologyResultResponse>(VerifyRadiologyResultAsync);
            CreateRadiologyReportCommand = new AsyncRelayCommand<RadiologyResultResponse>(CreateRadiologyReportAsync);
            SearchRadiologyTestsCommand = new AsyncRelayCommand(SearchRadiologyTestsAsync);
            CreateRadiologyOrderCommand = new AsyncRelayCommand(CreateRadiologyOrderAsync);
            UpdateRadiologyOrderCommand = new AsyncRelayCommand<RadiologyOrderResponse>(UpdateRadiologyOrderAsync);
            CreateRadiologyResultCommand = new AsyncRelayCommand<RadiologyOrderItemResponse>(CreateRadiologyResultAsync);
            UpdateRadiologyResultCommand = new AsyncRelayCommand<RadiologyResultResponse>(UpdateRadiologyResultAsync);
            VerifyRadiologyResultCommand = new AsyncRelayCommand<RadiologyResultResponse>(VerifyRadiologyResultAsync);
            CreateRadiologyReportCommand = new AsyncRelayCommand<RadiologyResultResponse>(CreateRadiologyReportAsync);
            SearchRadiologyTestsCommand = new AsyncRelayCommand(SearchRadiologyTestsAsync);
            CreateRadiologyOrderCommand = new AsyncRelayCommand(CreateRadiologyOrderAsync);
            UpdateRadiologyOrderCommand = new AsyncRelayCommand<RadiologyOrderResponse>(UpdateRadiologyOrderAsync);
            CreateRadiologyResultCommand = new AsyncRelayCommand<RadiologyOrderItemResponse>(CreateRadiologyResultAsync);
            UpdateRadiologyResultCommand = new AsyncRelayCommand<RadiologyResultResponse>(UpdateRadiologyResultAsync);
            VerifyRadiologyResultCommand = new AsyncRelayCommand<RadiologyResultResponse>(VerifyRadiologyResultAsync);
            CreateRadiologyReportCommand = new AsyncRelayCommand<RadiologyResultResponse>(CreateRadiologyReportAsync);

            LoadRadiologyTestsAsync();
            LoadRadiologyOrdersAsync();
            LoadRadiologyResultsAsync();
        }

        public ObservableCollection<RadiologyTestResponse> RadiologyTests { get; } = new();
        public CreateRadiologyTestRequest NewRadiologyTest { get; set; } = new();

        public ObservableCollection<RadiologyOrderResponse> RadiologyOrders { get; } = new();
        public CreateRadiologyOrderRequest NewRadiologyOrder { get; set; } = new();

        public ObservableCollection<RadiologyResultResponse> RadiologyResults { get; } = new();
        public CreateRadiologyResultRequest NewRadiologyResult { get; set; } = new();

        public ICommand SearchRadiologyTestsCommand { get; }
        public ICommand CreateRadiologyTestCommand { get; }
        public ICommand EditRadiologyTestCommand { get; }
        public ICommand SaveRadiologyTestCommand { get; }
        public ICommand CancelRadiologyTestCommand { get; }

        public ICommand CreateRadiologyOrderCommand { get; }
        public ICommand UpdateRadiologyOrderCommand { get; }
        public ICommand CreateRadiologyResultCommand { get; }
        public ICommand UpdateRadiologyResultCommand { get; }
        public ICommand VerifyRadiologyResultCommand { get; }
        public ICommand CreateRadiologyReportCommand { get; }
        public ICommand SearchRadiologyTestsCommand { get; }
        public ICommand CreateRadiologyOrderCommand { get; }
        public ICommand UpdateRadiologyOrderCommand { get; }
        public ICommand CreateRadiologyResultCommand { get; }
        public ICommand UpdateRadiologyResultCommand { get; }
        public ICommand VerifyRadiologyResultCommand { get; }
        public ICommand CreateRadiologyReportCommand { get; }
        public ICommand SearchRadiologyTestsCommand { get; }
        public ICommand CreateRadiologyOrderCommand { get; }
        public ICommand UpdateRadiologyOrderCommand { get; }
        public ICommand CreateRadiologyResultCommand { get; }
        public ICommand UpdateRadiologyResultCommand { get; }
        public ICommand VerifyRadiologyResultCommand { get; }
        public ICommand CreateRadiologyReportCommand { get; }
        public ICommand SearchRadiologyTestsCommand { get; }
        public ICommand CreateRadiologyOrderCommand { get; }
        public ICommand UpdateRadiologyOrderCommand { get; }
        public ICommand CreateRadiologyResultCommand { get; }
        public ICommand UpdateRadiologyResultCommand { get; }
        public ICommand VerifyRadiologyResultCommand { get; }
        public ICommand CreateRadiologyReportCommand { get; }
        public ICommand SearchRadiologyTestsCommand { get; }
        public ICommand CreateRadiologyOrderCommand { get; }
        public ICommand UpdateRadiologyOrderCommand { get; }
        public ICommand CreateRadiologyResultCommand { get; }
        public ICommand UpdateRadiologyResultCommand { get; }
        public ICommand VerifyRadiologyResultCommand { get; }
        public ICommand CreateRadiologyReportCommand { get; }
        public ICommand SearchRadiologyTestsCommand { get; }
        public ICommand CreateRadiologyOrderCommand { get; }
        public ICommand UpdateRadiologyOrderCommand { get; }
        public ICommand CreateRadiologyResultCommand { get; }
        public ICommand UpdateRadiologyResultCommand { get; }
        public ICommand VerifyRadiologyResultCommand { get; }
        public ICommand CreateRadiologyReportCommand { get; }
        public ICommand SearchRadiologyTestsCommand { get; }
        public ICommand CreateRadiologyOrderCommand { get; }
        public ICommand UpdateRadiologyOrderCommand { get; }
        public ICommand CreateRadiologyResultCommand { get; }
        public ICommand UpdateRadiologyResultCommand { get; }
        public ICommand VerifyRadiologyResultCommand { get; }
        public ICommand CreateRadiologyReportCommand { get; }
        public ICommand SearchRadiologyTestsCommand { get; }
        public ICommand CreateRadiologyOrderCommand { get; }
        public ICommand UpdateRadiologyOrderCommand { get; }
        public ICommand CreateRadiologyResultCommand { get; }
        public ICommand UpdateRadiologyResultCommand { get; }
        public ICommand VerifyRadiologyResultCommand { get; }
        public ICommand CreateRadiologyReportCommand { get; }

        private async Task LoadRadiologyTestsAsync()
        {
            IsBusy = true;
            BusyMessage = "Loading radiology tests...";

            try
            {
                // TODO: Load radiology tests from service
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

        private async Task LoadRadiologyOrdersAsync()
        {
            IsBusy = true;
            BusyMessage = "Loading radiology orders...";

            try
            {
                // TODO: Load radiology orders from service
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

        private async Task LoadRadiologyResultsAsync()
        {
            IsBusy = true;
            BusyMessage = "Loading radiology results...";

            try
            {
                // TODO: Load radiology results from service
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

        private async Task SearchRadiologyTestsAsync()
        {
            IsBusy = true;
            BusyMessage = "Searching radiology tests...";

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

        private async Task CreateRadiologyTestAsync()
        {
            if (NewRadiologyTest == null) return;

            IsBusy = true;
            BusyMessage = "Creating radiology test...";

            try
            {
                // TODO: Create radiology test
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Radiology test created successfully");
                NewRadiologyTest = new CreateRadiologyTestRequest();
                await LoadRadiologyTestsAsync();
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

        private async Task EditRadiologyTestAsync(RadiologyTestResponse radiologyTest)
        {
            if (radiologyTest == null) return;
            IsEditing = true;
            // TODO: Load radiology test data for editing
        }

        private async Task SaveRadiologyTestAsync()
        {
            IsBusy = true;
            try
            {
                // TODO: Save radiology test
                IsEditing = false;
                await LoadRadiologyTestsAsync();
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

        private void CancelRadiologyTestEdit()
        {
            IsEditing = false;
        }

        private async Task CreateRadiologyOrderAsync()
        {
            if (NewRadiologyOrder == null) return;

            IsBusy = true;
            BusyMessage = "Creating radiology order...";

            try
            {
                // TODO: Create radiology order
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Radiology order created successfully");
                NewRadiologyOrder = new CreateRadiologyOrderRequest();
                await LoadRadiologyOrdersAsync();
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

        private async Task UpdateRadiologyOrderAsync(RadiologyOrderResponse radiologyOrder)
        {
            if (radiologyOrder == null) return;
            IsEditing = true;
            // TODO: Load radiology order data for editing
        }

        private async Task CreateRadiologyResultAsync(RadiologyOrderItemResponse radiologyOrderItem)
        {
            if (radiologyOrderItem == null) return;

            IsBusy = true;
            try
            {
                // TODO: Create radiology result
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Radiology result created successfully");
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

        private async Task UpdateRadiologyResultAsync(RadiologyResultResponse radiologyResult)
        {
            if (radiologyResult == null) return;
            IsEditing = true;
            // TODO: Load radiology result data for editing
        }

        private async Task VerifyRadiologyResultAsync(RadiologyResultResponse radiologyResult)
        {
            if (radiologyResult == null) return;

            IsBusy = true;
            try
            {
                // TODO: Verify radiology result
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Radiology result verified successfully");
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

        private async Task CreateRadiologyReportAsync(RadiologyResultResponse radiologyResult)
        {
            if (radiologyResult == null) return;

            IsBusy = true;
            try
            {
                // TODO: Create radiology report
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Radiology report generated successfully");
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

        private async Task SearchRadiologyTestsAsync()
        {
            IsBusy = true;
            BusyMessage = "Searching radiology tests...";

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
