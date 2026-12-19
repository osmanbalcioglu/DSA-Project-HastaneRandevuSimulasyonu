# Hastane Randevu Simülasyonu

ASP.NET Core MVC (.NET 10) ile geliştirilmiş, Türkçe arayüzlü bir hastane randevu ve kurumsal portal uygulamasıdır. Veri Yapıları ve Algoritmalar dersi final projesi olarak hazırlanmıştır.

> Bu uygulama bir simülasyondur. Gerçek hasta verisi ile kullanılmamalıdır.

## Özellikler

* **Kamuya açık sayfalar:** anasayfa, kurumsal bilgiler, tıbbi birimler (66 birim, arama ve A–Z sıralama), sağlık rehberi (12 makale), haberler (22 haber), iletişim ve ulaşım.
* **Rol bazlı randevu paneli:** randevu alma, en erken boş saati bulma, bekleme listesi, randevu iptali, branş yoğunluğu.
* **Hastane içi rota:** kroki üzerinde en kısa yol, metre cinsinden mesafe ve adım adım yönlendirme.
* **İlçeden hastaneye ulaşım planlayıcı:** 39 ilçe ve 68 bağlantıdan oluşan ağ üzerinde en kısa yol.
* **Algoritma laboratuvarı:** uygulama içinden çalıştırılabilen 8 veri yapısı testi.

## Kullanılan teknolojiler

* ASP.NET Core MVC (.NET 10), Razor görünümleri
* Entity Framework Core, SQL Server
* Bootstrap 5.3.3, JavaScript, jQuery (yalnızca doğrulama altyapısı için)
* OpenStreetMap (gömülü harita)

## Kurulum ve çalıştırma

**Gereksinimler:** Visual Studio 2022 (veya üzeri), .NET 10 SDK, SQL Server (varsayılan: SQL Server Express).

1. Depoyu klonlayın ve `HastaneRandevuSimulasyonu.slnx` dosyasını Visual Studio ile açın.
2. `appsettings.json` içindeki `DefaultConnection` değerini kendi SQL Server örneğinize göre düzenleyin. Varsayılan değer `.\\SQLEXPRESS` sunucusunu ve Windows kimlik doğrulamasını kullanır.
3. Paket Yöneticisi Konsolu'nda `Update-Database` komutunu çalıştırın. Bu komut veritabanını `Migrations` klasöründeki şemaya göre oluşturur.
4. Projeyi `https` profiliyle başlatın. Varsayılan adres: `https://localhost:7122`.

### Hesaplar

* Hasta ve doktor hesapları ana sayfadaki kayıt formuyla oluşturulur. Doktor kaydında branş ve oda numarası girilmelidir.
* Süper kullanıcı kayıt formundan oluşturulamaz. Geliştirme ortamında hesaplar `accounts.txt` dosyasından yüklenebilir; bu dosya depoda bulunmaz. Biçim için `Services/AccountSeeder.cs` dosyasına bakın.
* Mevcut bir süper kullanıcı, Yönetim sekmesinden yeni yönetici ekleyebilir.

## Roller ve yetkiler

|Rol|Yetkiler|
|-|-|
|Ziyaretçi|Kamuya açık sayfalar, iletişim formu|
|Hasta|Randevu alma, en erken boş saati görme, bekleme listesine girme, kendi randevusunu iptal etme, hastane içi rota|
|Doktor|Kendi randevularını ve hasta listesini görme, kendi randevusunu iptal etme|
|Süper kullanıcı|Tüm randevular, branş/konum/bağlantı yönetimi, bekleme kuyruğundan hasta çıkarma, işlem geri alma, yönetici ekleme|

## İş kuralları

* **K1–K2:** Randevular yalnızca hafta içi ve bugünden itibaren alınır. Mesai 08:30–11:45 ve 13:00–16:45 aralığındadır; randevu aralığı 15 dakikadır.
* **K3:** Tarihi geçmemiş aktif randevusu olan hasta, aynı branştan yeni randevu alamaz.
* **K4:** Aynı gün ve saatte farklı branştan randevu alınamaz. Farklı gün veya saatte farklı branşlar serbesttir.
* **K5:** Seçilen doktor, seçilen branşta çalışmalıdır.
* **K6:** Oda numaraları büyük-küçük harf ve tire farkı gözetilmeden karşılaştırılır (D1 = D-1 = d1 = d-1). Bir oda yalnızca bir doktora atanabilir.
* **K7–K8:** Bekleme listesi ilk giren ilk çıkar ilkesiyle işler. Saat doluysa hasta kuyrukta kalır.
* **K9:** Beş hatalı girişten sonra hesap beş dakika kilitlenir.
* **K10:** Şifre en az 8 karakter olmalı; büyük harf, küçük harf, rakam ve özel işaret içermelidir.
* **K11:** Süper kullanıcı kayıt formundan oluşturulamaz.

