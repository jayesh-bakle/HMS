using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Command;
using MediCore.Desktop.Services;
using MediCore.Application.Features.Inventory.DTOs;
using System.Threading.Tasks;

namespace MediCore.Desktop.ViewModels
{
    public partial class InventoryViewModel : BaseViewModel
    {
        private readonly IProductService _productService;
        private readonly IPurchaseOrderService _purchaseOrderService;
        private readonly IVendorService _vendorService;
        private readonly IStockService _stockService;
        private readonly IDialogService _dialogService;

        [ObservableProperty]
        private string _searchTerm;

        [ObservableProperty]
        private ObservableCollection<ProductResponse> _products;

        [ObservableProperty]
        private ProductResponse _selectedProduct;

        [ObservableProperty]
        private bool _isEditing;

        [ObservableProperty]
        private CreateProductRequest _newProduct;

        [ObservableProperty]
        private ObservableCollection<PurchaseOrderResponse> _purchaseOrders;

        [ObservableProperty]
        private PurchaseOrderResponse _selectedPurchaseOrder;

        [ObservableProperty]
        private bool _isPOEditing;

        [ObservableProperty]
        private CreatePurchaseOrderRequest _newPO;

        [ObservableProperty]
        private ObservableCollection<VendorResponse> _vendors;

        [ObservableProperty]
        private VendorResponse _selectedVendor;

        [ObservableProperty]
        private bool _isVendorEditing;

        [ObservableProperty]
        private CreateVendorRequest _newVendor;

        [ObservableProperty]
        private ObservableCollection<StockAdjustmentResponse> _stockAdjustments;

        [ObservableProperty]
        private ObservableCollection<StockTransferResponse> _stockTransfers;

        public ObservableCollection<ProductResponse> Products { get; } = new();
        public CreateProductRequest NewProduct { get; set; } = new();

        public ObservableCollection<PurchaseOrderResponse> PurchaseOrders { get; } = new();
        public CreatePurchaseOrderRequest NewPO { get; set; } = new();

        public ObservableCollection<VendorResponse> Vendors { get; } = new();
        public CreateVendorRequest NewVendor { get; set; } = new();

        public ObservableCollection<StockAdjustmentResponse> StockAdjustments { get; } = new();
        public ObservableCollection<StockTransferResponse> StockTransfers { get; } = new();

        public ICommand SearchProductsCommand { get; }
        public ICommand CreateProductCommand { get; }
        public ICommand EditProductCommand { get; }
        public ICommand SaveProductCommand { get; }
        public ICommand CancelProductCommand { get; }
        public ICommand DeleteProductCommand { get; }

        public ICommand CreatePOCommand { get; }
        public ICommand UpdatePOCommand { get; }
        public ICommand ReceivePOCommand { get; }
        public ICommand VoidPOCommand { get; }
        public ICommand GeneratePONumberCommand { get; }

        public ICommand CreateVendorCommand { get; }
        public ICommand EditVendorCommand { get; }
        public ICommand SaveVendorCommand { get; }
        public ICommand CancelVendorCommand { get; }

        public ICommand CreateStockAdjustmentCommand { get; }
        public ICommand CreateStockTransferCommand { get; }
        public ICommand CreateVendorCommand { get; }
        public ICommand EditVendorCommand { get; }
        public ICommand SaveVendorCommand { get; }
        public ICommand CancelVendorCommand { get; }

        public ObservableCollection<ProductResponse> Products { get; } = new();
        public CreateProductRequest NewProduct { get; set; } = new();

        public ObservableCollection<PurchaseOrderResponse> PurchaseOrders { get; } = new();
        public CreatePurchaseOrderRequest NewPO { get; set; } = new();

        public ObservableCollection<VendorResponse> Vendors { get; } = new();
        public CreateVendorRequest NewVendor { get; set; } = new();

        public ObservableCollection<StockAdjustmentResponse> StockAdjustments { get; } = new();
        public ObservableCollection<StockTransferResponse> StockTransfers { get; } = new();

        public ICommand SearchProductsCommand { get; }
        public ICommand CreateProductCommand { get; }
        public ICommand EditProductCommand { get; }
        public ICommand SaveProductCommand { get; }
        public ICommand CancelProductCommand { get; }
        public ICommand DeleteProductCommand { get; }

        public ICommand CreatePOCommand { get; }
        public ICommand UpdatePOCommand { get; }
        public ICommand ReceivePOCommand { get; }
        public ICommand VoidPOCommand { get; }
        public ICommand GeneratePONumberCommand { get; }

