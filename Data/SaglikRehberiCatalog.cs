using HastaneRandevuSimulasyonu.Models;

namespace HastaneRandevuSimulasyonu.Data
{
    // Sağlık Rehberi makaleleri. Sira: kullanıcının verdiği sıra (1 = ilk yazılan).
    // Listede en büyük sıra (son yazılan) en üstte görünür.
    // Yeni makale için: buraya kayıt ekleyin, HomeController'a action ekleyin ve Views/Home/Rehber/ altına aynı adla .cshtml koyun.
    public static class SaglikRehberiCatalog
    {
        public static readonly IReadOnlyList<RehberMakale> All = new List<RehberMakale>
        {
            new RehberMakale
            {
                Sira = 1,
                Action = "OkulDonemindeBeslenme",
                Baslik = "Okul Döneminde Beslenme Başarıyı Etkiliyor!",
                KisaYazi = "Dengeli beslenme, okul çağındaki çocukların enerjisini, odaklanmasını ve öğrenme başarısını doğrudan etkiler.",
                Gorsel = "/images/saglik-rehberi/okul-doneminde-beslenme.jpg",
                Kategori = "Beslenme",
                OkumaDakika = 2
            },
            new RehberMakale
            {
                Sira = 2,
                Action = "Osteoporoz",
                Baslik = "Osteoporoz (Kemik Erimesi) Belirti Vermeden Sinsice İlerliyor!",
                KisaYazi = "Kemik erimesi belirti vermeden ilerleyebilir. Erken tanı ve doğru yaşam alışkanlıklarıyla büyük ölçüde kontrol altına alınabilir.",
                Gorsel = "/images/saglik-rehberi/osteoporoz.jpg",
                Kategori = "Kemik Sağlığı",
                OkumaDakika = 2
            },
            new RehberMakale
            {
                Sira = 3,
                Action = "RamazanOruc",
                Baslik = "Ramazan’da Sağlıklı Bir Oruç İçin 11 Altın Öneri",
                KisaYazi = "Sahur ve iftar düzenini doğru kurmak, sıvı dengesini korumak ve sindirimi rahatlatmak için 11 pratik öneri.",
                Gorsel = "/images/saglik-rehberi/ramazan-oruc.jpg",
                Kategori = "Beslenme",
                OkumaDakika = 3
            },
            new RehberMakale
            {
                Sira = 4,
                Action = "TekrarlayanAgizYaralari",
                Baslik = "Tekrarlayan Ağız İçi Yaralar Romatizmanın Habercisi mi?",
                KisaYazi = "Tekrarlayan ağız yaraları çoğu zaman basit nedenlerle oluşur; ancak bazen iltihaplı romatizmal hastalıkların habercisi olabilir.",
                Gorsel = "/images/saglik-rehberi/tekrarlayan-agiz-yaralari.jpg",
                Kategori = "Hastalık ve Belirtiler",
                OkumaDakika = 2
            },
            new RehberMakale
            {
                Sira = 5,
                Action = "CocukSorunlari",
                Baslik = "Çocuklarda İhmale Gelmeyecek 3 Sorun!",
                KisaYazi = "Kulakta sıvı birikmesi, bademcik ve geniz eti büyümesi erken fark edildiğinde, çocuğun işitme, uyku ve gelişimini koruyan tedavilerle yönetilebilir.",
                Gorsel = "/images/saglik-rehberi/cocuk-sorunlari.jpg",
                Kategori = "Kulak Burun Boğaz",
                OkumaDakika = 2
            },
            new RehberMakale
            {
                Sira = 6,
                Action = "DogurganlikMemeKanseri",
                Baslik = "Doğurganlık ve Meme Kanseri İlişkisi",
                KisaYazi = "Üreme öyküsü meme kanseri riskini etkileyen faktörlerden biridir. Ancak risk; yaş, genetik yatkınlık, aile öyküsü ve yaşam tarzıyla birlikte değerlendirilir.",
                Gorsel = "/images/saglik-rehberi/dogurganlik-meme-kanseri.jpg",
                Kategori = "Kadın Sağlığı",
                OkumaDakika = 2
            },
            new RehberMakale
            {
                Sira = 7,
                Action = "YuzBoyunGerme",
                Baslik = "Yüz ve Boyun Germe",
                KisaYazi = "Yüz ve boyundaki sarkma ile derin çizgilere yönelik, cildin altındaki SMAS dokusunu da yeniden konumlandıran kapsamlı bir estetik operasyon.",
                Gorsel = "/images/saglik-rehberi/yuz-boyun-germe.jpg",
                Kategori = "Estetik Cerrahi",
                OkumaDakika = 2
            },
            new RehberMakale
            {
                Sira = 8,
                Action = "EmbriyoDondurma",
                Baslik = "Embriyo Dondurma Nedir?",
                KisaYazi = "Vitrifikasyon yöntemiyle kaliteli embriyoların uzun yıllar güvenle saklanması ve transfer öncesi hazırlık süreci.",
                Gorsel = "/images/saglik-rehberi/embriyo-dondurma.jpg",
                Kategori = "Üreme Sağlığı",
                OkumaDakika = 2
            },
            new RehberMakale
            {
                Sira = 9,
                Action = "KronikYorgunluk",
                Baslik = "Kronik Yorgunluk Sendromu Nedir? Sürekli Yorgun Hissetmenin Nedenleri",
                KisaYazi = "Dinlenmekle geçmeyen yorgunluk her zaman kronik yorgunluk sendromu değildir; çoğu zaman tedavi edilebilir bir nedeni vardır.",
                Gorsel = "/images/saglik-rehberi/kronik-yorgunluk.jpg",
                Kategori = "İç Hastalıkları",
                OkumaDakika = 3
            },
            new RehberMakale
            {
                Sira = 10,
                Action = "ZayiflamaIgnesi",
                Baslik = "Zayıflama İğnesi ve Beslenme",
                KisaYazi = "Zayıflama iğneleri yalnızca hekim değerlendirmesiyle kullanılmalıdır. İştah azaldığında protein, vitamin ve kas kaybını önleyen planlı bir beslenme şarttır.",
                Gorsel = "/images/saglik-rehberi/zayiflama-igne.jpg",
                Kategori = "Beslenme ve Metabolizma",
                OkumaDakika = 2
            },
            new RehberMakale
            {
                Sira = 11,
                Action = "SigaraninZararlari",
                Baslik = "Sigaranın Zararları Nelerdir?",
                KisaYazi = "Sigara akciğerden kalbe, damarlardan cilde kadar vücudun neredeyse her sistemini etkiler. Bırakmak her yaşta fayda sağlar.",
                Gorsel = "/images/saglik-rehberi/sigaranin-zararlari.jpg",
                Kategori = "Sağlık ve Bağımlılık",
                OkumaDakika = 3
            },
            new RehberMakale
            {
                Sira = 12,
                Action = "KadinProtein",
                Baslik = "Kadın Sağlığında Protein Alımının Önemi",
                KisaYazi = "Kas, kemik, bağışıklık ve tokluk için protein; kadınların yaşam dönemine göre değişen ihtiyacını dengeli beslenmeyle karşılamanın yolları.",
                Gorsel = "/images/saglik-rehberi/kadin-protein.jpg",
                Kategori = "Beslenme ve Kadın Sağlığı",
                OkumaDakika = 3
            }
        };

        public static IReadOnlyList<RehberMakale> Listele()
        {
            return All.OrderByDescending(m => m.Sira).ToList();
        }

        public static IReadOnlyList<RehberMakale> EnUstteki(int adet)
        {
            return Listele().Take(adet).ToList();
        }
    }
}
