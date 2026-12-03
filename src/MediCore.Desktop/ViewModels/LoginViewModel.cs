using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediCore.Desktop.Services;
using MediCore.Desktop.Views;
using Microsoft.Extensions.DependencyInjection;

namespace MediCore.Desktop.ViewModels
{
    public partial class LoginViewModel : BaseViewModel
    {
        private readonly IAuthenticationService _authService;
        private readonly INavigationService _navigationService;
        private readonly IDialogService _dialogService;

        [ObservableProperty]
        private string _username;

        [ObservableProperty]
        private string _password;

        [ObservableProperty]
        private bool _rememberMe;

        [ObservableProperty]
        private string _errorMessage;

        public ICommand LoginCommand { get; }
        public ICommand ForgotPasswordCommand { get; }

        public LoginViewModel(
            IAuthenticationService authService,
            INavigationService navigationService,
            IDialogService dialogService)
        {
            _authService = authService;
            _navigationService = navigationService;
            _dialogService = dialogService;

            LoginCommand = new AsyncRelayCommand(LoginAsync);
            ForgotPasswordCommand = new AsyncRelayCommand(ForgotPasswordAsync);

            RememberMe = true;
        }

        private async Task LoginAsync()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Please enter both username and password";
                return;
            }

            try
            {
                IsBusy = true;
                BusyMessage = "Logging in...";
                ErrorMessage = string.Empty;

                var result = await _authService.LoginAsync(Username, Password, "127.0.0.1");

                if (result.Success)
                {
                    // Navigate to main window
                    var mainWindow = App.Current.Services.GetRequiredService<MainWindow>();
                    Application.Current.MainWindow = mainWindow;
                    mainWindow.Show();
                    Application.Current.MainWindow = mainWindow;

                    // Close login window
                    Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w is LoginWindow)?.Close();
                }
                else
                {
                    ErrorMessage = result.ErrorMessage;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "An error occurred during login";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ForgotPasswordAsync()
        {
            // TODO: Implement forgot password flow
            await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                "Forgot Password", "Please contact your system administrator to reset your password.");
        }
    }
}