        public ICommand CreateVendorCommand { get; }
        public ICommand EditVendorCommand { get; }
        public ICommand SaveVendorCommand { get; }
        public ICommand CancelVendorCommand { get; }

        public ICommand CreateStockAdjustmentCommand { get; }
        public ICommand CreateStockTransferCommand { get; }
        public ICommand CreateVendorCommand { get; }
        public ICommand EditVendorCommand { get; }
        public ICommand SaveVendorCommand { get; }
        public ICommand CancelVendorCommand { get; }

        public InventoryViewModel(
            IProductService productService,
            IPurchaseOrderService purchaseOrderService,
            IVendorService vendorService,
            IStockService stockService,
            IDialogService dialogService)
        {
            _dialogService = dialogService;
            _dialogService = dialogService;

            Products = new ObservableCollection<ProductResponse>();
            PurchaseOrders = new ObservableCollection<PurchaseOrderResponse>();
            Vendors = new ObservableCollection<VendorResponse>();
            StockAdjustments = new ObservableCollection<StockAdjustmentResponse>();
            StockTransfers = new ObservableCollection<StockTransferResponse>();
            NewProduct = new CreateProductRequest();
            NewPO = new CreatePurchaseOrderRequest();
            NewVendor = new CreateVendorRequest();

            SearchProductsCommand = new AsyncRelayCommand(SearchProductsAsync);
            CreateProductCommand = new AsyncRelayCommand(CreateProductAsync);
            EditProductCommand = new AsyncRelayCommand<ProductResponse>(EditProductAsync);
            SaveProductCommand = new AsyncRelayCommand(SaveProductAsync);
            CancelProductCommand = new RelayCommand(CancelProductEdit);
            DeleteProductCommand = new AsyncRelayCommand<ProductResponse>(DeleteProductAsync);
            CreatePOCommand = new AsyncRelayCommand(CreatePOAsync);
            UpdatePOCommand = new AsyncRelayCommand<PurchaseOrderResponse>(UpdatePOAsync);
            ReceivePOCommand = new AsyncRelayCommand<PurchaseOrderResponse>(ReceivePOAsync);
            VoidPOCommand = new AsyncRelayCommand<PurchaseOrderResponse>(VoidPOAsync);
            GeneratePONumberCommand = new AsyncRelayCommand(GeneratePONumberAsync);
            CreateVendorCommand = new AsyncRelayCommand(CreateVendorAsync);
            EditVendorCommand = new AsyncRelayCommand<VendorResponse>(EditVendorAsync);
            SaveVendorCommand = new AsyncRelayCommand(SaveVendorAsync);
            CancelVendorCommand = new RelayCommand(CancelVendorEdit);
            CreateStockAdjustmentCommand = new AsyncRelayCommand(CreateStockAdjustmentAsync);
            CreateStockTransferCommand = new AsyncRelayCommand(CreateStockTransferAsync);
            CreateVendorCommand = new AsyncRelayCommand(CreateVendorAsync);
            EditVendorCommand = new AsyncRelayCommand<VendorResponse>(EditVendorAsync);
            SaveVendorCommand = new AsyncRelayCommand(SaveVendorAsync);
            CancelVendorCommand = new RelayCommand(CancelVendorEdit);

            LoadProductsAsync();
            LoadPurchaseOrdersAsync();
            LoadVendorsAsync();
        }

        public ObservableCollection<ProductResponse> Products { get; } = new();
        public CreateProductRequest NewProduct { get; set; } = new();

        public ObservableCollection<PurchaseOrderResponse> PurchaseOrders { get; } = new();
        public CreatePurchaseOrderRequest NewPO { get; set; } = new();

        public ObservableCollection<VendorResponse> Vendors { get; } = new();
        public CreateVendorRequest NewVendor { get; set; } = new();

        public ObservableCollection<StockAdjustmentResponse> StockAdjustments { get; } = new();
        public ObservableCollection<StockTransferResponse> StockTransfers { get; } = new();

        public ICommand SearchProductsCommand { get; }
        public ICommand CreateProductCommand { get; }
        public ICommand EditProductCommand { get; }
        public ICommand SaveProductCommand { get; }
        public ICommand CancelProductCommand { get; }
        public ICommand DeleteProductCommand { get; }

        public ICommand CreatePOCommand { get; }
        public ICommand UpdatePOCommand { get; }
        public ICommand ReceivePOCommand { get; }
        public ICommand VoidPOCommand { get; }
        public ICommand GeneratePONumberCommand { get; }

