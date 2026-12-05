using System.Collections.ObjectModel;
using System.Windows.Input;
using MediCore.Desktop.Services;

namespace MediCore.Desktop.ViewModels
{
    public class InvoiceViewModel : BaseViewModel
    {
        private readonly ApiClient _api = new();
        public ObservableCollection<InvoiceDto> Invoices { get; } = new();
        public string PatientId { get; set; } = string.Empty;
        public string InvoiceNumber { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal BalanceAmount { get; set; }
        public string Message { get; set; } = string.Empty;

        public ICommand LoadCommand => new RelayCommand(async () => await LoadAsync());
        public ICommand CreateCommand => new RelayCommand(async () => await CreateAsync());

        private async Task LoadAsync()
        {
            var data = await _api.GetAsync<List<InvoiceDto>>("api/billing/invoices");
            if (data != null)
            {
                Invoices.Clear();
                foreach (var p in data) Invoices.Add(p);
            }
        }

        private async Task CreateAsync()
        {
            var result = await _api.PostAsync<InvoiceDto>("api/billing/invoices", new
            {
                PatientId, InvoiceNumber, TotalAmount, PaidAmount, BalanceAmount
            });
            if (result != null)
            {
                Invoices.Add(result);
                Message = "Invoice created successfully";
            }
        }
    }

    public class InvoiceDto
    {
        public string Id { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal BalanceAmount { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
