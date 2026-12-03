using System;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;

namespace MediCore.Desktop.Services
{
    public class NavigationService : INavigationService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly Stack<NavigationEntry> _navigationHistory = new();
        private ContentControl _mainContent;

        public NavigationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public void SetMainContent(ContentControl mainContent)
        {
            _mainContent = mainContent;
        }

        public void Navigate(string viewName)
        {
            Navigate(viewName, null);
        }

        public void Navigate(string viewName, object parameter)
        {
            if (_mainContent == null)
            {
                throw new InvalidOperationException("Main content not set. Call SetMainContent first.");
            }

            var viewType = Type.GetType($"MediCore.Desktop.Views.{viewName}View");
            if (viewType == null)
            {
                throw new ArgumentException($"View '{viewName}View' not found");
            }

            var view = App.Current.Services.GetService(viewType) as UserControl;
            if (view == null)
            {
                throw new InvalidOperationException($"View '{viewName}View' not registered in DI container");
            }

            // Save current view to history
            if (_mainContent.Content != null)
            {
                _navigationHistory.Push(new NavigationEntry
                {
                    ViewName = _mainContent.Content.GetType().Name,
                    Parameter = null
                });
            }

            _mainContent.Content = view;

            // Pass parameter if view supports it
            if (view.DataContext is INavigationAware navigationAware)
            {
                navigationAware.OnNavigatedTo(parameter);
            }
        }

        public void GoBack()
        {
            if (_navigationHistory.Count > 0 && _mainContent != null)
            {
                var previousEntry = _navigationHistory.Pop();
                var viewType = Type.GetType($"MediCore.Desktop.Views.{previousEntry.ViewName}");
                if (viewType != null)
                {
                    var view = App.Current.Services.GetService(viewType) as UserControl;
                    if (view != null)
                    {
                        _mainContent.Content = view;

                        if (view.DataContext is INavigationAware navigationAware)
                        {
                            navigationAware.OnNavigatedTo(previousEntry.Parameter);
                        }
                    }
                }
            }
        }

        public bool CanGoBack => _navigationHistory.Count > 0;

        private class NavigationEntry
        {
            public string ViewName { get; set; }
            public object Parameter { get; set; }
        }
    }
}
