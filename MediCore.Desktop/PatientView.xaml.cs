using System.Windows.Controls;

namespace MediCore.Desktop
{
    public partial class PatientView : UserControl
    {
        public PatientView()
        {
            InitializeComponent();
            DataContext = new ViewModels.PatientViewModel();
        }
    }
}
