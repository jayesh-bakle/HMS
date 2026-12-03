using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using MediCore.Desktop.Services;
using MediCore.Desktop.ViewModels;
using MediCore.Desktop.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;

namespace MediCore.Desktop
{
    public partial class App : Application
    {
        private IHost _host;

        public App()
        {
            _host = Host.CreateDefaultBuilder()
                .ConfigureAppConfiguration((context, config) =>
                {
                    config.SetBasePath(AppDomain.CurrentDomain.BaseDirectory);
                    config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                })
                .ConfigureServices((context, services) =>
                {
                    ConfigureServices(context.Configuration, services);
                })
                .Build();
        }

        private void ConfigureServices(IConfiguration configuration, IServiceCollection services)
        {
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<IDialogService, DialogService>();
            services.AddSingleton<IAuthenticationService, AuthenticationService>();
            services.AddSingleton<IPatientService, PatientService>();
            services.AddSingleton<IAppointmentService, AppointmentService>();
            services.AddSingleton<IBillingService, BillingService>();
            services.AddSingleton<IInventoryService, InventoryService>();
            services.AddSingleton<IClinicalService, ClinicalService>();
            services.AddSingleton<IRadiologyService, RadiologyService>();
            services.AddSingleton<IHRService, HRService>();
            services.AddSingleton<IInventoryService, InventoryService>();
            services.AddSingleton<ILaboratoryService, LaboratoryService>();
            services.AddSingleton<IRadiologyService, RadiologyService>();
            services.AddSingleton<IHRService, HRService>();
            services.AddSingleton<IInventoryService, InventoryService>();
            services.AddSingleton<ILaboratoryService, LaboratoryService>();
            services.AddSingleton<IRadiologyService, RadiologyService>();
            services.AddSingleton<IIPDService, IPDService>();

            services.AddTransient<MainViewModel>();
            services.AddTransient<LoginViewModel>();
            services.AddTransient<DashboardViewModel>();
            services.AddTransient<PatientRegistrationViewModel>();
            services.AddTransient<OPDViewModel>();
            services.AddTransient<ClinicalViewModel>();
            services.AddTransient<BillingViewModel>();
            services.AddTransient<IPDViewModel>();
            services.AddTransient<LaboratoryViewModel>();
            services.AddTransient<RadiologyViewModel>();
            services.AddTransient<HRViewModel>();
            services.AddTransient<InventoryViewModel>();
            services.AddTransient<SettingsViewModel>();

            services.AddTransient<MainWindow>();
            services.AddTransient<LoginWindow>();
            services.AddTransient<DashboardView>();
            services.AddTransient<PatientRegistrationView>();
            services.AddTransient<OPDView>();
            services.AddTransient<ClinicalView>();
            services.AddTransient<BillingView>();
            services.AddTransient<IPDView>();
            services.AddTransient<LaboratoryView>();
            services.AddTransient<RadiologyView>();
            services.AddTransient<HRView>();
            services.AddTransient<InventoryView>();
            services.AddTransient<SettingsView>();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            _host.Start();
            var mainWindow = _host.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();
            base.OnStartup(e);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            using (_host)
            {
                await _host.StopAsync();
            }
            base.OnExit(e);
        }
    }
}
