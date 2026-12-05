using System.Windows.Controls;

namespace MediCore.Desktop
{
    public partial class RadiologyOrderView : UserControl
    {
        public RadiologyOrderView()
        {
            InitializeComponent();
            DataContext = new ViewModels.RadiologyOrderViewModel();
        }
    }
}
