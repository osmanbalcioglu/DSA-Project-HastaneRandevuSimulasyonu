using HastaneRandevuSimulasyonu.DataStructures;
using HastaneRandevuSimulasyonu.Models;

namespace HastaneRandevuSimulasyonu.Services
{
    public record SelfTestResult(string Name, bool Passed, string Detail);

    // Ders sunumu için: veri yapılarının ve iş kurallarının doğruluğu uygulama içinden çalıştırılır.
    public static class SelfTests
    {
        public static List<SelfTestResult> RunAll()
        {
            return new List<SelfTestResult>
            {
                Run("AVL: artan 500 ekleme, sıralı gezinti ve silme", TestAvl),
                Run("AVL: aynı saatteki iki randevu ayrı tutulur (bileşik anahtar)", TestAvlCompositeKey),
                Run("Önek ağacı (Trie): Türkçe karakter ve büyük-küçük harf duyarsızlığı", TestPrefixTrie),
                Run("Oda numarası: D1 = D-1 = d1 = d-1", TestRoomCodes),
                Run("Birleştirme sıralaması: randevular tarihe göre sıralanır", TestMergeSort),
                Run("İkili arama: var olan saat bulunur, olmayan saat bulunmaz", TestBinarySearch),
                Run("Dijkstra: doğrudan uzun kenar yerine iki kenarlı kısa rota seçilir", TestDijkstra),
                Run("Yığın (LIFO) ve kuyruk (FIFO) sırası", TestStackAndQueue)
            };
        }

        private static SelfTestResult Run(string name, Func<string> test)
        {
            try
            {
                return new SelfTestResult(name, true, test());
            }
            catch (Exception ex)
            {
                return new SelfTestResult(name, false, ex.Message);
            }
        }

        private static void Expect(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }

        private static string TestAvl()
        {
            var tree = new AvlTree<int, int>();
            for (int i = 1; i <= 500; i++)
                tree.Insert(i, i);

            Expect(tree.Count == 500, "Düğüm sayısı 500 değil.");
            Expect(tree.InOrderTraversal().SequenceEqual(Enumerable.Range(1, 500)), "Sıralı gezinti doğru değil.");

            tree.Remove(250);
            Expect(tree.Count == 499, "Silme sonrası düğüm sayısı hatalı.");
            return "500 düğüm eklendi, sıralı gezinti doğru ve silme çalışıyor.";
        }

        private static string TestAvlCompositeKey()
        {
            var tree = new AvlTree<(DateTime, int), string>();
            var slot = new DateTime(2027, 1, 4, 9, 30, 0);
            tree.Insert((slot, 1), "Dahiliye");
            tree.Insert((slot, 2), "Kardiyoloji");

            Expect(tree.Count == 2, "Aynı saatteki iki kayıt birbirini sildi.");
            return "Aynı saatteki iki farklı randevu ayrı düğümlerde tutuldu.";
        }

        private static string TestPrefixTrie()
        {
            var trie = new PrefixTrie<string>();
            trie.Insert("Bayrampaşa", "Bayrampaşa");
            trie.Insert("Bakırköy", "Bakırköy");
            trie.Insert("Beşiktaş", "Beşiktaş");

            var byUpper = trie.Search("BAY");
            Expect(byUpper.Count == 1 && byUpper[0] == "Bayrampaşa", "Büyük harf ile arama sonucu hatalı.");
            Expect(trie.Search("bakir").Count == 1, "Türkçe karakterli kelime normal yazımla bulunamadı.");
            Expect(trie.Search("xyz").Count == 0, "Olmayan önek sonuç döndürdü.");
            return "Önek araması Türkçe karakter ve büyük-küçük harf farkını yok sayıyor.";
        }

        private static string TestRoomCodes()
        {
            Expect(RoomCodeHelper.Key("d-1") == "D1" && RoomCodeHelper.Key("D1") == "D1", "d-1 ve D1 aynı anahtara dönüşmedi.");
            Expect(RoomCodeHelper.Display("d1") == "D-1", "Kayıt biçimi D-1 değil.");
            Expect(RoomCodeHelper.Display("k101") == "K-101", "Kayıt biçimi K-101 değil.");
            return "D1, D-1, d1 ve d-1 aynı oda olarak tanınıyor.";
        }

        private static string TestMergeSort()
        {
            var baseTime = new DateTime(2027, 1, 4, 9, 0, 0);
            var list = new List<Appointment>
            {
                new Appointment { Id = 1, AppointmentDateTime = baseTime.AddHours(3) },
                new Appointment { Id = 2, AppointmentDateTime = baseTime },
                new Appointment { Id = 3, AppointmentDateTime = baseTime.AddHours(1) }
            };

            var sorted = SortingAndSearchAlgorithms.MergeSortByDate(list);
            Expect(sorted.Select(a => a.Id).SequenceEqual(new[] { 2, 3, 1 }), "Birleştirme sıralaması tarihe göre değil.");
            return "3 randevu tarihe göre doğru sıralandı.";
        }

        private static string TestBinarySearch()
        {
            var baseTime = new DateTime(2027, 1, 4, 9, 0, 0);
            var sorted = Enumerable.Range(0, 8)
                .Select(i => new Appointment { Id = i + 1, AppointmentDateTime = baseTime.AddMinutes(15 * i) })
                .ToList();

            int found = SortingAndSearchAlgorithms.BinarySearchByDate(sorted, baseTime.AddMinutes(45));
            Expect(found == 3, "Var olan saat doğru indekste bulunamadı.");

            int missing = SortingAndSearchAlgorithms.BinarySearchByDate(sorted, baseTime.AddMinutes(50));
            Expect(missing < 0, "Olmayan saat için negatif değer dönmedi.");
            return "Var olan randevu 3. indekste bulundu, olmayan saat bulunamadı.";
        }

        private static string TestDijkstra()
        {
            var graph = new HospitalGraph();
            graph.AddLocation("A");
            graph.AddLocation("B");
            graph.AddLocation("C");
            graph.AddUndirectedEdge("A", "B", 1000);
            graph.AddUndirectedEdge("B", "C", 1000);
            graph.AddUndirectedEdge("A", "C", 5000);

            var result = graph.FindShortestPath("A", "C");
            Expect(result.IsReachable, "Hedefe ulaşılabilir görünmüyor.");
            Expect(Math.Abs(result.TotalDistance - 2000) < 0.001, "Toplam mesafe 2000 m değil.");
            Expect(result.PathCodes.Count == 3, "Rota üç düğüm içermiyor.");
            return "A'dan C'ye en kısa yol 2000 m; doğrudan 5000 m kenar yerine B üzerinden gidildi.";
        }

        private static string TestStackAndQueue()
        {
            var stack = new OperationStack();
            stack.Push("A", "ilk");
            stack.Push("B", "ikinci");
            Expect(stack.Pop()?.ActionType == "B", "LIFO sırası hatalı.");

            var queue = new WaitlistQueue();
            queue.Enqueue(new WaitlistEntry { Id = 1 });
            queue.Enqueue(new WaitlistEntry { Id = 2 });
            Expect(queue.Dequeue()?.Id == 1, "FIFO sırası hatalı.");
            return "Yığın son giren ilk çıkar, kuyruk ilk giren ilk çıkar mantığında çalışıyor.";
        }
    }
}