## Veri yapıları ve algoritmalar

|Yapı / algoritma|Kullanıldığı yer|Karmaşıklık|
|-|-|-|
|AVL ağacı (bileşik anahtar: zaman, randevu no)|Randevu çizelgesi, sıradaki randevu|Ekleme, silme, arama O(log n)|
|Önek ağacı (Trie)|Doktor adı önerisi (en fazla 8 sonuç), ilçe tamamlama|Ekleme O(L); arama ortalama O(m + k)|
|Ağırlıklı graf + Dijkstra|Hastane içi rota, ilçeler arası yol|O((V + E) log V)|
|Öncelik kuyruğu|En yoğun branşlar|Her işlem O(log b)|
|Birleştirme sıralaması|Randevuların tarihe göre sıralanması|O(n log n); ek bellek O(n)|
|Yığın sıralaması|Randevuların Id değerine göre sıralanması|O(n log n); giriş kopyası nedeniyle ek bellek O(n)|
|İkili arama|Sıralı listede tarih arama|O(log n)|
|Karma küme (HashSet)|En erken boş saat taraması|Kontrol ortalama O(1)|
|Kuyruk (Queue<T> sarmalayıcı)|Bekleme listesi (FIFO)|Ekleme, çıkarma O(1)|
|Yığın (Stack<T> sarmalayıcı)|Yönetici işlemlerini geri alma (LIFO)|Ekleme, çıkarma O(1)|

## Algoritma laboratuvarı ve testler

Uygulamadaki Algoritma laboratuvarı sekmesi aşağıdaki 8 testi çalıştırır. Testler `Services/SelfTests.cs` dosyasında tanımlıdır.

1. AVL: artan 500 ekleme, sıralı gezinti ve silme
2. AVL: aynı saatteki iki randevu ayrı tutulur (bileşik anahtar)
3. Önek ağacı (Trie): Türkçe karakter ve büyük-küçük harf duyarsızlığı
4. Oda numarası: D1 = D-1 = d1 = d-1
5. Birleştirme sıralaması: randevular tarihe göre sıralanır
6. İkili arama: var olan saat bulunur, olmayan saat bulunmaz
7. Dijkstra: doğrudan uzun kenar yerine iki kenarlı kısa rota seçilir
8. Yığın (LIFO) ve kuyruk (FIFO) sırası

## Proje yapısı

* `Controllers/`: HomeController, DashboardController, AccountController
* `Models/`: varlık ve görünüm modelleri
* `Data/`: AppDbContext, ilçe ağı ve katalog verileri (birimler, rehber, haberler, kroki)
* `DataStructures/`: AVL ağacı, önek ağaçları, graf, sıralama ve arama, kuyruk ve yığın sarmalayıcıları
* `Services/`: giriş kilidi, şifre politikası, oda normalizasyonu, geri alma geçmişi, testler, hesap yükleyici, kroki SVG üretimi
* `Migrations/`: EF Core şema göçleri
* `Views/`: Razor görünümleri ve kısmi görünümler
* `wwwroot/`: CSS, JavaScript, görseller ve kütüphaneler

## Güvenlik

* Parolalar karma (hash) olarak saklanır. Parola politikası K10'da açıklanmıştır.
* Tüm POST istekleri anti-forgery doğrulamasından geçer.
* Giriş denemeleri sınırlıdır (K9).

## Bağlantılar

* Kaynak kod (GitHub): https://github.com/osmanbalcioglu/DSA-Project-HastaneRandevuSimulasyonu
* Medium makalesi: https://medium.com/@osmanbalcioglu/bir-hastane-randevu-sisteminin-%C3%BCr%C3%BCn-analizi-6b69c15bb604
* Tanıtım videosu (YouTube): 

## Lisans

Eğitim amaçlıdır.

