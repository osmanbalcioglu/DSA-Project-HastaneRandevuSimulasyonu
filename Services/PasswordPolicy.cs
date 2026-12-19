namespace HastaneRandevuSimulasyonu.Services
{
    // Şifre kuralları tek yerde: kayıt ve yönetici ekleme aynı kuralı kullanır.
    public static class PasswordPolicy
    {
        public const int MinLength = 8;

        public static void Check(string password, string confirmPassword, List<string> errors)
        {
            if (string.IsNullOrEmpty(password))
                return;

            if (password.Length < MinLength)
                errors.Add($"Şifre en az {MinLength} karakter olmalıdır.");

            bool hasUpper = password.Any(c => char.IsUpper(c));
            bool hasLower = password.Any(c => char.IsLower(c));
            bool hasDigit = password.Any(c => char.IsDigit(c));
            bool hasSpecial = password.Any(c => !char.IsLetterOrDigit(c));

            if (!hasUpper || !hasLower || !hasDigit || !hasSpecial)
                errors.Add("Şifre en az bir büyük harf, bir küçük harf, bir rakam ve bir özel işaret içermelidir.");

            if (!string.IsNullOrEmpty(confirmPassword) && password != confirmPassword)
                errors.Add("Girdiğiniz şifreler birbiriyle uyuşmuyor.");
        }
    }
}
