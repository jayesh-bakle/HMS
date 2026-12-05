using System.Windows.Controls;

namespace MediCore.Desktop
{
    public partial class AdmissionView : UserControl
    {
        public AdmissionView()
        {
            InitializeComponent();
            DataContext = new ViewModels.AdmissionViewModel();
        }
    }
}
