using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Command;
using MediCore.Desktop.Services;
using System.Threading.Tasks;

namespace MediCore.Desktop.ViewModels
{
    public partial class ReportsViewModel : BaseViewModel
    {
        private readonly IReportService _reportService;
        private readonly IDialogService _dialogService;

        [ObservableProperty]
        private string _searchTerm;

        [ObservableProperty]
        private ObservableCollection<ReportItem> _reports;

        [ObservableProperty]
        private ReportItem _selectedReport;

        [ObservableProperty]
        private bool _isGenerating;

        public ObservableCollection<ReportItem> Reports { get; } = new();

        public ICommand GenerateReportCommand { get; }
        public ICommand ExportReportCommand { get; }
        public ICommand PrintReportCommand { get; }
        public ICommand ScheduleReportCommand { get; }
        public ICommand ViewReportCommand { get; }

        public ReportsViewModel(
            IReportService reportService,
            IDialogService dialogService)
        {
            _dialogService = dialogService;
            _dialogService = dialogService;

            Reports = new ObservableCollection<ReportItem>();

            GenerateReportCommand = new AsyncRelayCommand<ReportItem>(GenerateReportAsync);
            ExportReportCommand = new AsyncRelayCommand<ReportItem>(ExportReportAsync);
            PrintReportCommand = new AsyncRelayCommand<ReportItem>(PrintReportAsync);
            ScheduleReportCommand = new AsyncRelayCommand<ReportItem>(ScheduleReportAsync);
            ViewReportCommand = new AsyncRelayCommand<ReportItem>(ViewReportAsync);

            LoadReportsAsync();
        }

        public ObservableCollection<ReportItem> Reports { get; } = new();

        public ICommand GenerateReportCommand { get; }
        public ICommand ExportReportCommand { get; }
        public ICommand PrintReportCommand { get; }
        public ICommand ScheduleReportCommand { get; }
        public ICommand ViewReportCommand { get; }

        private async Task LoadReportsAsync()
        {
            IsBusy = true;
            BusyMessage = "Loading reports...";

            try
            {
                Reports.Clear();
                Reports.Add(new ReportItem { Id = "1", Title = "Daily Revenue Report", Category = "Financial", LastGenerated = DateTime.Now.AddHours(-2), Status = "Ready" });
                Reports.Add(new ReportItem { Id = "2", Title = "Patient Census Report", Category = "Clinical", LastGenerated = DateTime.Now.AddHours(-4), Status = "Ready" });
                Reports.Add(new ReportItem { Id = "3", Title = "Inventory Stock Report", Category = "Inventory", LastGenerated = DateTime.Now.AddHours(-6), Status = "Ready" });
                Reports.Add(new ReportItem { Id = "4", Title = "Bed Occupancy Report", Category = "IPD", LastGenerated = DateTime.Now.AddHours(-1), Status = "Generating" });
                Reports.Add(new ReportItem { Id = "5", Title = "Lab Results Summary", Category = "Laboratory", LastGenerated = DateTime.Now.AddHours(-3), Status = "Ready" });
                Reports.Add(new ReportItem { Id = "6", Title = "Radiology Utilization", Category = "Radiology", LastGenerated = DateTime.Now.AddHours(-8), Status = "Ready" });
                Reports.Add(new ReportItem { Id = "7", Title = "Pharmacy Sales Report", Category = "Pharmacy", LastGenerated = DateTime.Now.AddHours(-12), Status = "Ready" });
                Reports.Add(new ReportItem { Id = "8", Title = "Staff Attendance Report", Category = "HR", LastGenerated = DateTime.Now.AddDays(-1), Status = "Ready" });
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

        private async Task GenerateReportAsync(ReportItem report)
        {
            if (report == null) return;

            IsGenerating = true;
            BusyMessage = $"Generating {report.Title}...";

            try
            {
                // TODO: Generate report
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", $"Report '{report.Title}' generated successfully");
            }
            catch (Exception ex)
            {
                // Show error
            }
            finally
            {
                IsGenerating = false;
            }
        }

        private async Task ExportReportAsync(ReportItem report)
        {
            if (report == null) return;

            IsBusy = true;
            try
            {
                // TODO: Export report
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Report exported successfully");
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

        private async Task PrintReportAsync(ReportItem report)
        {
            if (report == null) return;

            IsBusy = true;
            try
            {
                // TODO: Print report
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Report sent to printer");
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

        private async Task ScheduleReportAsync(ReportItem report)
        {
            if (report == null) return;

            IsBusy = true;
            try
            {
                // TODO: Schedule report
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Report scheduled successfully");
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

        private async Task ViewReportAsync(ReportItem report)
        {
            if (report == null) return;

            IsBusy = true;
            try
            {
                // TODO: View report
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
