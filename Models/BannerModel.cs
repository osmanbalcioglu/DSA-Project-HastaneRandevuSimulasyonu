namespace HastaneRandevuSimulasyonu.Models
{
    // Sayfa üst banner'ı: arka plan görseli, üstte yazılar ve en fazla üç düğme
    public class BannerModel
    {
        public string Gorsel { get; init; } = string.Empty;
        public string? Etiket { get; init; }
        public string Baslik { get; init; } = string.Empty;
        public string AltBaslik { get; init; } = string.Empty;
        public string BirincilMetin { get; init; } = string.Empty;
        public string BirincilUrl { get; init; } = string.Empty;
        public string? IkincilMetin { get; init; }
        public string? IkincilUrl { get; init; }
        public string? UcuncuMetin { get; init; }
        public string? UcuncuUrl { get; init; }
        public bool FotoSagda { get; init; }
    }
}
