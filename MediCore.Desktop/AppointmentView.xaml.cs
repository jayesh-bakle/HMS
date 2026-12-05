using System.Windows.Controls;

namespace MediCore.Desktop
{
    public partial class AppointmentView : UserControl
    {
        public AppointmentView()
        {
            InitializeComponent();
            DataContext = new ViewModels.AppointmentViewModel();
        }
    }
}
