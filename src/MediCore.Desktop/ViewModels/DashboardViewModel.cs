using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediCore.Desktop.Services;
using System.Threading.Tasks;

namespace MediCore.Desktop.ViewModels
{
    public partial class DashboardViewModel : BaseViewModel
    {
        private readonly IDashboardService _dashboardService;

        [ObservableProperty]
        private int _totalPatients;

        [ObservableProperty]
        private int _todaysAppointments;

        [ObservableProperty]
        private int _todaysAdmissions;

        [ObservableProperty]
        private int _bedOccupancyRate;

        [ObservableProperty]
        private decimal _todaysRevenue;

        [ObservableProperty]
        private int _pendingLabResults;

        [ObservableProperty]
        private ObservableCollection<RecentActivity> _recentActivities;

        public DashboardViewModel()
        {
            RecentActivities = new ObservableCollection<RecentActivity>();
        }

        public async Task LoadDashboardDataAsync()
        {
            IsBusy = true;
            BusyMessage = "Loading dashboard data...";

            try
            {
                // TODO: Load actual dashboard data from service
                TotalPatients = 1250;
                TodaysAppointments = 45;
                TodaysAdmissions = 12;
                BedOccupancyRate = 78;
                TodaysRevenue = 45750.00m;
                PendingLabResults = 23;

                RecentActivities.Clear();
                RecentActivities.Add(new RecentActivity 
                { 
                    Time = DateTime.Now.AddMinutes(-15), 
                    Description = "New patient registered: John Doe (UHID: MHC001234)",
                    Type = "Registration"
                });
                RecentActivities.Add(new RecentActivity 
                { 
                    Time = DateTime.Now.AddMinutes(-30), 
                    Description = "Appointment scheduled: Dr. Smith with Jane Smith",
                    Type = "Appointment"
                });
                RecentActivities.Add(new RecentActivity 
                { 
                    Time = DateTime.Now.AddMinutes(-45), 
                    Description = "Lab results ready for patient: Mary Johnson",
                    Type = "Lab Result"
                });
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

        public class RecentActivity
        {
            public DateTime Time { get; set; }
            public string Description { get; set; } = string.Empty;
            public string Type { get; set; } = string.Empty;
        }
    }
}
