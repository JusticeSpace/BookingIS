using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using CoworkingIS.Services;
using CoworkingIS.Views;
using CoworkingIS.Commands; // ← В начало файла

namespace CoworkingIS.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private object _currentView;

        #region Properties

        /// <summary>
        /// Текущая отображаемая страница
        /// </summary>
        public object CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// ФИО текущего пользователя
        /// </summary>
        public string CurrentUserName => CurrentUser.Instance.FullName;

        /// <summary>
        /// Роль пользователя
        /// </summary>
        public string CurrentUserRole => CurrentUser.Instance.RoleName;

        /// <summary>
        /// Инициалы для аватара
        /// </summary>
        public string UserInitials => CurrentUser.Instance.Initials;

        /// <summary>
        /// Видимость пунктов меню для админа
        /// </summary>
        public Visibility IsAdminVisibility => CurrentUser.Instance.IsAdmin
            ? Visibility.Visible
            : Visibility.Collapsed;

        #endregion

        #region Commands

        public ICommand NavigateCommand { get; }
        public ICommand LogoutCommand { get; }

        #endregion

        public MainViewModel()
        {
            NavigateCommand = new RelayCommand(Navigate);
            LogoutCommand = new RelayCommand(_ => Logout());

            // По умолчанию открываем Dashboard
            Navigate("Dashboard");
        }

        #region Methods

        /// <summary>
        /// Навигация между страницами
        /// </summary>
        private void Navigate(object parameter)
        {
            string page = parameter as string;

            switch (page)
            {
                case "Dashboard":
                    CurrentView = new DashboardView();
                    break;

                case "Bookings":
                    MessageBox.Show(
                        "Страница 'Бронирования' в разработке",
                        "ПУЛЬС",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );
                    break;

                case "Spaces":
                    CurrentView = new SpacesView();
                    break;

                case "Clients":
                    MessageBox.Show(
                        "Страница 'Клиенты' в разработке",
                        "ПУЛЬС",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );
                    break;

                case "Reports":
                    MessageBox.Show(
                        "Страница 'Отчёты' в разработке",
                        "ПУЛЬС",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );
                    break;

                case "Settings":
                    if (CurrentUser.Instance.IsAdmin)
                    {
                        MessageBox.Show(
                            "Страница 'Настройки' в разработке",
                            "ПУЛЬС",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information
                        );
                    }
                    break;
            }
        }

        /// <summary>
        /// Выход из системы
        /// </summary>
        private void Logout()
        {
            var result = MessageBox.Show(
                "Вы уверены, что хотите выйти из системы?",
                "ПУЛЬС - Выход",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result == MessageBoxResult.Yes)
            {
                // Очищаем данные пользователя
                CurrentUser.Instance.Logout();

                // Открываем окно входа
                var loginWindow = new LoginWindow();
                loginWindow.Show();

                // Закрываем главное окно
                Application.Current.Windows
                    .OfType<MainWindow>()
                    .FirstOrDefault()
                    ?.Close();
            }
        }

        #endregion

        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        #endregion
    }
}