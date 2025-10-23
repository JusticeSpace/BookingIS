using System.Windows.Controls;
using System.Windows.Input;

namespace CoworkingIS.Views
{
    public partial class ClientsView : UserControl
    {
        public ClientsView()
        {
            InitializeComponent();
            Loaded += (s, e) => (DataContext as ViewModels.ClientsViewModel)?.LoadData();
        }

        // двойной клик – открываем просмотр
        private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var vm = DataContext as ViewModels.ClientsViewModel;
            if (vm?.SelectedClient != null && vm.OpenViewPanelCommand.CanExecute(vm.SelectedClient))
                vm.OpenViewPanelCommand.Execute(vm.SelectedClient);
        }

        private void ClientTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var vm = DataContext as ViewModels.ClientsViewModel;
            vm?.OnPropertyChanged(nameof(vm.IsLegalEntity));
        }
    }
}