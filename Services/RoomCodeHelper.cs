using System.Text.RegularExpressions;

namespace HastaneRandevuSimulasyonu.Services
{
    // Oda numarası kuralları: D1, D-1, d1 ve d-1 aynı odadır.
    public static class RoomCodeHelper
    {
        private static readonly Regex FormatRegex = new(@"^[A-Za-z]{1,5}-?\d{1,4}$");
        private static readonly Regex SplitRegex = new(@"^([A-Z]+)(\d+)$");

        // Biçim kontrolü: harf(ler), isteğe bağlı tire, rakam(lar). Örn. D1, D-1, K-101
        public static bool IsValidFormat(string? raw)
            => !string.IsNullOrWhiteSpace(raw) && FormatRegex.IsMatch(raw.Trim());

        // Karşılaştırma anahtarı: büyük harf, tire ve boşluk yok. "d-1" ve "D1" -> "D1"
        public static string Key(string raw)
            => new string(raw.Where(c => char.IsLetterOrDigit(c)).ToArray()).ToUpperInvariant();

        // Kayıt biçimi: harf kısmı ve rakam kısmı tire ile ayrılır. "d1" -> "D-1", "k101" -> "K-101"
        public static string Display(string raw)
        {
            string key = Key(raw);
            var match = SplitRegex.Match(key);
            return match.Success ? $"{match.Groups[1].Value}-{match.Groups[2].Value}" : key;
        }
    }
}
