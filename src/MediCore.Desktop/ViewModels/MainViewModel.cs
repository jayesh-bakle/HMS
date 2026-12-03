using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediCore.Desktop.Services;
using MediCore.Desktop.Views;
using Microsoft.Extensions.DependencyInjection;

namespace MediCore.Desktop.ViewModels
{
    public partial class MainViewModel : BaseViewModel
    {
        private readonly INavigationService _navigationService;
        private readonly IAuthenticationService _authService;
        private readonly IDialogService _dialogService;

        [ObservableProperty]
        private object _currentView;

        [ObservableProperty]
        private string _currentUser;

        [ObservableProperty]
        private string _currentUserRole;

        public ObservableCollection<NavItem> NavItems { get; } = new();

        public ICommand NavigateCommand { get; }
        public ICommand LogoutCommand { get; }

        public MainViewModel(
            INavigationService navigationService,
            IAuthenticationService authService,
            IDialogService dialogService)
        {
            _navigationService = navigationService;
            _authService = authService;
            _dialogService = dialogService;

            NavigateCommand = new AsyncRelayCommand<string>(NavigateAsync);
            LogoutCommand = new AsyncRelayCommand(LogoutAsync);

            InitializeNavItems();
            InitializeUserInfo();
        }

        private void InitializeNavItems()
        {
            NavItems.Add(new NavItem { Title = "Dashboard", Icon = "\uE80F", ViewName = "Dashboard" });
            NavItems.Add(new NavItem { Title = "Patient Registration", Icon = "\uE77B", ViewName = "PatientRegistration" });
            NavItems.Add(new NavItem { Title = "OPD", Icon = "\uE7C4", ViewName = "OPD" });
            NavItems.Add(new NavItem { Title = "Clinical", Icon = "\uE73B", ViewName = "Clinical" });
            NavItems.Add(new NavItem { Title = "Billing", Icon = "\uE8BF", ViewName = "Billing" });
            NavItems.Add(new NavItem { Title = "IPD", Icon = "\uE820", ViewName = "IPD" });
            NavItems.Add(new NavItem { Title = "Laboratory", Icon = "\uE9F1", ViewName = "Laboratory" });
            NavItems.Add(new NavItem { Title = "Radiology", Icon = "\uE937", ViewName = "Radiology" });
            NavItems.Add(new NavItem { Title = "Pharmacy", Icon = "\uE8E5", ViewName = "Pharmacy" });
            NavItems.Add(new NavItem { Title = "Billing", Icon = "\uE7B4", ViewName = "Billing" });
            NavItems.Add(new NavItem { Title = "Inventory", Icon = "\uE7C4", ViewName = "Inventory" });
            NavItems.Add(new NavItem { Title = "HR & Payroll", Icon = "\uE7FF", ViewName = "HR" });
            NavItems.Add(new NavItem { Title = "Reports", Icon = "\uE7E8", ViewName = "Reports" });
            NavItems.Add(new NavItem { Title = "Settings", Icon = "\uE713", ViewName = "Settings" });
        }

        private void InitializeUserInfo()
        {
            CurrentUser = "Dr. John Smith";
            CurrentUserRole = "Hospital Administrator";
        }

        private async Task NavigateAsync(string viewName)
        {
            if (string.IsNullOrEmpty(viewName)) return;

            try
            {
                IsBusy = true;
                BusyMessage = "Loading " + viewName + "...";

                var viewType = Type.GetType("MediCore.Desktop.Views." + viewName + "View");
                if (viewType != null)
                {
                    var view = App.Current.Services.GetService(viewType) as System.Windows.Controls.UserControl;
                    if (view != null)
                    {
                        CurrentView = view;
                    }
                }

                IsBusy = false;
            }
            catch (Exception ex)
            {
                IsBusy = false;
            }
        }

        private async Task LogoutAsync()
        {
            var result = await App.Current.Services.GetService<IDialogService>().ShowConfirmationAsync(
                "Logout", "Are you sure you want to logout?");

            if (result)
            {
                Application.Current.Shutdown();
            }
        }
    }

    public class NavItem
    {
        public string Title { get; set; }
        public string Icon { get; set; }
        public string ViewName { get; set; }
    }
}
