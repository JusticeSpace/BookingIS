namespace CoworkingIS.Services
{
    /// <summary>
    /// Singleton для хранения текущего авторизованного пользователя
    /// </summary>
    public class CurrentUser
    {
        private static CurrentUser _instance;
        private static readonly object _lock = new object();

        public static CurrentUser Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new CurrentUser();
                        }
                    }
                }
                return _instance;
            }
        }

        /// <summary>
        /// Текущий пользователь (из EDMX: User или Users - проверьте!)
        /// </summary>
        public User User { get; private set; }

        /// <summary>
        /// ФИО пользователя
        /// </summary>
        public string FullName
        {
            get
            {
                if (User?.Employee != null)
                {
                    return $"{User.Employee.LastName} {User.Employee.FirstName}";
                }
                return "Пользователь";
            }
        }

        /// <summary>
        /// Инициалы для аватара
        /// </summary>
        public string Initials
        {
            get
            {
                if (User?.Employee != null)
                {
                    var firstName = User.Employee.FirstName;
                    var lastName = User.Employee.LastName;

                    if (!string.IsNullOrEmpty(firstName) && !string.IsNullOrEmpty(lastName))
                    {
                        return $"{firstName[0]}{lastName[0]}";
                    }
                }
                return "??";
            }
        }

        /// <summary>
        /// Название роли
        /// </summary>
        public string RoleName => User?.UserRole?.RoleName ?? "Неизвестная роль";

        /// <summary>
        /// Проверка прав доступа
        /// </summary>
        public bool IsAdmin => User?.UserRole?.RoleName == "Администратор";
        public bool IsManager => User?.UserRole?.RoleName == "Менеджер" || IsAdmin;
        public bool IsOperator => User?.UserRole?.RoleName == "Оператор" || IsManager;

        private CurrentUser() { }

        /// <summary>
        /// Установить текущего пользователя после входа
        /// </summary>
        public void SetUser(User user)
        {
            User = user;
        }

        /// <summary>
        /// Выход из системы
        /// </summary>
        public void Logout()
        {
            User = null;
        }
    }
}