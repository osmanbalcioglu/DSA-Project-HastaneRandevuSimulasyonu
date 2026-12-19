using HastaneRandevuSimulasyonu.Models;

namespace HastaneRandevuSimulasyonu.Data
{
    // Haberler ve duyurular için tek kaynak. Sira alanı kullanıcının verdiği sıradır (1 = ilk haber).
    // Listede en büyük sıra (son haber) en üstte, ilk haber en altta görünür.
    // Yeni haber eklemek için: yeni bir HaberDuyuru ekleyin (Sira değerini ayarlayın), HomeController'a
    // ilgili action'ı ekleyin ve Views/Home/Haberler/ altına aynı adla bir .cshtml dosyası koyun.
    public static class HaberDuyuruCatalog
    {
        public static readonly IReadOnlyList<HaberDuyuru> All = new List<HaberDuyuru>
        {
            new HaberDuyuru
            {
                Sira = 1,
                Baslik = "Yeni Yılınız Kutlu Olsun",
                Ozet = "Yeni yılın sağlık, huzur ve mutluluk getirmesini dileriz.",
                Action = "HaberYeniYil",
                Gorsel = "/images/haberler/yeni-yil.jpg"
            },
            new HaberDuyuru
            {
                Sira = 2,
                Baslik = "4-10 Ocak Verem Eğitimi ve Farkındalık Haftası",
                Ozet = "Verem erken tanı ve düzenli tedaviyle tedavi edilebilir. Farkındalık, korunmanın ilk adımıdır.",
                Action = "HaberVerem",
                Gorsel = "/images/haberler/verem-egitimi.jpg"
            },
            new HaberDuyuru
            {
                Sira = 3,
                Baslik = "Berat Kandiliniz Mübarek Olsun",
                Ozet = "Berat Kandili’nin rahmet, bağışlanma ve huzur getirmesini dileriz.",
                Action = "HaberBerat",
                Gorsel = "/images/haberler/berat-kandili.jpg"
            },
            new HaberDuyuru
            {
                Sira = 4,
                Baslik = "9 Şubat Sigarayı Bırakma Günü",
                Ozet = "Sigarayı bırakmak her yaşta sağlığınız için en değerli adımlardan biridir.",
                Action = "HaberSigarayiBirakma",
                Gorsel = "/images/haberler/sigarayi-birakma-gunu.jpg"
            },
            new HaberDuyuru
            {
                Sira = 5,
                Baslik = "1-7 Mart Yeşilay Haftası",
                Ozet = "Bağımlılıkla mücadelede farkındalık, en güçlü silahımızdır.",
                Action = "HaberYesilay",
                Gorsel = "/images/haberler/yesilay-haftasi.jpg"
            },
            new HaberDuyuru
            {
                Sira = 6,
                Baslik = "Ramazan Bayramınız Mübarek Olsun",
                Ozet = "Ramazan Bayramınız mübarek olsun.",
                Action = "HaberRamazanBayrami",
                Gorsel = "/images/haberler/ramazan-bayrami.jpg"
            },
            new HaberDuyuru
            {
                Sira = 7,
                Baslik = "14 Mart Tıp Bayramı Kutlu Olsun",
                Ozet = "Hastalarımızın sağlığı için emek veren tüm hekimlerimizin Tıp Bayramı’nı kutlarız.",
                Action = "HaberTipBayrami",
                Gorsel = "/images/haberler/tip-bayrami.jpg"
            },
            new HaberDuyuru
            {
                Sira = 8,
                Baslik = "18 Mart Çanakkale Zaferi ve Şehitleri Anma Günü",
                Ozet = "Çanakkale’de canını feda eden tüm şehitlerimizi rahmet ve saygıyla anıyoruz.",
                Action = "HaberCanakkale",
                Gorsel = "/images/haberler/canakkale.jpg"
            },
            new HaberDuyuru
            {
                Sira = 9,
                Baslik = "18-24 Mart Ulusal Yaşlılar Haftası",
                Ozet = "Yaşlılarımızın bilgisi, deneyimi ve emeği toplumumuzun en değerli hazinesidir.",
                Action = "HaberYaslilar",
                Gorsel = "/images/haberler/yaslilar-haftasi.jpg"
            },
            new HaberDuyuru
            {
                Sira = 10,
                Baslik = "21-28 Nisan Ebeler Haftası",
                Ozet = "Anne ve bebek sağlığının korunmasında emeği olan ebelerimizin haftası kutlu olsun.",
                Action = "HaberEbeler",
                Gorsel = "/images/haberler/ebeler-haftasi.jpg"
            },
            new HaberDuyuru
            {
                Sira = 11,
                Baslik = "23 Nisan Ulusal Egemenlik ve Çocuk Bayramı Kutlu Olsun!",
                Ozet = "Geleceğimizin teminatı çocuklarımızın bayramı kutlu olsun.",
                Action = "Haber23Nisan",
                Gorsel = "/images/haberler/nisan-23.jpg"
            },
            new HaberDuyuru
            {
                Sira = 12,
                Baslik = "Kurban Bayramınız Mübarek Olsun!",
                Ozet = "Paylaşmanın, dayanışmanın ve kardeşliğin güzelliğini yaşadığımız bu bayramın sevgi ve sağlık getirmesini diliyoruz.",
                Action = "HaberKurban",
                Gorsel = "/images/haberler/kurban-bayrami.jpg"
            },
            new HaberDuyuru
            {
                Sira = 13,
                Baslik = "19 Mayıs Atatürk’ü Anma, Gençlik ve Spor Bayramı",
                Ozet = "19 Mayıs 1919’da başlayan Millî Mücadele’nin ve gençliğe duyulan inancın anısını yaşatıyoruz.",
                Action = "HaberMayis19",
                Gorsel = "/images/haberler/mayis-19.jpg"
            },
            new HaberDuyuru
            {
                Sira = 14,
                Baslik = "21 Haziran Babalar Günü Kutlu Olsun",
                Ozet = "Tüm babalarımızın Babalar Günü kutlu olsun.",
                Action = "HaberBabalar",
                Gorsel = "/images/haberler/babalar-gunu.jpg"
            },
            new HaberDuyuru
            {
                Sira = 15,
                Baslik = "Mevlid Kandilimiz Mübarek Olsun",
                Ozet = "Mevlid Kandilimiz mübarek olsun.",
                Action = "HaberMevlid",
                Gorsel = "/images/haberler/mevlid-kandili.jpg"
            },
            new HaberDuyuru
            {
                Sira = 16,
                Baslik = "30 Ağustos Zafer Bayramımız Kutlu Olsun",
                Ozet = "Bağımsızlığımız uğruna canını feda eden tüm kahramanlarımızı rahmet ve minnetle anıyoruz.",
                Action = "HaberZafer",
                Gorsel = "/images/haberler/zafer-bayrami.jpg"
            },
            new HaberDuyuru
            {
                Sira = 17,
                Baslik = "21 Eylül Dünya Alzheimer Günü",
                Ozet = "Erken belirtilere dikkat etmek ve hasta yakınlarına destek olmak çok önemlidir.",
                Action = "HaberAlzheimer",
                Gorsel = "/images/haberler/alzheimer-gunu.jpg"
            },
            new HaberDuyuru
            {
                Sira = 18,
                Baslik = "10 Ekim Dünya Ruh Sağlığı Günü",
                Ozet = "Ruh sağlığı, bedensel sağlık kadar değerlidir.",
                Action = "HaberRuhSagligi",
                Gorsel = "/images/haberler/ruh-sagligi-gunu.jpg"
            },
            new HaberDuyuru
            {
                Sira = 19,
                Baslik = "29 Ekim Cumhuriyet Bayramımız Kutlu Olsun!",
                Ozet = "Cumhuriyetimizin kuruluşunun yıl dönümü kutlu olsun.",
                Action = "HaberCumhuriyet",
                Gorsel = "/images/haberler/cumhuriyet-bayrami.jpg"
            },
            new HaberDuyuru
            {
                Sira = 20,
                Baslik = "29 Ekim-4 Kasım Kızılay Haftası",
                Ozet = "Yardımseverliğin ve gönüllülüğün gücünü hatırlıyoruz.",
                Action = "HaberKizilay",
                Gorsel = "/images/haberler/kizilay-haftasi.jpg"
            },
            new HaberDuyuru
            {
                Sira = 21,
                Baslik = "Saygı ve Özlemle Anıyoruz",
                Ozet = "Gazi Mustafa Kemal Atatürk’ü saygı ve özlemle anıyoruz.",
                Action = "HaberSaygiOzlem",
                Gorsel = "/images/haberler/saygi-ozlem.jpg"
            },
            new HaberDuyuru
            {
                Sira = 22,
                Baslik = "Regaip Kandili",
                Ozet = "Mübarek üç ayların ilk kandil gecesi olan Regaip Kandili’nin mübarek olmasını dileriz.",
                Action = "HaberRegaip",
                Gorsel = "/images/haberler/regaip-kandili.jpg"
            }
        };

        // Haberler sayfası: en son haber üstte
        public static IReadOnlyList<HaberDuyuru> Listele()
        {
            return All.OrderByDescending(h => h.Sira).ToList();
        }

        // Anasayfa paneli: listenin en üstündeki haberler
        public static IReadOnlyList<HaberDuyuru> EnUstteki(int adet)
        {
            return Listele().Take(adet).ToList();
        }
    }
}
