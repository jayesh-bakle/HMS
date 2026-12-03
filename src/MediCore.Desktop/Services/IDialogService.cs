using System;
using System.Threading.Tasks;

namespace MediCore.Desktop.Services
{
    public interface IDialogService
    {
        Task<bool> ShowConfirmationAsync(string title, string message);
        Task ShowInfoAsync(string title, string message);
        Task ShowErrorAsync(string title, string message);
        Task ShowWarningAsync(string title, string message);
        Task<string> ShowInputAsync(string title, string message, string defaultValue = "");
        Task<T> ShowDialogAsync<T>(object viewModel) where T : class;
    }
}
