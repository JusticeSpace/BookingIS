using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.Entity;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using CoworkingIS.Commands;
using CoworkingIS.Services;

namespace CoworkingIS.ViewModels
{
    public class SettingsViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<EmployeeItem> _employees;
        private EmployeeItem _selectedEmployee;
        private EmployeeEditDto _editingEmployee;
        private bool _isSidePanelVisible;
        private bool _isSidePanelEditMode;
        private bool _isCreatingNew;
        private bool _isChangingPassword;
        private string _sidePanelTitle;
        private string _sidePanelSubtitle;

        // ════════════════════════════════════════════════════════════
        // СВОЙСТВА - ДАННЫЕ
        // ════════════════════════════════════════════════════════════
        public ObservableCollection<EmployeeItem> Employees
        {
            get => _employees;
            set
            {
                _employees = value;
                OnPropertyChanged();
                UpdateStatistics();
            }
        }

        public EmployeeItem SelectedEmployee
        {
            get => _selectedEmployee;
            set
            {
                _selectedEmployee = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public EmployeeEditDto EditingEmployee
        {
            get => _editingEmployee;
            set
            {
                _editingEmployee = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanShowDeleteButton));
                OnPropertyChanged(nameof(CanShowResetPasswordButton));
            }
        }

        // ════════════════════════════════════════════════════════════
        // СВОЙСТВА - SIDE PANEL
        // ════════════════════════════════════════════════════════════
        public bool IsSidePanelVisible
        {
            get => _isSidePanelVisible;
            set
            {
                _isSidePanelVisible = value;
                OnPropertyChanged();
            }
        }

        public bool IsSidePanelEditMode
        {
            get => _isSidePanelEditMode;
            set
            {
                _isSidePanelEditMode = value;
                OnPropertyChanged();
            }
        }

