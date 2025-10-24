using System.Windows.Controls;

namespace CoworkingIS.Views
{
    public partial class SettingsView : UserControl
    {
        public SettingsView()
        {
            InitializeComponent();
        }

        private void PasswordBox_PasswordChanged(object sender, System.Windows.RoutedEventArgs e)
        {
            if (DataContext is ViewModels.SettingsViewModel viewModel && sender is PasswordBox pb)
            {
                viewModel.NewPassword = pb.Password;
            }
        }

        private void NewPasswordBox_PasswordChanged(object sender, System.Windows.RoutedEventArgs e)
        {
            if (DataContext is ViewModels.SettingsViewModel viewModel && sender is PasswordBox pb)
            {
                viewModel.NewPassword = pb.Password;
            }
        }

        private void ConfirmPasswordBox_PasswordChanged(object sender, System.Windows.RoutedEventArgs e)
        {
            if (DataContext is ViewModels.SettingsViewModel viewModel && sender is PasswordBox pb)
            {
                viewModel.ConfirmPassword = pb.Password;
            }
        }
    }
}