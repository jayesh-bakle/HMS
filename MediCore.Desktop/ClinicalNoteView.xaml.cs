using System.Windows.Controls;

namespace MediCore.Desktop
{
    public partial class ClinicalNoteView : UserControl
    {
        public ClinicalNoteView()
        {
            InitializeComponent();
            DataContext = new ViewModels.ClinicalNoteViewModel();
        }
    }
}
