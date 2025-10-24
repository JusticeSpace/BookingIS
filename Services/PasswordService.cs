using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace CoworkingIS.Services
{
    public static class PasswordService
    {
        // ════════════════════════════════════════════════════════════
        // ХЕШИРОВАНИЕ
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Хеширование пароля с использованием BCrypt
        /// </summary>
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, 10);
        }

        // ════════════════════════════════════════════════════════════
        // ПРОВЕРКА ПАРОЛЯ
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Проверка пароля (BCrypt, MD5, Plain text)
        /// </summary>
        public static bool VerifyPassword(string password, string hash)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[PasswordService] Проверка пароля");
                System.Diagnostics.Debug.WriteLine($"[PasswordService] Пароль: '{password}'");
                System.Diagnostics.Debug.WriteLine($"[PasswordService] Хеш: '{hash}'");

                // 1. BCrypt (начинается с $2)
                if (!string.IsNullOrEmpty(hash) && hash.StartsWith("$2"))
                {
                    System.Diagnostics.Debug.WriteLine($"[PasswordService] -> BCrypt проверка");
                    return BCrypt.Net.BCrypt.Verify(password, hash);
                }

                // 2. MD5 (32 символа)
                if (!string.IsNullOrEmpty(hash) && hash.Length == 32)
                {
                    System.Diagnostics.Debug.WriteLine($"[PasswordService] -> MD5 проверка");
                    string md5Hash = GetMD5Hash(password);
                    System.Diagnostics.Debug.WriteLine($"[PasswordService] MD5 пароля: '{md5Hash}'");
                    bool result = string.Equals(md5Hash, hash, StringComparison.OrdinalIgnoreCase);
                    System.Diagnostics.Debug.WriteLine($"[PasswordService] Совпадение: {result}");
                    return result;
                }

                // 3. Plain text
                System.Diagnostics.Debug.WriteLine($"[PasswordService] -> Plain text проверка");
                return password == hash;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PasswordService] ❌ ОШИБКА: {ex.Message}");
                return false;
            }
        }

        // ════════════════════════════════════════════════════════════
        // ГЕНЕРАЦИЯ СЛУЧАЙНОГО ПАРОЛЯ
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Генерация безопасного случайного пароля
        /// </summary>
        /// <param name="length">Длина пароля (по умолчанию 12)</param>
        /// <param name="includeSpecialChars">Включать спецсимволы</param>
        /// <returns>Случайный пароль</returns>
        public static string GenerateRandomPassword(int length = 12, bool includeSpecialChars = true)
        {
            const string lowercase = "abcdefghijklmnopqrstuvwxyz";
            const string uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string digits = "0123456789";
            const string special = "!@#$%^&*()-_=+[]{}";

            string chars = lowercase + uppercase + digits;
            if (includeSpecialChars)
                chars += special;

            using (var rng = new RNGCryptoServiceProvider())
            {
                var data = new byte[length];
                rng.GetBytes(data);

                var result = new StringBuilder(length);
                foreach (byte b in data)
                {
                    result.Append(chars[b % chars.Length]);
                }

                // Гарантируем наличие хотя бы одной цифры, буквы и спецсимвола
                var password = result.ToString();

                if (!password.Any(char.IsDigit))
                    password = password.Remove(0, 1) + digits[new Random().Next(digits.Length)];

                if (!password.Any(char.IsUpper))
                    password = password.Remove(1, 1) + uppercase[new Random().Next(uppercase.Length)];

                if (includeSpecialChars && !password.Any(c => special.Contains(c)))
                    password = password.Remove(2, 1) + special[new Random().Next(special.Length)];

                return password;
            }
        }

        // ════════════════════════════════════════════════════════════
        // ВАЛИДАЦИЯ ПАРОЛЯ
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// Проверка соответствия пароля требованиям безопасности
        /// </summary>
        /// <param name="password">Пароль для проверки</param>
        /// <param name="errorMessage">Сообщение об ошибке</param>
        /// <returns>true если пароль валиден</returns>
        public static bool ValidatePassword(string password, out string errorMessage)
        {
            errorMessage = null;

            if (string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Пароль не может быть пустым";
                return false;
            }

            if (password.Length < 6)
            {
                errorMessage = "Пароль должен содержать минимум 6 символов";
                return false;
            }

            if (password.Length > 128)
            {
                errorMessage = "Пароль слишком длинный (максимум 128 символов)";
                return false;
            }

            // Опционально: требования к сложности (закомментировано для гибкости)
            /*
            if (!password.Any(char.IsDigit))
            {
                errorMessage = "Пароль должен содержать хотя бы одну цифру";
                return false;
            }

            if (!password.Any(char.IsUpper))
            {
                errorMessage = "Пароль должен содержать хотя бы одну заглавную букву";
                return false;
            }

            if (!password.Any(char.IsLower))
            {
                errorMessage = "Пароль должен содержать хотя бы одну строчную букву";
                return false;
            }
            */

            return true;
        }

        /// <summary>
        /// Оценка силы пароля
        /// </summary>
        /// <param name="password">Пароль для оценки</param>
        /// <returns>Сила пароля (0-4): Очень слабый, Слабый, Средний, Сильный, Очень сильный</returns>
        public static int GetPasswordStrength(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return 0;

            int score = 0;

            // Длина
            if (password.Length >= 8) score++;
            if (password.Length >= 12) score++;

            // Сложность
            if (password.Any(char.IsDigit)) score++;
            if (password.Any(char.IsUpper) && password.Any(char.IsLower)) score++;
            if (password.Any(c => "!@#$%^&*()-_=+[]{}".Contains(c))) score++;

            return Math.Min(score, 4);
        }

        /// <summary>
        /// Получить текстовое описание силы пароля
        /// </summary>
        public static string GetPasswordStrengthText(int strength)
        {
            switch (strength)
            {
                case 0: return "Очень слабый";
                case 1: return "Слабый";
                case 2: return "Средний";
                case 3: return "Сильный";
                case 4: return "Очень сильный";
                default: return "Неизвестно";
            }
        }

        // ════════════════════════════════════════════════════════════
        // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ
        // ════════════════════════════════════════════════════════════

        /// <summary>
        /// MD5 хеш (для обратной совместимости со старыми паролями)
        /// </summary>
        public static string GetMD5Hash(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}