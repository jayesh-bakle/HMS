using System.Windows.Controls;

namespace MediCore.Desktop
{
    public partial class LabOrderView : UserControl
    {
        public LabOrderView()
        {
            InitializeComponent();
            DataContext = new ViewModels.LabOrderViewModel();
        }
    }
}
