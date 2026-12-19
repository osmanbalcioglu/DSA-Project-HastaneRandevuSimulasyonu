namespace HastaneRandevuSimulasyonu.Models
{
    // Sağlık Rehberi makalesi. Sira: ilk yazılan = 1 (listede en altta), son yazılan en üstte görünür.
    public class RehberMakale
    {
        public int Sira { get; init; }
        public string Action { get; init; } = string.Empty;
        public string Baslik { get; init; } = string.Empty;
        public string KisaYazi { get; init; } = string.Empty;
        public string Gorsel { get; init; } = string.Empty;
        public string Kategori { get; init; } = string.Empty;
        public int OkumaDakika { get; init; }
    }
}
