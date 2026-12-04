using System;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Input;
using MediCore.Desktop.Services;

namespace MediCore.Desktop.Services
{
    public class NavigationService : INavigationService
    {
        private readonly Frame _mainFrame;
        private readonly Dictionary<string, Type> _pages = new();
        private readonly Stack<string> _backStack = new();

        public NavigationService(Frame mainFrame)
        {
            _mainFrame = mainFrame;
        }

        public void RegisterPage(string key, Type pageType)
        {
            if (!_pages.ContainsKey(key))
            {
                _pages[key] = pageType;
            }
        }

        public void NavigateTo(string pageKey)
        {
            if (_pages.TryGetValue(pageKey, out var pageType))
            {
                var page = (FrameworkElement)Activator.CreateInstance(pageType);
                _mainFrame.Navigate(page);
                _backStack.Push(pageKey);
            }
        }

        public void NavigateTo(string pageKey, object parameter)
        {
            if (_pages.TryGetValue(pageKey, out var pageType))
            {
                var page = (FrameworkElement)Activator.CreateInstance(pageType);
                _mainFrame.Navigate(page, parameter);
                _backStack.Push(pageKey);
            }
        }

        public event Action RequestClose;

        public bool CanGoBack => _backStack.Count > 0;

        public void GoBack()
        {
            if (CanGoBack)
            {
                _backStack.Pop();
                // Navigate to previous page or close
                RequestClose?.Invoke();
            }
        }
    }
}
