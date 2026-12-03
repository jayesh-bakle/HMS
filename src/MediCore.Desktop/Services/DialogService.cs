using System;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;

namespace MediCore.Desktop.Services
{
    public class DialogService : IDialogService
    {
        public async Task<bool> ShowConfirmationAsync(string title, string message)
        {
            var result = MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question);
            return result == MessageBoxResult.Yes;
        }

        public async Task ShowInfoAsync(string title, string message)
        {
            await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
            });
        }

        public async Task ShowErrorAsync(string title, string message)
        {
            await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
            });
        }

        public async Task ShowWarningAsync(string title, string message)
        {
            await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Warning);
            });
        }

        public async Task<string> ShowInputAsync(string title, string message, string defaultValue = "")
        {
            var inputDialog = new InputDialog
            {
                Title = title,
                Message = message,
                InputText = defaultValue
            };

            var result = inputDialog.ShowDialog();
            return result == true ? inputDialog.InputText : null;
        }

        public async Task<T> ShowDialogAsync<T>(object viewModel) where T : class
        {
            var window = new Window
            {
                Title = typeof(T).Name.Replace("ViewModel", ""),
                Content = App.Current.Services.GetService(typeof(object)) as FrameworkElement, // This needs the actual view
                Width = 600,
                Height = 400,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = Application.Current.MainWindow
            };

            // This is a simplified implementation
            // In a real app, you'd resolve the view from the viewModel
            return null;
        }
    }
}
