using System.Windows.Controls;

namespace MediCore.Desktop
{
    public partial class ProductView : UserControl
    {
        public ProductView()
        {
            InitializeComponent();
            DataContext = new ViewModels.ProductViewModel();
        }
    }
}