        public ICommand CreateVendorCommand { get; }
        public ICommand EditVendorCommand { get; }
        public ICommand SaveVendorCommand { get; }
        public ICommand CancelVendorCommand { get; }

        public ICommand CreateStockAdjustmentCommand { get; }
        public ICommand CreateStockTransferCommand { get; }
        public ICommand CreateVendorCommand { get; }
        public ICommand EditVendorCommand { get; }
        public ICommand SaveVendorCommand { get; }
        public ICommand CancelVendorCommand { get; }

        private async Task LoadProductsAsync()
        {
            IsBusy = true;
            BusyMessage = "Loading products...";

            try
            {
                // TODO: Load products from service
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

        private async Task SearchProductsAsync()
        {
            IsBusy = true;
            BusyMessage = "Searching products...";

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

        private async Task CreateProductAsync()
        {
            if (NewProduct == null) return;

            IsBusy = true;
            BusyMessage = "Creating product...";

            try
            {
                // TODO: Create product
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Product created successfully");
                NewProduct = new CreateProductRequest();
                await LoadProductsAsync();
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

        private async Task EditProductAsync(ProductResponse product)
        {
            if (product == null) return;
            IsEditing = true;
            // TODO: Load product data for editing
        }

        private async Task SaveProductAsync()
        {
            IsBusy = true;
            try
            {
                // TODO: Save product
                IsEditing = false;
                await LoadProductsAsync();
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

        private void CancelProductEdit()
        {
            IsEditing = false;
        }

        private async Task DeleteProductAsync(ProductResponse product)
        {
            if (product == null) return;

            var result = await App.Current.Services.GetRequiredService<IDialogService>().ShowConfirmationAsync(
                "Delete Product", $"Are you sure you want to delete product {product.Name}?");

            if (result)
            {
                IsBusy = true;
                try
                {
                    // TODO: Delete product
                    await LoadProductsAsync();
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

        private async Task CreatePOAsync()
        {
            if (NewPO == null) return;

            IsBusy = true;
            BusyMessage = "Creating purchase order...";

            try
            {
                // TODO: Create PO
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Purchase order created successfully");
                NewPO = new CreatePurchaseOrderRequest();
                await LoadPurchaseOrdersAsync();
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

        private async Task UpdatePOAsync(PurchaseOrderResponse po)
        {
            if (po == null) return;
            IsEditing = true;
            // TODO: Load PO data for editing
        }

        private async Task ReceivePOAsync(PurchaseOrderResponse po)
        {
            if (po == null) return;
            IsEditing = true;
            // TODO: Load PO for receiving
        }

        private async Task VoidPOAsync(PurchaseOrderResponse po)
        {
            if (po == null) return;

            var result = await App.Current.Services.GetRequiredService<IDialogService>().ShowConfirmationAsync(
                "Void PO", $"Are you sure you want to void PO {po.PONumber}?");

            if (result)
            {
                IsBusy = true;
                try
                {
                    // TODO: Void PO
                    await LoadPurchaseOrdersAsync();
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

        private async Task GeneratePONumberAsync()
        {
            IsBusy = true;
            try
            {
                // TODO: Generate PO number
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "PO number generated");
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

        private async Task LoadPurchaseOrdersAsync()
        {
            IsBusy = true;
            BusyMessage = "Loading purchase orders...";

            try
            {
                // TODO: Load POs from service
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

        private async Task LoadVendorsAsync()
        {
            IsBusy = true;
            BusyMessage = "Loading vendors...";

            try
            {
                // TODO: Load vendors from service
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

        private async Task CreateVendorAsync()
        {
            if (NewVendor == null) return;

            IsBusy = true;
            BusyMessage = "Creating vendor...";

            try
            {
                // TODO: Create vendor
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Vendor created successfully");
                NewVendor = new CreateVendorRequest();
                await LoadVendorsAsync();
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

        private async Task EditVendorAsync(VendorResponse vendor)
        {
            if (vendor == null) return;
            IsEditing = true;
            // TODO: Load vendor data for editing
        }

        private async Task SaveVendorAsync()
        {
            IsBusy = true;
            try
            {
                // TODO: Save vendor
                IsEditing = false;
                await LoadVendorsAsync();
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

        private void CancelVendorEdit()
        {
            IsEditing = false;
        }

        private async Task LoadVendorsAsync()
        {
            IsBusy = true;
            BusyMessage = "Loading vendors...";

            try
            {
                // TODO: Load vendors from service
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
