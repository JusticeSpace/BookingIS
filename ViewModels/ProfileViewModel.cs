using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using CoworkingIS.Commands;
using CoworkingIS.Services;

namespace CoworkingIS.ViewModels
{
    public class ProfileViewModel : INotifyPropertyChanged
    {
        private string _email;
        private string _phone;
        private string _position;
        private bool _isSaving;
        private bool _isEmailValid;

        public string FullName => CurrentUser.Instance.FullName;
        public string Initials => CurrentUser.Instance.Initials;
        public string RoleName => CurrentUser.Instance.RoleName;
        public string Username => CurrentUser.Instance.User?.Username ?? "";
        public DateTime? CreatedDate => CurrentUser.Instance.User?.CreatedDate;
        public DateTime? LastLoginDate => CurrentUser.Instance.User?.LastLoginDate;

        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged();
                ValidateEmail();
            }
        }

        public string Phone
        {
            get => _phone;
            set
            {
                _phone = value;
                OnPropertyChanged();
            }
        }

        public string Position
        {
            get => _position;
            set
            {
                _position = value;
                OnPropertyChanged();
            }
        }

        public bool IsSaving
        {
            get => _isSaving;
            set
            {
                _isSaving = value;
                OnPropertyChanged();
            }
        }

        public bool IsEmailValid
        {
            get => _isEmailValid;
            set
            {
                _isEmailValid = value;
                OnPropertyChanged();
            }
        }

        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }

        public ICommand SaveCommand { get; }

        public ProfileViewModel()
        {
            SaveCommand = new RelayCommand(async () => await SaveAsync());
            LoadData();
        }

        private void LoadData()
        {
            Email = CurrentUser.Instance.Email;
            Phone = CurrentUser.Instance.Phone;
            Position = CurrentUser.Instance.Position;
        }

        private void ValidateEmail()
        {
            if (string.IsNullOrWhiteSpace(Email))
            {
                IsEmailValid = false;
                return;
            }

            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            IsEmailValid = emailRegex.IsMatch(Email);
        }

        private async Task SaveAsync()
        {
            IsSaving = true;

            try
            {
                await Task.Run(() =>
                {
                    using (var db = new CoworkingDBEntities())
                    {
                        var user = db.Users.Find(CurrentUser.Instance.UserID);
                        if (user == null || user.Employee == null)
                        {
                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                MessageBox.Show("Ошибка загрузки данных пользователя.", "Ошибка",
                                    MessageBoxButton.OK, MessageBoxImage.Error);
                            });
                            return;
                        }

                        // Валидация email
                        if (!string.IsNullOrWhiteSpace(Email) && !IsEmailValid)
                        {
                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                MessageBox.Show("Неверный формат email.", "Ошибка",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                            });
                            return;
                        }

                        // Обновляем данные сотрудника
                        user.Employee.Email = Email?.Trim();
                        user.Employee.Phone = Phone?.Trim();
                        user.Employee.Position = Position?.Trim();

                        // Смена пароля (опционально)
                        if (!string.IsNullOrWhiteSpace(NewPassword))
                        {
                            if (NewPassword.Length < 6)
                            {
                                Application.Current.Dispatcher.Invoke(() =>
                                {
                                    MessageBox.Show("Пароль должен содержать минимум 6 символов.", "Ошибка",
                                        MessageBoxButton.OK, MessageBoxImage.Warning);
                                });
                                return;
                            }

                            if (NewPassword != ConfirmPassword)
                            {
                                Application.Current.Dispatcher.Invoke(() =>
                                {
                                    MessageBox.Show("Пароли не совпадают.", "Ошибка",
                                        MessageBoxButton.OK, MessageBoxImage.Warning);
                                });
                                return;
                            }

                            user.PasswordHash = PasswordService.HashPassword(NewPassword);
                        }

                        db.SaveChanges();

                        // Обновляем CurrentUser
                        CurrentUser.Instance.SetUser(user);

                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            MessageBox.Show("✅ Профиль успешно обновлён!", "Успех",
                                MessageBoxButton.OK, MessageBoxImage.Information);

                            // Закрываем окно
                            Application.Current.Windows.OfType<Views.ProfileView>().FirstOrDefault()?.Close();
                        });
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsSaving = false;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}