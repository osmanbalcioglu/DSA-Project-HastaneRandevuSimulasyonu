namespace HastaneRandevuSimulasyonu.Models
{
    // Haber veya duyuru kaydı. Sira, kullanıcının verdiği sıradır (1 = ilk haber).
    // Listede en büyük sıra numarası en üstte görünür.
    public class HaberDuyuru
    {
        public int Sira { get; init; }
        public string Baslik { get; init; } = string.Empty;
        public string Ozet { get; init; } = string.Empty;
        public string Action { get; init; } = string.Empty;
        public string Gorsel { get; init; } = string.Empty;
    }
}
