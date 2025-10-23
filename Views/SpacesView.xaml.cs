using System.Windows.Controls;

namespace CoworkingIS.Views
{
    public partial class SpacesView : UserControl
    {
        public SpacesView()
        {
            InitializeComponent();
            Loaded += (s, e) => (DataContext as ViewModels.SpacesViewModel)?.LoadData();
        }
    }
}