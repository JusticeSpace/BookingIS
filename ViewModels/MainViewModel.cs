using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CoworkingIS.Commands;
using CoworkingIS.Services;
using CoworkingIS.Views;

namespace CoworkingIS.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private UserControl _currentView;
        private string _currentUserName;
        private string _currentUserRole;
        private Visibility _isAdminVisibility;

        public UserControl CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        public string CurrentUserName
        {
            get => _currentUserName;
            set
            {
                _currentUserName = value;
                OnPropertyChanged();
            }
        }

        public string CurrentUserRole
        {
            get => _currentUserRole;
            set
            {
                _currentUserRole = value;
                OnPropertyChanged();
            }
        }

        public string UserInitials
        {
            get
            {
                if (string.IsNullOrEmpty(CurrentUserName))
                    return "?";

                var parts = CurrentUserName.Split(' ');
                if (parts.Length >= 2)
                    return $"{parts[0][0]}{parts[1][0]}";

                return CurrentUserName.Substring(0, Math.Min(2, CurrentUserName.Length)).ToUpper();
            }
        }

        public Visibility IsAdminVisibility
        {
            get => _isAdminVisibility;
            set
            {
                _isAdminVisibility = value;
                OnPropertyChanged();
            }
        }

        // ✅ ИСПРАВЛЕНО: команды
        public ICommand NavigateCommand { get; }
        public ICommand LogoutCommand { get; }

        public MainViewModel()
        {
            // ✅ ИСПРАВЛЕНО: NavigateCommand принимает параметр string
            NavigateCommand = new RelayCommand<string>(Navigate);

            // ✅ ИСПРАВЛЕНО: LogoutCommand без параметров
            LogoutCommand = new RelayCommand(Logout);

            LoadUserInfo();
            Navigate("Dashboard");
        }

        private void LoadUserInfo()
        {
            var user = CurrentUser.Instance.User;

            if (user != null)
            {
                CurrentUserName = user.Employee != null
                    ? $"{user.Employee.LastName} {user.Employee.FirstName}"
                    : user.Username;

                CurrentUserRole = user.UserRole?.RoleName ?? "Пользователь";

                IsAdminVisibility = user.RoleID == 1
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
            else
            {
                CurrentUserName = "Гость";
                CurrentUserRole = "Неизвестно";
                IsAdminVisibility = Visibility.Collapsed;
            }
        }

        private void Navigate(string viewName)
        {
            try
            {
                switch (viewName)
                {
                    case "Dashboard":
                        CurrentView = new DashboardView();
                        break;
                    case "Bookings":
                        CurrentView = new BookingsView();
                        break;
                    case "Spaces":
                        CurrentView = new SpacesView();
                        break;
                    case "Clients":
                        CurrentView = new ClientsView();
                        break;
                    case "Reports":
                        MessageBox.Show("Раздел 'Отчёты' в разработке", "ПУЛЬС",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        break;
                    case "Settings":
                        MessageBox.Show("Раздел 'Настройки' в разработке", "ПУЛЬС",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        break;
                    default:
                        CurrentView = new DashboardView();
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка навигации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Logout()
        {
            var result = MessageBox.Show(
                "Вы действительно хотите выйти из системы?",
                "Выход",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                CurrentUser.Instance.ClearUser();

                Application.Current.Dispatcher.Invoke(() =>
                {
                    var loginWindow = new LoginWindow();
                    loginWindow.Show();

                    Application.Current.Windows
                        .OfType<MainWindow>()
                        .FirstOrDefault()
                        ?.Close();
                });
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}