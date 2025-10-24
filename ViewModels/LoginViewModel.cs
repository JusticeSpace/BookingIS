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

                var result = await AuthService.LoginAsync(Username, Password);

                if (result.Success)
                {
                    ErrorMessage = string.Empty;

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
                else
                {
                    ErrorMessage = result.ErrorMessage;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"💥 ОШИБКА: {ex.Message}");
                ErrorMessage = "💥 Неизвестная ошибка";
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