using System;

namespace CoworkingIS.Services
{
    public class CurrentUser
    {
        private static CurrentUser _instance;
        private User _user;

        public static CurrentUser Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new CurrentUser();
                return _instance;
            }
        }

        public User User
        {
            get => _user;
            private set => _user = value;
        }

        private CurrentUser() { }

        public void SetUser(User user)
        {
            _user = user;
        }

        // ✅ ДОБАВИТЬ ЭТОТ МЕТОД
        public void ClearUser()
        {
            _user = null;
        }
    }
}