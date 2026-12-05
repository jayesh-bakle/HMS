using System.Windows.Controls;

namespace MediCore.Desktop
{
    public partial class DoctorView : UserControl
    {
        public DoctorView()
        {
            InitializeComponent();
            DataContext = new ViewModels.DoctorViewModel();
        }
    }
}
