using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using MediCore.Desktop.Services;

namespace MediCore.Desktop.ViewModels
{
    public class LabOrderViewModel : BaseViewModel
    {
        private readonly ApiClient _api = new();
        public ObservableCollection<LabOrderDto> LabOrders { get; } = new();
        public string PatientId { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;

        public ICommand LoadCommand => new RelayCommand(async () => await LoadAsync());
        public ICommand CreateCommand => new RelayCommand(async () => await CreateAsync());

        private async Task LoadAsync()
        {
            var data = await _api.GetAsync<List<LabOrderDto>>("api/laboratory/orders");
            if (data != null)
            {
                LabOrders.Clear();
                foreach (var p in data) LabOrders.Add(p);
            }
        }

        private async Task CreateAsync()
        {
            var result = await _api.PostAsync<LabOrderDto>("api/laboratory/orders", new
            {
                PatientId, DoctorId, Priority = "Normal"
            });
            if (result != null)
            {
                LabOrders.Add(result);
                Message = "Lab order created successfully";
            }
        }
    }

    public class LabOrderDto
    {
        public string Id { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class RadiologyOrderViewModel : BaseViewModel
    {
        private readonly ApiClient _api = new();
        public ObservableCollection<RadiologyOrderDto> RadiologyOrders { get; } = new();
        public string PatientId { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;

        public ICommand LoadCommand => new RelayCommand(async () => await LoadAsync());
        public ICommand CreateCommand => new RelayCommand(async () => await CreateAsync());

        private async Task LoadAsync()
        {
            var data = await _api.GetAsync<List<RadiologyOrderDto>>("api/radiology/orders");
            if (data != null)
            {
                RadiologyOrders.Clear();
                foreach (var p in data) RadiologyOrders.Add(p);
            }
        }

        private async Task CreateAsync()
        {
            var result = await _api.PostAsync<RadiologyOrderDto>("api/radiology/orders", new
            {
                PatientId, DoctorId, Priority = "Normal"
            });
            if (result != null)
            {
                RadiologyOrders.Add(result);
                Message = "Radiology order created successfully";
            }
        }
    }

    public class RadiologyOrderDto
    {
        public string Id { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class ProductViewModel : BaseViewModel
    {
        private readonly ApiClient _api = new();
        public ObservableCollection<ProductDto> Products { get; } = new();
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;

        public ICommand LoadCommand => new RelayCommand(async () => await LoadAsync());
        public ICommand CreateCommand => new RelayCommand(async () => await CreateAsync());

        private async Task LoadAsync()
        {
            var data = await _api.GetAsync<List<ProductDto>>("api/inventory/products");
            if (data != null)
            {
                Products.Clear();
                foreach (var p in data) Products.Add(p);
            }
        }

        private async Task CreateAsync()
        {
            var result = await _api.PostAsync<ProductDto>("api/inventory/products", new
            {
                Name, Category
            });
            if (result != null)
            {
                Products.Add(result);
                Message = "Product created successfully";
            }
        }
    }

    public class ProductDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;
    }

    public class EmployeeViewModel : BaseViewModel
    {
        private readonly ApiClient _api = new();
        public ObservableCollection<EmployeeDto> Employees { get; } = new();
        public string EmployeeCode { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;

        public ICommand LoadCommand => new RelayCommand(async () => await LoadAsync());
        public ICommand CreateCommand => new RelayCommand(async () => await CreateAsync());

        private async Task LoadAsync()
        {
            var data = await _api.GetAsync<List<EmployeeDto>>("api/hr/employees");
            if (data != null)
            {
                Employees.Clear();
                foreach (var p in data) Employees.Add(p);
            }
        }

        private async Task CreateAsync()
        {
            var result = await _api.PostAsync<EmployeeDto>("api/hr/employees", new
            {
                EmployeeCode, FirstName, LastName
            });
            if (result != null)
            {
                Employees.Add(result);
                Message = "Employee created successfully";
            }
        }
    }

    public class EmployeeDto
    {
        public string Id { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }

    public class PrescriptionViewModel : BaseViewModel
    {
        private readonly ApiClient _api = new();
        public ObservableCollection<PrescriptionDto> Prescriptions { get; } = new();
        public string PatientId { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;

        public ICommand LoadCommand => new RelayCommand(async () => await LoadAsync());
        public ICommand CreateCommand => new RelayCommand(async () => await CreateAsync());

        private async Task LoadAsync()
        {
            var data = await _api.GetAsync<List<PrescriptionDto>>("api/pharmacy/prescriptions");
            if (data != null)
            {
                Prescriptions.Clear();
                foreach (var p in data) Prescriptions.Add(p);
            }
        }

        private async Task CreateAsync()
        {
            var result = await _api.PostAsync<PrescriptionDto>("api/pharmacy/prescriptions", new
            {
                PatientId, DoctorId
            });
            if (result != null)
            {
                Prescriptions.Add(result);
                Message = "Prescription created successfully";
            }
        }
    }

    public class PrescriptionDto
    {
        public string Id { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string DoctorId { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public DateTime PrescriptionDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class MedicineViewModel : BaseViewModel
    {
        private readonly ApiClient _api = new();
        public ObservableCollection<MedicineDto> Medicines { get; } = new();
        public string Name { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;

        public ICommand LoadCommand => new RelayCommand(async () => await LoadAsync());
        public ICommand CreateCommand => new RelayCommand(async () => await CreateAsync());

        private async Task LoadAsync()
        {
            var data = await _api.GetAsync<List<MedicineDto>>("api/pharmacy/medicines");
            if (data != null)
            {
                Medicines.Clear();
                foreach (var p in data) Medicines.Add(p);
            }
        }

        private async Task CreateAsync()
        {
            var result = await _api.PostAsync<MedicineDto>("api/pharmacy/medicines", new
            {
                Name
            });
            if (result != null)
            {
                Medicines.Add(result);
                Message = "Medicine created successfully";
            }
        }
    }

    public class MedicineDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
    }
}
