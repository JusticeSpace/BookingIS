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

        public UserControl CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        // ════════════════════════════════════════════════════════════
        // ДЕЛЕГИРУЕМ ВСЁ CurrentUser.Instance
        // ════════════════════════════════════════════════════════════
        public string CurrentUserName => CurrentUser.Instance.FullName;
        public string CurrentUserRole => CurrentUser.Instance.RoleName;
        public string UserInitials => CurrentUser.Instance.Initials;

        // ════════════════════════════════════════════════════════════
        // VISIBILITY ДЛЯ ПУНКТОВ МЕНЮ (по ролям)
        // ════════════════════════════════════════════════════════════

        // Все видят
        public Visibility DashboardVisibility => Visibility.Visible;
        public Visibility BookingsVisibility => Visibility.Visible;

        // Admin + Manager (бизнес-данные)
        public Visibility SpacesVisibility => CurrentUser.Instance.CanManageBusinessData
            ? Visibility.Visible : Visibility.Collapsed;
        public Visibility ClientsVisibility => CurrentUser.Instance.CanManageBusinessData
            ? Visibility.Visible : Visibility.Collapsed;
        public Visibility ReportsVisibility => CurrentUser.Instance.CanManageBusinessData
            ? Visibility.Visible : Visibility.Collapsed;

        // ✅ ИСПРАВЛЕНО: ТОЛЬКО Admin (системное управление)
        public Visibility SettingsVisibility => CurrentUser.Instance.CanManageSystem
            ? Visibility.Visible : Visibility.Collapsed;

        // Команды
        public ICommand NavigateCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand OpenProfileCommand { get; }

        public MainViewModel()
        {
            NavigateCommand = new RelayCommand<string>(Navigate);
            LogoutCommand = new RelayCommand(Logout);
            OpenProfileCommand = new RelayCommand(OpenProfile);

            // Уведомляем UI о загрузке данных пользователя
            OnPropertyChanged(nameof(CurrentUserName));
            OnPropertyChanged(nameof(CurrentUserRole));
            OnPropertyChanged(nameof(UserInitials));

            Navigate("Dashboard");
        }

        private void OpenProfile()
        {
            try
            {
                var profileView = new ProfileView
                {
                    Owner = Application.Current.MainWindow
                };
                profileView.ShowDialog();

                // Обновляем UI после закрытия ProfileView
                OnPropertyChanged(nameof(CurrentUserName));
                OnPropertyChanged(nameof(UserInitials));
                OnPropertyChanged(nameof(CurrentUserRole));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия профиля:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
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
                        if (!CurrentUser.Instance.CanManageBusinessData)
                        {
                            ShowAccessDenied("Помещения");
                            return;
                        }
                        CurrentView = new SpacesView();
                        break;

                    case "Clients":
                        if (!CurrentUser.Instance.CanManageBusinessData)
                        {
                            ShowAccessDenied("Клиенты");
                            return;
                        }
                        CurrentView = new ClientsView();
                        break;

                    case "Reports":
                        if (!CurrentUser.Instance.CanManageBusinessData)
                        {
                            ShowAccessDenied("Отчёты");
                            return;
                        }
                        CurrentView = new ReportsView();
                        break;

                    case "Employees":
                        // ✅ ИСПРАВЛЕНО: проверка системных прав
                        if (!CurrentUser.Instance.CanManageSystem)
                        {
                            ShowAccessDenied("Сотрудники");
                            return;
                        }
                        CurrentView = new SettingsView();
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

        private void ShowAccessDenied(string moduleName)
        {
            MessageBox.Show(
                $"Доступ к модулю '{moduleName}' запрещён.\n\n" +
                $"Ваша роль: {CurrentUser.Instance.RoleName}\n" +
                $"Обратитесь к администратору для получения прав.",
                "Доступ запрещён",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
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