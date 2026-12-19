namespace HastaneRandevuSimulasyonu.Data
{
    // Örnek hastane krokisi. Konumlar ve bağlantılar ilk açılışta veritabanına eklenir.
    // X ve Y değerleri krokiyi çizmek içindir (şematik, metre ölçeğinde yaklaşık).
    // Mesafeler kroki üzerindeki yaklaşık yürüme mesafeleridir.
    public static class CampusMapCatalog
    {
        public record MapNode(string Code, string Name, string Description, int X, int Y);
        public record MapEdge(string From, string To, double Meters);

        public static readonly IReadOnlyList<MapNode> Nodes = new List<MapNode>
        {
            new("GIRIS", "Ana giriş", "Ana giriş ve danışma", 10, 40),
            new("ACIL", "Acil servis", "7/24 acil başvuru", 10, 12),
            new("ECZ", "Eczane", "Hastane içi eczane", 40, 12),
            new("A", "A Blok", "Poliklinikler", 40, 40),
            new("B", "B Blok", "Yatış ve servisler", 70, 22),
            new("C", "C Blok", "Laboratuvar ve tahlil", 70, 58),
            new("D", "D Blok", "Görüntüleme (radyoloji)", 100, 40),
            new("KANTIN", "Kafeterya", "Kafeterya ve bekleme alanı", 100, 70)
        };

        public static readonly IReadOnlyList<MapEdge> Edges = new List<MapEdge>
        {
            new("GIRIS", "A", 30),
            new("GIRIS", "ACIL", 28),
            new("ACIL", "ECZ", 30),
            new("ECZ", "A", 28),
            new("A", "B", 35),
            new("A", "C", 35),
            new("B", "D", 35),
            new("C", "D", 35),
            new("C", "KANTIN", 32),
            new("D", "KANTIN", 30)
        };
    }
}
