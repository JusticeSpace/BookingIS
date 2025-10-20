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
        private string _errorMessage;
        private bool _rememberMe;
        private Visibility _errorMessageVisibility = Visibility.Collapsed;

        #region Properties

        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public string Password { get; set; }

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

        public ICommand LoginCommand { get; }

        #endregion

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(
                async _ => await Login(),
                _ => CanLogin()
            );
        }

        private bool CanLogin()
        {
            return !string.IsNullOrWhiteSpace(Username) &&
                   !string.IsNullOrWhiteSpace(Password);
        }

        private async System.Threading.Tasks.Task Login()
        {
            try
            {
                ErrorMessage = string.Empty;

                using (var context = new CoworkingDBEntities())
                {
                    var user = await context.Users
                        .Include("Employee")
                        .Include("UserRole")
                        .FirstOrDefaultAsync(u => u.Username == Username);

                    if (user == null)
                    {
                        ErrorMessage = "❌ Неверный логин или пароль";
                        return;
                    }

                    if (user.IsActive.HasValue && !user.IsActive.Value)
                    {
                        ErrorMessage = "🚫 Учётная запись заблокирована";
                        return;
                    }

                    if (!PasswordService.VerifyPassword(Password, user.PasswordHash))
                    {
                        ErrorMessage = "❌ Неверный логин или пароль";
                        return;
                    }

                    // ✅ УСПЕШНЫЙ ВХОД
                    user.LastLoginDate = DateTime.Now;
                    await context.SaveChangesAsync();

                    CurrentUser.Instance.SetUser(user);

                    var mainWindow = new MainWindow();
                    mainWindow.Show();

                    Application.Current.Windows
                        .OfType<LoginWindow>()
                        .FirstOrDefault()
                        ?.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"💥 Ошибка подключения: {ex.Message}";
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}