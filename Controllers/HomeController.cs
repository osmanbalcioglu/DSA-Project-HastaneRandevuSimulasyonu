using HastaneRandevuSimulasyonu.Data;
using HastaneRandevuSimulasyonu.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text;
using Microsoft.AspNetCore.Hosting;

namespace HastaneRandevuSimulasyonu.Controllers
{
    public class HomeController : Controller
    {
        private readonly IWebHostEnvironment _env;

        public HomeController(IWebHostEnvironment env)
        {
            _env = env;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Kurumsal()
        {
            return View();
        }

        public IActionResult TibbiBirimler()
        {
            return View(MedicalUnitCatalog.All);
        }

        [HttpGet("bolum/{slug}")]
        public IActionResult Bolum(string slug)
        {
            var unit = MedicalUnitCatalog.FindBySlug(slug);
            if (unit == null)
            {
                return NotFound();
            }

            return View(unit);
        }

        public IActionResult SaglikRehberi()
        {
            return View(SaglikRehberiCatalog.Listele());
        }

        [HttpGet("haber/yeni-yil-kutlu-olsun")]
        public IActionResult HaberYeniYil()
        {
            return View("Haberler/YeniYil");
        }

        [HttpGet("haber/verem-egitimi-ve-farkindalik-haftasi")]
        public IActionResult HaberVerem()
        {
            return View("Haberler/VeremEgitimi");
        }

        [HttpGet("haber/berat-kandiliniz-mubarek-olsun")]
        public IActionResult HaberBerat()
        {
            return View("Haberler/BeratKandili");
        }

        [HttpGet("haber/9-subat-sigarayi-birakma-gunu")]
        public IActionResult HaberSigarayiBirakma()
        {
            return View("Haberler/SigarayiBirakma");
        }

        [HttpGet("haber/1-7-mart-yesilay-haftasi")]
        public IActionResult HaberYesilay()
        {
            return View("Haberler/Yesilay");
        }

        [HttpGet("haber/ramazan-bayraminiz-mubarek-olsun")]
        public IActionResult HaberRamazanBayrami()
        {
            return View("Haberler/RamazanBayrami");
        }

        [HttpGet("haber/14-mart-tip-bayrami-kutlu-olsun")]
        public IActionResult HaberTipBayrami()
        {
            return View("Haberler/TipBayrami");
        }

        [HttpGet("haber/18-mart-canakkale-zaferi-ve-sehitleri-anma-gunu")]
        public IActionResult HaberCanakkale()
        {
            return View("Haberler/Canakkale");
        }

        [HttpGet("haber/18-24-mart-ulusal-yaslilar-haftasi")]
        public IActionResult HaberYaslilar()
        {
            return View("Haberler/YaslilarHaftasi");
        }

        [HttpGet("haber/21-28-nisan-ebeler-haftasi")]
        public IActionResult HaberEbeler()
        {
            return View("Haberler/EbelerHaftasi");
        }

        [HttpGet("haber/23-nisan-ulusal-egemenlik-ve-cocuk-bayrami")]
        public IActionResult Haber23Nisan()
        {
            return View("Haberler/NisanEgemenlik");
        }

        [HttpGet("haber/kurban-bayraminiz-mubarek-olsun")]
        public IActionResult HaberKurban()
        {
            return View("Haberler/KurbanBayrami");
        }

        [HttpGet("haber/19-mayis-ataturku-anma-genclik-ve-spor-bayrami")]
        public IActionResult HaberMayis19()
        {
            return View("Haberler/MayisAtaturkAnma");
        }

        [HttpGet("haber/21-haziran-babalar-gunu-kutlu-olsun")]
        public IActionResult HaberBabalar()
        {
            return View("Haberler/BabalarGunu");
        }

        [HttpGet("haber/mevlid-kandilimiz-mubarek-olsun")]
        public IActionResult HaberMevlid()
        {
            return View("Haberler/MevlidKandili");
        }

        [HttpGet("haber/30-agustos-zafer-bayramimiz-kutlu-olsun")]
        public IActionResult HaberZafer()
        {
            return View("Haberler/ZaferBayrami");
        }

        [HttpGet("haber/21-eylul-dunya-alzheimer-gunu")]
        public IActionResult HaberAlzheimer()
        {
            return View("Haberler/AlzheimerGunu");
        }

        [HttpGet("haber/10-ekim-dunya-ruh-sagligi-gunu")]
        public IActionResult HaberRuhSagligi()
        {
            return View("Haberler/RuhSagligiGunu");
        }

        [HttpGet("haber/29-ekim-cumhuriyet-bayramimiz-kutlu-olsun")]
        public IActionResult HaberCumhuriyet()
        {
            return View("Haberler/CumhuriyetBayrami");
        }

        [HttpGet("haber/29-ekim-4-kasim-kizilay-haftasi")]
        public IActionResult HaberKizilay()
        {
            return View("Haberler/KizilayHaftasi");
        }

        [HttpGet("haber/saygi-ve-ozlemle-aniyoruz")]
        public IActionResult HaberSaygiOzlem()
        {
            return View("Haberler/SaygiOzlem");
        }

        [HttpGet("haber/regaip-kandili")]
        public IActionResult HaberRegaip()
        {
            return View("Haberler/RegaipKandili");
        }

        [HttpGet("Home/SaglikRehberi/OkulDonemindeBeslenme")]
        public IActionResult OkulDonemindeBeslenme()
        {
            return View("Rehber/OkulDonemindeBeslenme");
        }

        [HttpGet("Home/SaglikRehberi/Osteoporoz")]
        public IActionResult Osteoporoz()
        {
            return View("Rehber/Osteoporoz");
        }

        [HttpGet("Home/SaglikRehberi/RamazanOruc")]
        public IActionResult RamazanOruc()
        {
            return View("Rehber/RamazanOruc");
        }

        [HttpGet("Home/SaglikRehberi/TekrarlayanAgizYaralari")]
        public IActionResult TekrarlayanAgizYaralari()
        {
            return View("Rehber/TekrarlayanAgizYaralari");
        }

        [HttpGet("Home/SaglikRehberi/CocukSorunlari")]
        public IActionResult CocukSorunlari()
        {
            return View("Rehber/CocukSorunlari");
        }

        [HttpGet("Home/SaglikRehberi/DogurganlikMemeKanseri")]
        public IActionResult DogurganlikMemeKanseri()
        {
            return View("Rehber/DogurganlikMemeKanseri");
        }

        [HttpGet("Home/SaglikRehberi/YuzBoyunGerme")]
        public IActionResult YuzBoyunGerme()
        {
            return View("Rehber/YuzBoyunGerme");
        }

        [HttpGet("Home/SaglikRehberi/EmbriyoDondurma")]
        public IActionResult EmbriyoDondurma()
        {
            return View("Rehber/EmbriyoDondurma");
        }

        [HttpGet("Home/SaglikRehberi/KronikYorgunluk")]
        public IActionResult KronikYorgunluk()
        {
            return View("Rehber/KronikYorgunluk");
        }

        [HttpGet("Home/SaglikRehberi/ZayiflamaIgnesi")]
        public IActionResult ZayiflamaIgnesi()
        {
            return View("Rehber/ZayiflamaIgnesi");
        }

        [HttpGet("Home/SaglikRehberi/SigaraninZararlari")]
        public IActionResult SigaraninZararlari()
        {
            return View("Rehber/SigaraninZararlari");
        }

        [HttpGet("Home/SaglikRehberi/KadinProtein")]
        public IActionResult KadinProtein()
        {
            return View("Rehber/KadinProtein");
        }

        public IActionResult HaberlerVeDuyurular()
        {
            return View(HaberDuyuruCatalog.Listele());
        }

        public IActionResult IletisimVeUlasim(string? adres = null, bool gonderildi = false)
        {
            var vm = BuildUlasimVm(adres);
            vm.Gonderildi = gonderildi;
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult IletisimMesaj([Bind(Prefix = "Form")] IletisimFormModel form)
        {
            if (!ModelState.IsValid)
            {
                var hataliVm = BuildUlasimVm(string.Empty);
                hataliVm.Form = form;
                return View("IletisimVeUlasim", hataliVm);
            }

            var klasor = Path.Combine(_env.ContentRootPath, "App_Data");
            Directory.CreateDirectory(klasor);
            var satir = string.Join("\t", new[]
            {
                DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                Temizle(form.Isim),
                Temizle(form.Eposta),
                Temizle(form.Telefon),
                Temizle(form.Mesaj)
            });
            System.IO.File.AppendAllText(Path.Combine(klasor, "iletisim-mesajlari.txt"), satir + Environment.NewLine, Encoding.UTF8);

            return Redirect(Url.Action(nameof(IletisimVeUlasim), "Home", new { gonderildi = true }) + "#bize-ulasin");
        }

        private static string Temizle(string? metin)
        {
            return (metin ?? string.Empty).Replace("\t", " ").Replace("\r", " ").Replace("\n", " ").Trim();
        }

        private UlasimPlanlayiciViewModel BuildUlasimVm(string? adres)
        {
            var vm = new UlasimPlanlayiciViewModel
            {
                Adres = (adres ?? string.Empty).Trim(),
                Ilceler = DistrictNetwork.Districts,
                Yollar = DistrictNetwork.Roads
            };

            if (vm.Adres.Length == 0)
            {
                return vm;
            }

            var ilce = DistrictNetwork.FindDistrictInText(vm.Adres);
            if (ilce == null)
            {
                vm.Mesaj = "İstanbul ilçelerinden birini adresinizde bulamadık. İlçe adını yazın (örneğin Bayrampaşa, Kartal) ya da önerilerden seçin.";
                return vm;
            }

            vm.BaslangicIlce = ilce;

            if (ilce.Code == DistrictNetwork.HospitalCode)
            {
                vm.Mesaj = "Hastanemiz zaten Üsküdar'da. Adresinizden yol tarifi için Google Haritalar'ı kullanabilirsiniz.";
                return vm;
            }

            var sonuc = DistrictNetwork.Route(ilce.Code);
            if (!sonuc.IsReachable)
            {
                vm.Mesaj = "Bu ilçeden hastaneye ağ üzerinde bir yol bulunamadı.";
                return vm;
            }

            vm.Bulundu = true;
            vm.ToplamKm = sonuc.TotalDistance;
            vm.RotaKodlari = sonuc.PathCodes;
            vm.Adimlar = BuildSteps(sonuc.PathCodes);
            return vm;
        }

        [HttpGet]
        public IActionResult IlceOner(string? q)
        {
            return Json(DistrictNetwork.Suggest(q));
        }

        private static List<RotaAdimi> BuildSteps(IReadOnlyList<string> kodlar)
        {
            var adimlar = new List<RotaAdimi>();
            for (int i = 0; i < kodlar.Count - 1; i++)
            {
                adimlar.Add(new RotaAdimi
                {
                    FromName = DistrictNetwork.DisplayName(kodlar[i]),
                    ToName = DistrictNetwork.DisplayName(kodlar[i + 1]),
                    Km = DistrictNetwork.RoadKm(kodlar[i], kodlar[i + 1]) ?? 0
                });
            }
            return adimlar;
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
