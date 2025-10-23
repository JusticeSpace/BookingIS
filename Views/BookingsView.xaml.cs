using System.Windows.Controls;

namespace CoworkingIS.Views
{
    public partial class BookingsView : UserControl
    {
        public BookingsView()
        {
            InitializeComponent();
            Loaded += (s, e) => (DataContext as ViewModels.BookingsViewModel)?.LoadData();
        }
    }
}