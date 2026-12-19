using HastaneRandevuSimulasyonu.Data;

namespace HastaneRandevuSimulasyonu.Models
{
    public class RotaAdimi
    {
        public string FromName { get; init; } = string.Empty;
        public string ToName { get; init; } = string.Empty;
        public double Km { get; init; }
    }

    public class UlasimPlanlayiciViewModel
    {
        public string Adres { get; init; } = string.Empty;
        public string? Mesaj { get; set; }
        public District? BaslangicIlce { get; set; }
        public bool Bulundu { get; set; }
        public double ToplamKm { get; set; }
        public List<RotaAdimi> Adimlar { get; set; } = new();
        public List<string> RotaKodlari { get; set; } = new();
        public IReadOnlyList<District> Ilceler { get; set; } = Array.Empty<District>();
        public IReadOnlyList<Road> Yollar { get; set; } = Array.Empty<Road>();
        public IletisimFormModel Form { get; set; } = new();
        public bool Gonderildi { get; set; }
    }
}
