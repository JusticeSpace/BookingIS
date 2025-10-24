using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace CoworkingIS.Services
{
    /// <summary>
    /// Сервис для централизации логики авторизации
    /// </summary>
    public static class AuthService
    {
        /// <summary>
        /// Асинхронный вход в систему
        /// </summary>
        /// <returns>true если успешно, false если ошибка</returns>
        public static async Task<LoginResult> LoginAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return new LoginResult { Success = false, ErrorMessage = "Логин и пароль не могут быть пустыми" };

            try
            {
                using (var db = new CoworkingDBEntities())
                {
                    // Загружаем пользователя с навигациями
                    var user = await db.Users
                        .Include(u => u.Employee)
                        .Include(u => u.UserRole)
                        .FirstOrDefaultAsync(u => u.Username == username);

                    // Пользователь не найден
                    if (user == null)
                        return new LoginResult { Success = false, ErrorMessage = "❌ Пользователь не найден" };

                    // Аккаунт заблокирован
                    if (user.IsActive.HasValue && !user.IsActive.Value)
                        return new LoginResult { Success = false, ErrorMessage = "🚫 Учётная запись заблокирована" };

                    // Проверка пароля
                    if (!PasswordService.VerifyPassword(password, user.PasswordHash))
                        return new LoginResult { Success = false, ErrorMessage = "❌ Неверный пароль" };

                    // ✅ Успешный вход
                    user.LastLoginDate = DateTime.Now;
                    await db.SaveChangesAsync();

                    // Устанавливаем текущего пользователя
                    CurrentUser.Instance.SetUser(user);

                    return new LoginResult { Success = true, User = user };
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AuthService] Ошибка: {ex.Message}");
                return new LoginResult
                {
                    Success = false,
                    ErrorMessage = "💥 Ошибка подключения к базе данных"
                };
            }
        }

        /// <summary>
        /// Выход из системы
        /// </summary>
        public static void Logout()
        {
            CurrentUser.Instance.ClearUser();
        }
    }

    /// <summary>
    /// Результат попытки входа
    /// </summary>
    public class LoginResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
        public User User { get; set; }
    }
}