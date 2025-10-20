using BCrypt.Net;

namespace CoworkingIS.Services
{
    /// <summary>
    /// Сервис для работы с паролями (BCrypt)
    /// </summary>
    public static class PasswordService
    {
        /// <summary>
        /// Хеширование пароля для сохранения в БД
        /// </summary>
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, 10);
        }

        /// <summary>
        /// Проверка пароля при входе
        /// </summary>
        public static bool VerifyPassword(string password, string hash)
        {
            try
            {
                return BCrypt.Net.BCrypt.Verify(password, hash);
            }
            catch
            {
                return false;
            }
        }
    }
}