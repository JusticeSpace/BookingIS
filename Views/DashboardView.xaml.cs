using System.Windows.Controls;
using CoworkingIS.ViewModels;

namespace CoworkingIS.Views
{
    public partial class DashboardView : UserControl
    {
        public DashboardView()
        {
            InitializeComponent();

            // ✅ ОБНОВЛЕНИЕ при каждом показе
            Loaded += DashboardView_Loaded;
        }

        private void DashboardView_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            // Перезагрузка данных при каждом переходе на Dashboard
            (DataContext as DashboardViewModel)?.RefreshCommand.Execute(null);
        }
    }
}