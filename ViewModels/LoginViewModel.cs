using System;
using System.ComponentModel;
using System.Data.Entity;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using CoworkingIS.Commands;
using CoworkingIS.Services;
using CoworkingIS.Views;

namespace CoworkingIS.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private string _username;
        private string _password;
        private string _errorMessage;
        private bool _rememberMe;
        private bool _isLoading;
        private bool _isPasswordVisible;
        private Visibility _errorMessageVisibility = Visibility.Collapsed;

        #region Properties

        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged();
                ClearError();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
                ClearError();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
                ErrorMessageVisibility = string.IsNullOrEmpty(value)
                    ? Visibility.Collapsed
                    : Visibility.Visible;
            }
        }

        public Visibility ErrorMessageVisibility
        {
            get => _errorMessageVisibility;
            set { _errorMessageVisibility = value; OnPropertyChanged(); }
        }

        public bool RememberMe
        {
            get => _rememberMe;
            set { _rememberMe = value; OnPropertyChanged(); }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public bool IsPasswordVisible
        {
            get => _isPasswordVisible;
            set
            {
                _isPasswordVisible = value;
                OnPropertyChanged();
            }
        }

        public ICommand LoginCommand { get; }
        public ICommand TogglePasswordVisibilityCommand { get; }

        #endregion

        public LoginViewModel()
        {
            // ✅ ИСПРАВЛЕНО: убраны лямбды с "_"
            LoginCommand = new RelayCommand(
                async () => await Login(),
                () => CanLogin()
            );

            TogglePasswordVisibilityCommand = new RelayCommand(
                () => IsPasswordVisible = !IsPasswordVisible
            );
        }

        private bool CanLogin()
        {
            return !string.IsNullOrWhiteSpace(Username) &&
                   !string.IsNullOrWhiteSpace(Password) &&
                   !IsLoading;
        }

        private void ClearError()
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ErrorMessage = string.Empty;
            }
        }

        private async System.Threading.Tasks.Task Login()
        {
            try
            {
                IsLoading = true;

                // ✅ ОТЛАДКА
                System.Diagnostics.Debug.WriteLine($"=== ПОПЫТКА ВХОДА ===");
                System.Diagnostics.Debug.WriteLine($"Логин: {Username}");
                System.Diagnostics.Debug.WriteLine($"Пароль: {Password}");
                System.Diagnostics.Debug.WriteLine($"Длина пароля: {Password?.Length ?? 0}");

                using (var context = new CoworkingDBEntities())
                {
                    // Проверка подключения
                    if (!context.Database.Exists())
                    {
                        ErrorMessage = "💥 База данных не найдена!";
                        MessageBox.Show("База данных не найдена. Проверьте строку подключения в App.config",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    // Загружаем пользователя
                    var user = await context.Users
                        .Include(u => u.Employee)
                        .Include(u => u.UserRole)
                        .FirstOrDefaultAsync(u => u.Username == Username);

                    System.Diagnostics.Debug.WriteLine($"Пользователь найден: {user != null}");

                    // ❌ ПОЛЬЗОВАТЕЛЬ НЕ НАЙДЕН
                    if (user == null)
                    {
                        System.Diagnostics.Debug.WriteLine($"❌ Пользователь '{Username}' НЕ НАЙДЕН");
                        ErrorMessage = "❌ Пользователь с таким логином не найден";
                        return;
                    }

                    System.Diagnostics.Debug.WriteLine($"✅ Найден: {user.Username}");
                    System.Diagnostics.Debug.WriteLine($"Хеш из БД: {user.PasswordHash}");
                    System.Diagnostics.Debug.WriteLine($"Длина хеша: {user.PasswordHash?.Length ?? 0}");

                    // ❌ УЧЁТНАЯ ЗАПИСЬ ЗАБЛОКИРОВАНА
                    if (user.IsActive.HasValue && !user.IsActive.Value)
                    {
                        System.Diagnostics.Debug.WriteLine($"🚫 Учётная запись заблокирована");
                        ErrorMessage = "🚫 Учётная запись заблокирована";
                        return;
                    }

                    // ❌ ПРОВЕРКА ПАРОЛЯ
                    bool isPasswordValid = PasswordService.VerifyPassword(Password, user.PasswordHash);

                    System.Diagnostics.Debug.WriteLine($"Результат проверки: {isPasswordValid}");

                    if (!isPasswordValid)
                    {
                        ErrorMessage = "❌ Неверный пароль";
                        return;
                    }

                    // ✅ УСПЕШНЫЙ ВХОД
                    System.Diagnostics.Debug.WriteLine($"✅ УСПЕШНЫЙ ВХОД!");
                    ErrorMessage = string.Empty;

                    user.LastLoginDate = DateTime.Now;
                    await context.SaveChangesAsync();

                    CurrentUser.Instance.SetUser(user);

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        var mainWindow = new MainWindow();
                        mainWindow.Show();

                        Application.Current.Windows
                            .OfType<LoginWindow>()
                            .FirstOrDefault()
                            ?.Close();
                    });
                }
            }
            catch (System.Data.Entity.Core.EntityException dbEx)
            {
                System.Diagnostics.Debug.WriteLine($"💥 ОШИБКА БД: {dbEx.Message}");
                ErrorMessage = "💥 Ошибка подключения к БД";
                MessageBox.Show(
                    $"Ошибка подключения к базе данных:\n\n{dbEx.Message}",
                    "Ошибка БД",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"💥 ОШИБКА: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                ErrorMessage = "💥 Неизвестная ошибка";
                MessageBox.Show(
                    $"Ошибка:\n\n{ex.Message}\n\nInner: {ex.InnerException?.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
            finally
            {
                IsLoading = false;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}