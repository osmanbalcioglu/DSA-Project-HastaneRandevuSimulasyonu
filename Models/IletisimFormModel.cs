using System.ComponentModel.DataAnnotations;

namespace HastaneRandevuSimulasyonu.Models
{
    // İletişim formu alanları ve doğrulama kuralları
    public class IletisimFormModel
    {
        [Required(ErrorMessage = "Lütfen isminizi giriniz.")]
        [MinLength(2, ErrorMessage = "İsim en az 2 karakter olmalıdır")]
        public string Isim { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lütfen e-posta adresinizi giriniz.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz")]
        public string Eposta { get; set; } = string.Empty;

        [RegularExpression(@"^[0-9+()\s-]{10,20}$", ErrorMessage = "Geçerli bir telefon numarası giriniz")]
        public string? Telefon { get; set; }

        [Required(ErrorMessage = "Lütfen mesajınızı yazınız.")]
        [MinLength(10, ErrorMessage = "Mesaj en az 10 karakter olmalıdır")]
        public string Mesaj { get; set; } = string.Empty;
    }
}
