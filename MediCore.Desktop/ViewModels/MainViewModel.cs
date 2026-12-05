using System.Collections.ObjectModel;
using System.Windows.Input;
using MediCore.Desktop.Services;

namespace MediCore.Desktop.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        public ObservableCollection<NavigationItem> NavigationItems { get; } = new();
        private NavigationItem? _selectedItem;
        public NavigationItem? SelectedItem
        {
            get => _selectedItem;
            set { SetProperty(ref _selectedItem, value); }
        }

        public MainViewModel()
        {
            NavigationItems.Add(new NavigationItem("Dashboard", "DashboardView"));
            NavigationItems.Add(new NavigationItem("Patients", "PatientView"));
            NavigationItems.Add(new NavigationItem("Appointments (OPD)", "AppointmentView"));
            NavigationItems.Add(new NavigationItem("Admissions (IPD)", "AdmissionView"));
            NavigationItems.Add(new NavigationItem("Doctors", "DoctorView"));
            NavigationItems.Add(new NavigationItem("Billing", "InvoiceView"));
            NavigationItems.Add(new NavigationItem("Clinical Notes", "ClinicalNoteView"));
            NavigationItems.Add(new NavigationItem("Laboratory", "LabOrderView"));
            NavigationItems.Add(new NavigationItem("Radiology", "RadiologyOrderView"));
            NavigationItems.Add(new NavigationItem("Pharmacy", "PrescriptionView"));
            NavigationItems.Add(new NavigationItem("Inventory", "ProductView"));
            NavigationItems.Add(new NavigationItem("Employees", "EmployeeView"));
            NavigationItems.Add(new NavigationItem("Medicines", "MedicineView"));
        }
    }

    public class NavigationItem
    {
        public string Title { get; set; } = string.Empty;
        public string ViewName { get; set; } = string.Empty;
        public NavigationItem(string title, string viewName)
        {
            Title = title;
            ViewName = viewName;
        }
    }
}
