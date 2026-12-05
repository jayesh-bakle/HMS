using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows;
using System.Windows.Controls;

namespace MediCore.Desktop
{
    public class ViewNameConverter : IValueConverter
    {
        public static readonly ViewNameConverter Instance = new();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var viewName = value as string ?? string.Empty;
            return viewName switch
            {
                "DashboardView" => new DashboardView(),
                "PatientView" => new PatientView(),
                "AppointmentView" => new AppointmentView(),
                "AdmissionView" => new AdmissionView(),
                "DoctorView" => new DoctorView(),
                "InvoiceView" => new InvoiceView(),
                "ClinicalNoteView" => new ClinicalNoteView(),
                "LabOrderView" => new LabOrderView(),
                "RadiologyOrderView" => new RadiologyOrderView(),
                "PrescriptionView" => new PrescriptionView(),
                "ProductView" => new ProductView(),
                "EmployeeView" => new EmployeeView(),
                "MedicineView" => new MedicineView(),
                _ => new TextBlock { Text = "View not found: " + viewName, Foreground = System.Windows.Media.Brushes.Red }
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
