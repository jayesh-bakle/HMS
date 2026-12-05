using System.Windows.Controls;

namespace MediCore.Desktop
{
    public partial class InvoiceView : UserControl
    {
        public InvoiceView()
        {
            InitializeComponent();
            DataContext = new ViewModels.InvoiceViewModel();
        }
    }
}
