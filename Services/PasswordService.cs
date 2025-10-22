using System;
using System.Security.Cryptography;
using System.Text;

namespace CoworkingIS.Services
{
    public static class PasswordService
    {
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, 10);
        }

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