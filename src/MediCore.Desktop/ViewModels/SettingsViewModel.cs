using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Command;
using MediCore.Desktop.Services;
using System.Threading.Tasks;

namespace MediCore.Desktop.ViewModels
{
    public partial class SettingsViewModel : BaseViewModel
    {
        private readonly ISettingsService _settingsService;
        private readonly IDialogService _dialogService;

        [ObservableProperty]
        private string _searchTerm;

        [ObservableProperty]
        private ObservableCollection<SettingItem> _settings;

        [ObservableProperty]
        private SettingItem _selectedSetting;

        [ObservableProperty]
        private bool _isEditing;

        public ObservableCollection<SettingItem> Settings { get; } = new();

        public ICommand SearchCommand { get; }
        public ICommand EditSettingCommand { get; }
        public ICommand SaveSettingCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand ResetToDefaultsCommand { get; }
        public ICommand ExportSettingsCommand { get; }
        public ICommand ImportSettingsCommand { get; }

        public ObservableCollection<SettingItem> Settings { get; } = new();

        public SettingsViewModel(
            ISettingsService settingsService,
            IDialogService dialogService)
        {
            _dialogService = dialogService;
            _dialogService = dialogService;

            Settings = new ObservableCollection<SettingItem>();

            SearchCommand = new AsyncRelayCommand(SearchAsync);
            EditSettingCommand = new AsyncRelayCommand<SettingItem>(EditSettingAsync);
            SaveSettingCommand = new AsyncRelayCommand<SettingItem>(SaveSettingAsync);
            CancelCommand = new RelayCommand(CancelEdit);
            ResetToDefaultsCommand = new AsyncRelayCommand(ResetToDefaultsAsync);
            ExportSettingsCommand = new AsyncRelayCommand(ExportSettingsAsync);
            ImportSettingsCommand = new AsyncRelayCommand(ImportSettingsAsync);

            LoadSettingsAsync();
        }

        public ObservableCollection<SettingItem> Settings { get; } = new();

        public ICommand SearchCommand { get; }
        public ICommand EditSettingCommand { get; }
        public ICommand SaveSettingCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand ResetToDefaultsCommand { get; }
        public ICommand ExportSettingsCommand { get; }
        public ICommand ImportSettingsCommand { get; }

        private async Task LoadSettingsAsync()
        {
            IsBusy = true;
            BusyMessage = "Loading settings...";

            try
            {
                // TODO: Load settings from service
                Settings.Clear();
                Settings.Add(new SettingItem { Key = "Hospital.Name", Value = "MediCore Hospital", Category = "Hospital", Description = "Hospital name" });
                Settings.Add(new SettingItem { Key = "Hospital.Address", Value = "123 Medical Ave, City", Category = "Hospital", Description = "Hospital address" });
                Settings.Add(new SettingItem { Key = "Hospital.Phone", Value = "+1-555-0100", Category = "Hospital", Description = "Hospital phone" });
                Settings.Add(new SettingItem { Key = "App.Language", Value = "en-IN", Category = "Application", Description = "Default language" });
                Settings.Add(new SettingItem { Key = "App.Theme", Value = "Light", Category = "Application", Description = "UI Theme" });
                Settings.Add(new SettingItem { Key = "App.Currency", Value = "USD", Category = "Application", Description = "Default currency" });
                Settings.Add(new SettingItem { Key = "App.TimeZone", Value = "UTC", Category = "Application", Description = "Time zone" });
                Settings.Add(new SettingItem { Key = "Billing.TaxRate", Value = "18", Category = "Billing", Description = "Default tax rate %" });
                Settings.Add(new SettingItem { Key = "Billing.Currency", Value = "USD", Category = "Billing", Description = "Billing currency" });
                Settings.Add(new SettingItem { Key = "Printing.DefaultPrinter", Value = "Default", Category = "Printing", Description = "Default printer" });
                Settings.Add(new SettingItem { Key = "Security.SessionTimeout", Value = "30", Category = "Security", Description = "Session timeout minutes" });
                Settings.Add(new SettingItem { Key = "Security.MaxLoginAttempts", Value = "5", Category = "Security", Description = "Max login attempts" });
                Settings.Add(new SettingItem { Key = "Backup.AutoBackup", Value = "true", Category = "Backup", Description = "Enable auto backup" });
                Settings.Add(new SettingItem { Key = "Backup.RetentionDays", Value = "30", Category = "Backup", Description = "Backup retention days" });
                Settings.Add(new SettingItem { Key = "Licensing.Key", Value = "LIC-XXXX-XXXX-XXXX", Category = "Licensing", Description = "License key" });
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

        private async Task SearchAsync()
        {
            IsBusy = true;
            BusyMessage = "Searching settings...";

            try
            {
                // TODO: Implement search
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

        private async Task EditSettingAsync(SettingItem setting)
        {
            if (setting == null) return;
            IsEditing = true;
            // TODO: Load setting for editing
        }

        private async Task SaveSettingAsync(SettingItem setting)
        {
            if (setting == null) return;

            IsBusy = true;
            try
            {
                // TODO: Save setting
                IsEditing = false;
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Setting saved successfully");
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

        private void CancelEdit()
        {
            IsEditing = false;
        }

        private async Task ResetToDefaultsAsync()
        {
            var result = await App.Current.Services.GetRequiredService<IDialogService>().ShowConfirmationAsync(
                "Reset to Defaults", "Are you sure you want to reset all settings to default values?");

            if (result)
            {
                IsBusy = true;
                try
                {
                    // TODO: Reset to defaults
                    await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                        "Success", "Settings reset to defaults");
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

        private async Task ExportSettingsAsync()
        {
            IsBusy = true;
            try
            {
                // TODO: Export settings
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Settings exported successfully");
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

        private async Task ImportSettingsAsync()
        {
            // TODO: Import settings
        }
    }
}
