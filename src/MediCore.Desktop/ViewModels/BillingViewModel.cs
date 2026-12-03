using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Command;
using MediCore.Desktop.Services;
using MediCore.Application.Features.Billing.DTOs;
using System.Threading.Tasks;

namespace MediCore.Desktop.ViewModels
{
    public partial class BillingViewModel : BaseViewModel
    {
        private readonly IInvoiceService _invoiceService;
        private readonly IPaymentService _paymentService;
        private readonly IDialogService _dialogService;

        [ObservableProperty]
        private string _searchTerm;

        [ObservableProperty]
        private ObservableCollection<InvoiceResponse> _invoices;

        [ObservableProperty]
        private InvoiceResponse _selectedInvoice;

        [ObservableProperty]
        private bool _isEditing;

        [ObservableProperty]
        private CreateInvoiceRequest _newInvoice;

        public ObservableCollection<InvoiceResponse> Invoices { get; } = new();
        public CreateInvoiceRequest NewInvoice { get; set; } = new();

        public ICommand SearchCommand { get; }
        public ICommand CreateInvoiceCommand { get; }
        public ICommand EditInvoiceCommand { get; }
        public ICommand CancelInvoiceCommand { get; }
        public ICommand SaveInvoiceCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand CreatePaymentCommand { get; }
        public ICommand GenerateInvoiceNumberCommand { get; }

        public BillingViewModel(
            IInvoiceService invoiceService,
            IPaymentService paymentService,
            IDialogService dialogService)
        {
            _dialogService = dialogService;
            _dialogService = dialogService;

            Invoices = new ObservableCollection<InvoiceResponse>();
            NewInvoice = new CreateInvoiceRequest();

            SearchCommand = new AsyncRelayCommand(SearchAsync);
            CreateInvoiceCommand = new AsyncRelayCommand(CreateInvoiceAsync);
            EditInvoiceCommand = new AsyncRelayCommand<InvoiceResponse>(EditInvoiceAsync);
            CancelInvoiceCommand = new AsyncRelayCommand<InvoiceResponse>(CancelInvoiceAsync);
            SaveInvoiceCommand = new AsyncRelayCommand(SaveInvoiceAsync);
            CancelCommand = new RelayCommand(CancelEdit);
            CreatePaymentCommand = new AsyncRelayCommand<InvoiceResponse>(CreatePaymentAsync);
            GenerateInvoiceNumberCommand = new AsyncRelayCommand(GenerateInvoiceNumberAsync);

            LoadInvoicesAsync();
        }

        public ObservableCollection<InvoiceResponse> Invoices { get; } = new();
        public CreateInvoiceRequest NewInvoice { get; set; } = new();

        public ICommand SearchCommand { get; }
        public ICommand CreateInvoiceCommand { get; }
        public ICommand EditInvoiceCommand { get; }
        public ICommand CancelInvoiceCommand { get; }
        public ICommand SaveInvoiceCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand CreatePaymentCommand { get; }
        public ICommand GenerateInvoiceNumberCommand { get; }

        private async Task LoadInvoicesAsync()
        {
            IsBusy = true;
            BusyMessage = "Loading invoices...";

            try
            {
                // TODO: Load invoices from service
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
            BusyMessage = "Searching invoices...";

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

        private async Task CreateInvoiceAsync()
        {
            if (NewInvoice == null) return;

            IsBusy = true;
            BusyMessage = "Creating invoice...";

            try
            {
                // TODO: Create invoice
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Invoice created successfully");
                NewInvoice = new CreateInvoiceRequest();
                await LoadInvoicesAsync();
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

        private async Task EditInvoiceAsync(InvoiceResponse invoice)
        {
            if (invoice == null) return;
            IsEditing = true;
            // TODO: Load invoice data for editing
        }

        private async Task CancelInvoiceAsync(InvoiceResponse invoice)
        {
            if (invoice == null) return;

            var result = await App.Current.Services.GetRequiredService<IDialogService>().ShowConfirmationAsync(
                "Cancel Invoice", $"Are you sure you want to cancel invoice {invoice.InvoiceNumber}?");

            if (result)
            {
                IsBusy = true;
                try
                {
                    // TODO: Cancel invoice
                    await LoadInvoicesAsync();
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

        private async Task SaveInvoiceAsync()
        {
            IsBusy = true;
            try
            {
                // TODO: Save invoice
                IsEditing = false;
                await LoadInvoicesAsync();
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

        private async Task CreatePaymentAsync(InvoiceResponse invoice)
        {
            if (invoice == null) return;

            IsBusy = true;
            try
            {
                // TODO: Create payment
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Payment recorded successfully");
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

        private async Task GenerateInvoiceNumberAsync()
        {
            IsBusy = true;
            try
            {
                // TODO: Generate invoice number
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Invoice number generated");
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
