using System.Windows.Controls;

namespace MediCore.Desktop
{
    public partial class PrescriptionView : UserControl
    {
        public PrescriptionView()
        {
            InitializeComponent();
            DataContext = new ViewModels.PrescriptionViewModel();
        }
    }
}
