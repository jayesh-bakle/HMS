using System.Windows.Controls;

namespace MediCore.Desktop
{
    public partial class EmployeeView : UserControl
    {
        public EmployeeView()
        {
            InitializeComponent();
            DataContext = new ViewModels.EmployeeViewModel();
        }
    }
}
