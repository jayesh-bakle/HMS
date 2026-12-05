using System.Windows.Controls;

namespace MediCore.Desktop
{
    public partial class MedicineView : UserControl
    {
        public MedicineView()
        {
            InitializeComponent();
            DataContext = new ViewModels.MedicineViewModel();
        }
    }
}
