using System;
using System.Windows;

namespace CoworkingIS.Services
{
    /// <summary>
    /// Синглтон для управления текущим пользователем и его правами
    /// </summary>
    public class CurrentUser
    {
        private static CurrentUser _instance;
        private static readonly object _lock = new object();
        private User _user;

        // ════════════════════════════════════════════════════════════
        // СИНГЛТОН
        // ════════════════════════════════════════════════════════════
        public static CurrentUser Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null) _instance = new CurrentUser();
                    }
                }
                return _instance;
            }
        }

        private CurrentUser() { }

        // ════════════════════════════════════════════════════════════
        // ОСНОВНЫЕ СВОЙСТВА
        // ════════════════════════════════════════════════════════════
        public User User => _user;

        public void SetUser(User user)
        {
            _user = user ?? throw new ArgumentNullException(nameof(user));
        }

        public void ClearUser() => _user = null;

        // ════════════════════════════════════════════════════════════
        // РОЛИ (по RoleID из БД)
        // ════════════════════════════════════════════════════════════
        public bool IsAdministrator => _user?.RoleID == 1;
        public bool IsManager => _user?.RoleID == 2;
        public bool IsOperator => _user?.RoleID == 3;

        // ════════════════════════════════════════════════════════════
        // ПРАВА (business logic)
        // ════════════════════════════════════════════════════════════

        /// <summary>Может управлять бизнес-данными (клиенты/помещения/отчёты)</summary>
        public bool CanManageBusinessData => IsAdministrator || IsManager;

        /// <summary>Может управлять системой (сотрудники/роли/настройки)</summary>
        public bool CanManageSystem => IsAdministrator;

        /// <summary>Может редактировать записи</summary>
        public bool CanEdit => IsAdministrator || IsManager;

        /// <summary>Может удалять записи</summary>
        public bool CanDelete => IsAdministrator || IsManager;

        /// <summary>Может создавать записи (все авторизованные)</summary>
        public bool CanCreate => _user != null;

        // ════════════════════════════════════════════════════════════
        // VISIBILITY ДЛЯ XAML BINDINGS
        // ════════════════════════════════════════════════════════════
        public Visibility AdminVisibility => IsAdministrator
            ? Visibility.Visible : Visibility.Collapsed;

        public Visibility ManagerVisibility => CanManageBusinessData
            ? Visibility.Visible : Visibility.Collapsed;

        public Visibility EditVisibility => CanEdit
            ? Visibility.Visible : Visibility.Collapsed;

        public Visibility DeleteVisibility => CanDelete
            ? Visibility.Visible : Visibility.Collapsed;

        // ════════════════════════════════════════════════════════════
        // ИНФОРМАЦИЯ О ПОЛЬЗОВАТЕЛЕ
        // ════════════════════════════════════════════════════════════

        /// <summary>Полное имя (Фамилия Имя)</summary>
        public string FullName
        {
            get
            {
                if (_user?.Employee != null)
                {
                    var first = _user.Employee.FirstName ?? "";
                    var last = _user.Employee.LastName ?? "";
                    var full = $"{last} {first}".Trim();
                    if (!string.IsNullOrEmpty(full)) return full;
                }
                return _user?.Username ?? "Гость";
            }
        }

        /// <summary>Название роли</summary>
        public string RoleName => _user?.UserRole?.RoleName ?? "Неизвестно";

        /// <summary>Инициалы (ФИ)</summary>
        public string Initials
        {
            get
            {
                if (_user?.Employee != null)
                {
                    var f = _user.Employee.FirstName ?? "";
                    var l = _user.Employee.LastName ?? "";
                    if (!string.IsNullOrEmpty(f) && !string.IsNullOrEmpty(l))
                        return $"{l[0]}{f[0]}".ToUpper();
                }

                if (!string.IsNullOrEmpty(_user?.Username))
                    return _user.Username.Substring(0, Math.Min(2, _user.Username.Length)).ToUpper();

                return "??";
            }
        }

        /// <summary>Email сотрудника</summary>
        public string Email => _user?.Employee?.Email ?? "";

        /// <summary>Телефон сотрудника</summary>
        public string Phone => _user?.Employee?.Phone ?? "";

        /// <summary>Должность</summary>
        public string Position => _user?.Employee?.Position ?? "";

        /// <summary>ID сотрудника</summary>
        public int? EmployeeID => _user?.EmployeeID;

        /// <summary>ID пользователя</summary>
        public int? UserID => _user?.UserID;

        // ════════════════════════════════════════════════════════════
        // ПРОВЕРКА АВТОРИЗАЦИИ
        // ════════════════════════════════════════════════════════════

        /// <summary>Пользователь авторизован?</summary>
        public bool IsAuthenticated => _user != null;

        /// <summary>Аккаунт активен?</summary>
        public bool IsActive => _user?.IsActive ?? false;
    }
}