        public bool IsCreatingNew
        {
            get => _isCreatingNew;
            set
            {
                _isCreatingNew = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanShowDeleteButton));
                OnPropertyChanged(nameof(CanShowResetPasswordButton));
            }
        }

        public bool IsChangingPassword
        {
            get => _isChangingPassword;
            set
            {
                _isChangingPassword = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanShowDeleteButton));
                OnPropertyChanged(nameof(CanShowResetPasswordButton));
            }
        }

        public string SidePanelTitle
        {
            get => _sidePanelTitle;
            set
            {
                _sidePanelTitle = value;
                OnPropertyChanged();
            }
        }

        public string SidePanelSubtitle
        {
            get => _sidePanelSubtitle;
            set
            {
                _sidePanelSubtitle = value;
                OnPropertyChanged();
            }
        }

        // ════════════════════════════════════════════════════════════
        // ПРАВА ДОСТУПА (все функции только для Admin)
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Базовая проверка: может ли пользователь управлять сотрудниками
        /// </summary>
        public bool CanManageEmployees => CurrentUser.Instance.CanManageSystem;

        /// <summary>
        /// Видимость кнопки создания сотрудника
        /// </summary>
        public bool CanCreateEmployees => CurrentUser.Instance.CanManageSystem;

        /// <summary>
        /// Может ли удалять (проверка + не в режиме создания + не в режиме смены пароля)
        /// </summary>
        public bool CanShowDeleteButton => !IsCreatingNew && EditingEmployee != null && !IsChangingPassword && CanManageEmployees;

        /// <summary>
        /// Видимость кнопки смены пароля (не в режиме создания)
        /// </summary>
        public bool CanShowResetPasswordButton => !IsCreatingNew && EditingEmployee != null && !IsChangingPassword && CanManageEmployees;

        // Пароль (приходит из code-behind)
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }

        // ════════════════════════════════════════════════════════════
        // СТАТИСТИКА
        // ════════════════════════════════════════════════════════════
        private int _totalCount;
        private int _adminCount;
        private int _activeCount;

        public int TotalCount
        {
            get => _totalCount;
            set { _totalCount = value; OnPropertyChanged(); }
        }

        public int AdminCount
        {
            get => _adminCount;
            set { _adminCount = value; OnPropertyChanged(); }
        }

        public int ActiveCount
        {
            get => _activeCount;
            set { _activeCount = value; OnPropertyChanged(); }
        }

        // ════════════════════════════════════════════════════════════
        // РОЛИ ДЛЯ COMBOBOX
        // ════════════════════════════════════════════════════════════
        public List<RoleItem> Roles { get; set; }

        // ════════════════════════════════════════════════════════════
        // КОМАНДЫ
        // ════════════════════════════════════════════════════════════
        public ICommand OpenCreatePanelCommand { get; }
        public ICommand OpenEditPanelCommand { get; }
        public ICommand SaveEmployeeCommand { get; }
        public ICommand DeactivateEmployeeCommand { get; }
        public ICommand ResetPasswordCommand { get; }
        public ICommand CloseSidePanelCommand { get; }
        public ICommand ActivateEmployeeCommand { get; }
        public ICommand DeleteEmployeeCommand { get; }

        // ════════════════════════════════════════════════════════════
        // КОНСТРУКТОР
        // ════════════════════════════════════════════════════════════
        public SettingsViewModel()
        {
            // ✅ ИСПРАВЛЕНО: доступ ТОЛЬКО для Administrator
            if (!CurrentUser.Instance.CanManageSystem)
            {
                MessageBox.Show(
                    "Доступ запрещён.\n\n" +
                    "Управление сотрудниками доступно только для роли Administrator.\n\n" +
                    "Это системная функция, не относящаяся к бизнес-процессам.",
                    "Ошибка доступа",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Инициализация ролей
            Roles = new List<RoleItem>
            {
                new RoleItem { Id = 1, Name = "Administrator" },
                new RoleItem { Id = 2, Name = "Manager" },
                new RoleItem { Id = 3, Name = "Operator" }
            };

            // Инициализация команд
            OpenCreatePanelCommand = new RelayCommand(OpenCreatePanel);
            OpenEditPanelCommand = new RelayCommand<EmployeeItem>(OpenEditPanel);
            SaveEmployeeCommand = new RelayCommand(SaveEmployee);
            DeactivateEmployeeCommand = new RelayCommand<EmployeeItem>(DeactivateEmployee);
            ActivateEmployeeCommand = new RelayCommand<EmployeeItem>(ActivateEmployee);
            DeleteEmployeeCommand = new RelayCommand<EmployeeItem>(DeleteEmployee);
            ResetPasswordCommand = new RelayCommand(OpenPasswordChangePanel);
            CloseSidePanelCommand = new RelayCommand(CloseSidePanel);

            // Загрузка данных
            LoadEmployees();
        }

        // ════════════════════════════════════════════════════════════
        // ЗАГРУЗКА ДАННЫХ
        // ════════════════════════════════════════════════════════════
        private void LoadEmployees()
        {
            try
            {
                using (var db = new CoworkingDBEntities())
                {
                    var users = db.Users
                        .Include(u => u.Employee)
                        .Include(u => u.UserRole)
                        .Where(u => u.Employee != null)
                        .ToList();

                    var list = users.Select(u => new EmployeeItem
                    {
                        UserID = u.UserID,
                        EmployeeID = u.EmployeeID,
                        FirstName = u.Employee.FirstName,
                        LastName = u.Employee.LastName,
                        Email = u.Employee.Email,
                        Phone = u.Employee.Phone,
                        Position = u.Employee.Position,
                        RoleID = u.RoleID,
                        RoleName = u.UserRole != null ? u.UserRole.RoleName : "Неизвестно",
                        Username = u.Username,
                        IsActive = u.IsActive.GetValueOrDefault()
                    }).ToList();

                    Employees = new ObservableCollection<EmployeeItem>(list);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки сотрудников:\n{ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateStatistics()
        {
            if (Employees == null) return;

            TotalCount = Employees.Count;
            AdminCount = Employees.Count(e => e.RoleID == 1 && e.IsActive);
            ActiveCount = Employees.Count(e => e.IsActive);
        }

        // ════════════════════════════════════════════════════════════
        // ОТКРЫТИЕ ПАНЕЛИ СОЗДАНИЯ
        // ════════════════════════════════════════════════════════════
        private void OpenCreatePanel()
        {
            if (!CanManageEmployees)
            {
                MessageBox.Show("У вас нет прав для создания сотрудников.", "Доступ запрещён",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            EditingEmployee = new EmployeeEditDto
            {
                RoleID = 3, // По умолчанию Operator
                IsActive = true
            };

            IsCreatingNew = true;
            IsChangingPassword = false;
            IsSidePanelEditMode = true;
            SidePanelTitle = "➕ Новый сотрудник";
            SidePanelSubtitle = "Создание учётной записи";
            IsSidePanelVisible = true;
        }

        // ════════════════════════════════════════════════════════════
        // ОТКРЫТИЕ ПАНЕЛИ РЕДАКТИРОВАНИЯ
        // ════════════════════════════════════════════════════════════
        private void OpenEditPanel(EmployeeItem employee)
        {
            if (employee == null) return;

            EditingEmployee = new EmployeeEditDto
            {
                UserID = employee.UserID,
                EmployeeID = employee.EmployeeID,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                Phone = employee.Phone,
                Position = employee.Position,
                Username = employee.Username,
                RoleID = employee.RoleID,
                IsActive = employee.IsActive
            };

            IsCreatingNew = false;
            IsChangingPassword = false;
            IsSidePanelEditMode = true;
            SidePanelTitle = "✏️ Редактирование сотрудника";
            SidePanelSubtitle = employee.FullName;
            IsSidePanelVisible = true;
        }

        // ════════════════════════════════════════════════════════════
        // ОТКРЫТИЕ ПАНЕЛИ СМЕНЫ ПАРОЛЯ
        // ════════════════════════════════════════════════════════════
        private void OpenPasswordChangePanel()
        {
            if (EditingEmployee == null || IsCreatingNew) return;

            if (!CanManageEmployees)
            {
                MessageBox.Show("У вас нет прав для смены паролей.", "Доступ запрещён",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            IsChangingPassword = true;
            SidePanelTitle = "🔒 Смена пароля";
            SidePanelSubtitle = EditingEmployee.FullName;
        }

        // ════════════════════════════════════════════════════════════
        // СОХРАНЕНИЕ СОТРУДНИКА
        // ════════════════════════════════════════════════════════════
        private void SaveEmployee()
        {
            if (EditingEmployee == null) return;

            // Если режим смены пароля
            if (IsChangingPassword)
            {
                SavePasswordChange();
                return;
            }

            // Валидация
            if (string.IsNullOrWhiteSpace(EditingEmployee.FirstName))
            {
                MessageBox.Show("Введите имя.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(EditingEmployee.LastName))
            {
                MessageBox.Show("Введите фамилию.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(EditingEmployee.Username))
            {
                MessageBox.Show("Введите логин.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (IsCreatingNew && string.IsNullOrWhiteSpace(NewPassword))
            {
                MessageBox.Show("Введите пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (IsCreatingNew && NewPassword.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var db = new CoworkingDBEntities())
                {
                    if (IsCreatingNew)
                    {
                        // ════════════════════════════════════════════
                        // СОЗДАНИЕ НОВОГО СОТРУДНИКА
                        // ════════════════════════════════════════════

                        // Проверка уникальности Username
                        if (db.Users.Any(u => u.Username == EditingEmployee.Username))
                        {
                            MessageBox.Show(
                                $"Логин '{EditingEmployee.Username}' уже занят.",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                            return;
                        }

                        // Создаём Employee
                        var employee = new Employee
                        {
                            FirstName = EditingEmployee.FirstName.Trim(),
                            LastName = EditingEmployee.LastName.Trim(),
                            Email = EditingEmployee.Email?.Trim(),
                            Phone = EditingEmployee.Phone?.Trim(),
                            Position = EditingEmployee.Position?.Trim(),
                            IsActive = true
                        };

                        db.Employees.Add(employee);
                        db.SaveChanges();

                        // Создаём User
                        var user = new User
                        {
                            Username = EditingEmployee.Username.Trim(),
                            PasswordHash = PasswordService.HashPassword(NewPassword),
                            EmployeeID = employee.EmployeeID,
                            RoleID = EditingEmployee.RoleID,
                            IsActive = true,
                            CreatedDate = DateTime.Now
                        };

                        db.Users.Add(user);
                        db.SaveChanges();

                        MessageBox.Show(
                            $"Сотрудник '{employee.LastName} {employee.FirstName}' успешно добавлен.",
                            "Успех",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
                    }
                    else
                    {
                        // ════════════════════════════════════════════
                        // РЕДАКТИРОВАНИЕ СУЩЕСТВУЮЩЕГО
                        // ════════════════════════════════════════════

                        var employee = db.Employees.Find(EditingEmployee.EmployeeID);
                        var user = db.Users.Find(EditingEmployee.UserID);

                        if (employee == null || user == null)
                        {
                            MessageBox.Show("Сотрудник не найден.", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        // Обновляем Employee
                        employee.FirstName = EditingEmployee.FirstName.Trim();
                        employee.LastName = EditingEmployee.LastName.Trim();
                        employee.Email = EditingEmployee.Email?.Trim();
                        employee.Phone = EditingEmployee.Phone?.Trim();
                        employee.Position = EditingEmployee.Position?.Trim();

                        // Проверка смены роли
                        if (user.RoleID != EditingEmployee.RoleID)
                        {
                            // Проверка: не последний ли админ
                            if (user.UserID == CurrentUser.Instance.UserID && EditingEmployee.RoleID != 1)
                            {
                                int adminCount = db.Users.Count(u => u.RoleID == 1 && u.IsActive == true);
                                if (adminCount <= 1)
                                {
                                    MessageBox.Show(
                                        "Нельзя изменить роль последнего администратора.",
                                        "Ошибка",
                                        MessageBoxButton.OK,
                                        MessageBoxImage.Warning);
                                    return;
                                }
                            }

                            user.RoleID = EditingEmployee.RoleID;
                        }

                        db.SaveChanges();

                        MessageBox.Show("Данные сотрудника обновлены.", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }

                    LoadEmployees();
                    CloseSidePanel();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения:\n{ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        // СОХРАНЕНИЕ СМЕНЫ ПАРОЛЯ
        // ════════════════════════════════════════════════════════════
        private void SavePasswordChange()
        {
            if (string.IsNullOrWhiteSpace(NewPassword))
            {
                MessageBox.Show("Введите новый пароль.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (NewPassword.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (NewPassword != ConfirmPassword)
            {
                MessageBox.Show("Пароли не совпадают.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var db = new CoworkingDBEntities())
                {
                    var user = db.Users.Find(EditingEmployee.UserID);
                    if (user == null)
                    {
                        MessageBox.Show("Пользователь не найден.", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    user.PasswordHash = PasswordService.HashPassword(NewPassword);
                    db.SaveChanges();

                    MessageBox.Show(
                        $"Пароль для '{EditingEmployee.FullName}' успешно изменён.",
                        "Успех",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    // Возвращаемся в режим редактирования
                    IsChangingPassword = false;
                    SidePanelTitle = "✏️ Редактирование сотрудника";
                    SidePanelSubtitle = EditingEmployee.FullName;
                    NewPassword = null;
                    ConfirmPassword = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка смены пароля:\n{ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        // ДЕАКТИВАЦИЯ
        // ════════════════════════════════════════════════════════════
        private void DeactivateEmployee(EmployeeItem employee)
        {
            if (employee == null) return;

            // Проверка: нельзя деактивировать себя, если ты последний админ
            if (employee.UserID == CurrentUser.Instance.UserID)
            {
                try
                {
                    using (var db = new CoworkingDBEntities())
                    {
                        int adminCount = db.Users.Count(u => u.RoleID == 1 && u.IsActive == true);
                        if (adminCount <= 1)
                        {
                            MessageBox.Show(
                                "Нельзя деактивировать последнего администратора.",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                            return;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка проверки:\n{ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            var result = MessageBox.Show(
                $"Деактивировать пользователя '{employee.FullName}'?\n\n" +
                "Это действие временное и обратимое:\n" +
                "• Вход в систему будет заблокирован\n" +
                "• Все данные сохранятся\n" +
                "• Можно активировать снова в любой момент",
                "Деактивация сотрудника",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    using (var db = new CoworkingDBEntities())
                    {
                        var user = db.Users.Find(employee.UserID);
                        if (user == null)
                        {
                            MessageBox.Show("Пользователь не найден.", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        user.IsActive = false;
                        db.SaveChanges();

                        MessageBox.Show(
                            $"Пользователь '{employee.FullName}' деактивирован.",
                            "Успех",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

                        LoadEmployees();
                        CloseSidePanel();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка деактивации:\n{ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // ════════════════════════════════════════════════════════════
        // АКТИВАЦИЯ
        // ════════════════════════════════════════════════════════════
        private void ActivateEmployee(EmployeeItem employee)
        {
            if (employee == null) return;

            var result = MessageBox.Show(
                $"Активировать пользователя '{employee.FullName}'?\n\n" +
                "Доступ к системе будет восстановлен.",
                "Активация сотрудника",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    using (var db = new CoworkingDBEntities())
                    {
                        var user = db.Users.Find(employee.UserID);
                        if (user == null)
                        {
                            MessageBox.Show("Пользователь не найден.", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        user.IsActive = true;
                        db.SaveChanges();

                        MessageBox.Show(
                            $"Пользователь '{employee.FullName}' активирован.",
                            "Успех",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

                        LoadEmployees();
                        CloseSidePanel();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка активации:\n{ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // ════════════════════════════════════════════════════════════
        // УДАЛЕНИЕ
        // ════════════════════════════════════════════════════════════
        private void DeleteEmployee(EmployeeItem employee)
        {
            if (employee == null) return;

            // Проверка: нельзя удалить себя
            if (employee.UserID == CurrentUser.Instance.UserID)
            {
                MessageBox.Show(
                    "Нельзя удалить самого себя.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Проверка: последний админ
            if (employee.RoleID == 1)
            {
                try
                {
                    using (var db = new CoworkingDBEntities())
                    {
                        int adminCount = db.Users.Count(u => u.RoleID == 1);
                        if (adminCount <= 1)
                        {
                            MessageBox.Show(
                                "Нельзя удалить последнего администратора.",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                            return;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка проверки:\n{ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            try
            {
                using (var db = new CoworkingDBEntities())
                {
                    var user = db.Users.Find(employee.UserID);
                    if (user == null)
                    {
                        MessageBox.Show("Пользователь не найден.", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    // Проверка связанных записей
                    int bookingsCount = db.Bookings.Count(b =>
                        b.CreatedByUserID == user.UserID ||
                        b.ModifiedByUserID == user.UserID);

                    if (bookingsCount > 0)
                    {
                        var result = MessageBox.Show(
                            $"Пользователь '{employee.FullName}' связан с {bookingsCount} бронированиями.\n\n" +
                            "❌ Физическое удаление невозможно (нарушит целостность данных).\n\n" +
                            "Вместо этого рекомендуется ДЕАКТИВАЦИЯ:\n" +
                            "• История операций сохранится\n" +
                            "• Отчёты останутся корректными\n" +
                            "• Доступ будет заблокирован\n\n" +
                            "Деактивировать пользователя?",
                            "Удаление невозможно",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Warning);

                        if (result == MessageBoxResult.Yes)
                        {
                            user.IsActive = false;
                            db.SaveChanges();

                            MessageBox.Show(
                                $"Пользователь '{employee.FullName}' деактивирован.",
                                "Деактивирован",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);

                            LoadEmployees();
                            CloseSidePanel();
                        }
                    }
                    else
                    {
                        // Можно безопасно удалить
                        var result = MessageBox.Show(
                            $"⚠️ УДАЛИТЬ сотрудника '{employee.FullName}' навсегда?\n\n" +
                            "ЭТО ДЕЙСТВИЕ НЕОБРАТИМО!\n\n" +
                            "Будут удалены:\n" +
                            "• Учётная запись\n" +
                            "• Запись о сотруднике\n\n" +
                            "У пользователя нет связанных бронирований.",
                            "Удаление сотрудника",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Exclamation);

                        if (result == MessageBoxResult.Yes)
                        {
                            var confirmResult = MessageBox.Show(
                                "Вы точно уверены? Это нельзя отменить.",
                                "Последнее предупреждение",
                                MessageBoxButton.YesNo,
                                MessageBoxImage.Stop);

                            if (confirmResult == MessageBoxResult.Yes)
                            {
                                var employeeToDelete = db.Employees.Find(employee.EmployeeID);

                                db.Users.Remove(user);
                                if (employeeToDelete != null)
                                {
                                    db.Employees.Remove(employeeToDelete);
                                }

                                db.SaveChanges();

                                MessageBox.Show(
                                    $"Сотрудник '{employee.FullName}' удалён из системы.",
                                    "Удалено",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Information);

                                LoadEmployees();
                                CloseSidePanel();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления:\n{ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ════════════════════════════════════════════════════════════
        // ЗАКРЫТИЕ ПАНЕЛИ
        // ════════════════════════════════════════════════════════════
        private void CloseSidePanel()
        {
            IsSidePanelVisible = false;
            EditingEmployee = null;
            IsCreatingNew = false;
            IsChangingPassword = false;
            IsSidePanelEditMode = false;
            NewPassword = null;
            ConfirmPassword = null;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    // ════════════════════════════════════════════════════════════
    // DTO ДЛЯ ОТОБРАЖЕНИЯ В DATAGRID
    // ════════════════════════════════════════════════════════════
    public class EmployeeItem
    {
        public int UserID { get; set; }
        public int EmployeeID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName => $"{LastName} {FirstName}".Trim();
        public string Initials
        {
            get
            {
                var f = FirstName ?? "";
                var l = LastName ?? "";
                if (!string.IsNullOrEmpty(f) && !string.IsNullOrEmpty(l))
                    return $"{l[0]}{f[0]}".ToUpper();
                return "??";
            }
        }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Position { get; set; }
        public int RoleID { get; set; }
        public string RoleName { get; set; }
        public string Username { get; set; }
        public bool IsActive { get; set; }
    }

    // ════════════════════════════════════════════════════════════
    // DTO ДЛЯ РЕДАКТИРОВАНИЯ В SIDE PANEL
    // ════════════════════════════════════════════════════════════
    public class EmployeeEditDto
    {
        public int UserID { get; set; }
        public int EmployeeID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName => $"{LastName} {FirstName}".Trim();
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Position { get; set; }
        public string Username { get; set; }
        public int RoleID { get; set; }
        public bool IsActive { get; set; }
    }

    // ════════════════════════════════════════════════════════════
    // РОЛИ ДЛЯ COMBOBOX
    // ════════════════════════════════════════════════════════════
    public class RoleItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}