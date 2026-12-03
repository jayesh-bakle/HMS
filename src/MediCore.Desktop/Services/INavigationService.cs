using System;
using System.Windows.Controls;

namespace MediCore.Desktop.Services
{
    public interface INavigationService
    {
        void Navigate(string viewName);
        void Navigate(string viewName, object parameter);
        void GoBack();
        bool CanGoBack { get; }
    }
}
