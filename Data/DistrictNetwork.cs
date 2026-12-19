using System.Text;
using HastaneRandevuSimulasyonu.DataStructures;

namespace HastaneRandevuSimulasyonu.Data
{
    // İlçe: kod, ad ve merkez koordinatı. X ve Y koordinattan türetilen şematik harita konumlarıdır (ölçekli değildir).
    public record District(string Code, string Name, double Lat, double Lon)
    {
        public double X => (Lon - 28.15) * 420 + 15;
        public double Y => (41.32 - Lat) * 600 + 15;
    }

    // İki ilçe arasındaki yaklaşık yol mesafesi (km).
    public record Road(string FromCode, string ToCode, double Km);

    // İstanbul'un 39 ilçesi ve aralarındaki yol ağı (graf).
    public static class DistrictNetwork
    {
        public const string HospitalCode = "USK";
        public const string HospitalLabel = "Hastane (Ünalan, Üsküdar)";

        // Yol katsayısı: kuş uçuşu mesafenin gerçek yola göre yaklaşık uzunluğu
        private const double YolKatsayisi = 1.25;

        public static readonly IReadOnlyList<District> Districts = new List<District>
        {
            new("ADA", "Adalar", 40.876, 29.088),
            new("ARN", "Arnavutköy", 41.185, 28.740),
            new("ATA", "Ataşehir", 40.992, 29.110),
            new("AVC", "Avcılar", 40.980, 28.720),
            new("BAG", "Bağcılar", 41.040, 28.857),
            new("BAH", "Bahçelievler", 41.000, 28.860),
            new("BAK", "Bakırköy", 40.980, 28.870),
            new("BAS", "Başakşehir", 41.100, 28.800),
            new("BAY", "Bayrampaşa", 41.040, 28.905),
            new("BES", "Beşiktaş", 41.043, 29.007),
            new("BEY", "Beykoz", 41.133, 29.100),
            new("BEB", "Beylikdüzü", 41.000, 28.640),
            new("BEO", "Beyoğlu", 41.034, 28.976),
            new("BUY", "Büyükçekmece", 41.020, 28.580),
            new("CAT", "Çatalca", 41.143, 28.460),
            new("CEK", "Çekmeköy", 41.033, 29.193),
            new("ESE", "Esenler", 41.040, 28.880),
            new("ESY", "Esenyurt", 41.030, 28.680),
            new("EYU", "Eyüpsultan", 41.050, 28.935),
            new("FAT", "Fatih", 41.019, 28.949),
            new("GOP", "Gaziosmanpaşa", 41.065, 28.912),
            new("GUN", "Güngören", 41.021, 28.875),
            new("KAD", "Kadıköy", 40.990, 29.030),
            new("KAG", "Kağıthane", 41.080, 28.970),
            new("KAR", "Kartal", 40.890, 29.190),
            new("KUC", "Küçükçekmece", 41.000, 28.780),
            new("MAL", "Maltepe", 40.935, 29.130),
            new("PEN", "Pendik", 40.877, 29.233),
            new("SAN", "Sancaktepe", 41.000, 29.230),
            new("SAR", "Sarıyer", 41.170, 29.050),
            new("SLV", "Silivri", 41.073, 28.247),
            new("SLE", "Şile", 41.175, 29.610),
            new("SUL", "Sultanbeyli", 40.960, 29.265),
            new("SUG", "Sultangazi", 41.105, 28.866),
            new("SIS", "Şişli", 41.060, 28.987),
            new("TUZ", "Tuzla", 40.816, 29.300),
            new("UMR", "Ümraniye", 41.023, 29.120),
            new("USK", "Üsküdar", 41.023, 29.015),
            new("ZEY", "Zeytinburnu", 40.990, 28.910),
        };

        // Komşu ilçeler: kara yolu, köprü ve feribot bağlantıları
        private static readonly (string A, string B)[] Komsuluk =
        {
            ("SLV", "CAT"), ("SLV", "BUY"), ("CAT", "ARN"), ("ARN", "BAS"), ("ARN", "SAR"), ("ARN", "ESY"),
            ("BUY", "ESY"), ("BUY", "AVC"), ("BUY", "KUC"), ("ESY", "BEB"), ("ESY", "AVC"), ("ESY", "BAS"),
            ("BEB", "AVC"), ("AVC", "KUC"), ("KUC", "BAH"), ("KUC", "BAK"), ("KUC", "BAS"), ("BAK", "ZEY"),
            ("BAK", "BAH"), ("BAH", "GUN"), ("BAH", "BAG"), ("ZEY", "FAT"), ("ZEY", "GUN"), ("ZEY", "BAY"),
            ("GUN", "ESE"), ("ESE", "BAG"), ("ESE", "BAY"), ("ESE", "GOP"), ("ESE", "SUG"), ("BAG", "BAS"),
            ("SUG", "GOP"), ("SUG", "EYU"), ("GOP", "BAY"), ("GOP", "EYU"), ("GOP", "KAG"), ("BAY", "FAT"),
            ("FAT", "EYU"), ("FAT", "BEO"), ("EYU", "KAG"), ("EYU", "SAR"), ("KAG", "SIS"), ("KAG", "SAR"),
            ("BEO", "SIS"), ("BEO", "BES"), ("SIS", "BES"), ("SAR", "BES"), ("BES", "USK"), ("SAR", "BEY"),
            ("ADA", "KAD"), ("KAD", "USK"), ("KAD", "ATA"), ("KAD", "MAL"), ("USK", "ATA"), ("USK", "UMR"),
            ("USK", "BEY"), ("ATA", "UMR"), ("ATA", "MAL"), ("UMR", "CEK"), ("UMR", "SAN"), ("UMR", "BEY"),
            ("BEY", "CEK"), ("BEY", "SLE"), ("CEK", "SAN"), ("SAN", "SUL"), ("SUL", "PEN"), ("PEN", "KAR"),
            ("PEN", "TUZ"), ("KAR", "MAL"),
        };

        // Kenarlar Districts tanımlandıktan sonra oluşturulmalı (static alan sırası önemli)
        public static readonly IReadOnlyList<Road> Roads = BuildRoads();

        private static readonly Lazy<DistrictTrie> TrieCache = new Lazy<DistrictTrie>(BuildTrie);

        public static District? FindByCode(string code)
        {
            return Districts.FirstOrDefault(d => d.Code == code);
        }

        public static string DisplayName(string code)
        {
            if (code == HospitalCode)
            {
                return HospitalLabel;
            }
            return FindByCode(code)?.Name ?? code;
        }

        // Grafı kurar: ilçe kodları düğüm, yollar ağırlıklı kenar (km)
        public static HospitalGraph BuildGraph()
        {
            var graph = new HospitalGraph();
            foreach (var d in Districts)
            {
                graph.AddLocation(d.Code);
            }
            foreach (var r in Roads)
            {
                graph.AddUndirectedEdge(r.FromCode, r.ToCode, r.Km);
            }
            return graph;
        }

        // Dijkstra ile ilçeden hastaneye en kısa yol
        public static ShortestPathResult Route(string startCode)
        {
            return BuildGraph().FindShortestPath(startCode, HospitalCode);
        }

        public static double? RoadKm(string a, string b)
        {
            var road = Roads.FirstOrDefault(r =>
                (r.FromCode == a && r.ToCode == b) || (r.FromCode == b && r.ToCode == a));
            return road?.Km;
        }

        // Serbest metinden bilinen bir ilçe adı bulur. Birden fazla eşleşirse en uzun olan seçilir.
        public static District? FindDistrictInText(string? address)
        {
            var text = Normalize(address);
            if (text.Length == 0)
            {
                return null;
            }

            District? best = null;
            int bestLength = 0;
            foreach (var d in Districts)
            {
                var key = Normalize(d.Name);
                if (text.Contains(key) && key.Length > bestLength)
                {
                    best = d;
                    bestLength = key.Length;
                }
            }
            return best;
        }

        // Yazılan önekle başlayan ilçe adları (Trie ile)
        public static List<string> Suggest(string? query, int limit = 6)
        {
            var key = Normalize(query);
            if (key.Length == 0)
            {
                return new List<string>();
            }
            return TrieCache.Value.StartsWith(key, limit);
        }

        private static List<Road> BuildRoads()
        {
            var list = new List<Road>();
            foreach (var (a, b) in Komsuluk)
            {
                var da = FindByCode(a);
                var db = FindByCode(b);
                if (da == null || db == null)
                {
                    continue;
                }
                double km = Math.Max(1, Math.Round(HaversineKm(da.Lat, da.Lon, db.Lat, db.Lon) * YolKatsayisi));
                list.Add(new Road(a, b, km));
            }
            return list;
        }

        private static double HaversineKm(double lat1, double lon1, double lat2, double lon2)
        {
            const double earthRadiusKm = 6371.0;
            double dLat = (lat2 - lat1) * Math.PI / 180.0;
            double dLon = (lon2 - lon1) * Math.PI / 180.0;
            double h = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                     + Math.Cos(lat1 * Math.PI / 180.0) * Math.Cos(lat2 * Math.PI / 180.0)
                     * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            return 2 * earthRadiusKm * Math.Asin(Math.Sqrt(h));
        }

        private static DistrictTrie BuildTrie()
        {
            var trie = new DistrictTrie();
            foreach (var d in Districts)
            {
                trie.Insert(Normalize(d.Name), d.Name);
            }
            return trie;
        }

        // Türkçe karakterleri ve büyük/küçük harfi sadeleştirir (Bayrampaşa ~ bayrampasa)
        public static string Normalize(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return string.Empty;
            }

            var sb = new StringBuilder(text.Length);
            foreach (var ch in text.Trim())
            {
                sb.Append(ch switch
                {
                    'İ' or 'I' or 'ı' => 'i',
                    'Ş' or 'ş' => 's',
                    'Ğ' or 'ğ' => 'g',
                    'Ü' or 'ü' => 'u',
                    'Ö' or 'ö' => 'o',
                    'Ç' or 'ç' => 'c',
                    _ => char.ToLowerInvariant(ch)
                });
            }
            return sb.ToString();
        }
    }
}
