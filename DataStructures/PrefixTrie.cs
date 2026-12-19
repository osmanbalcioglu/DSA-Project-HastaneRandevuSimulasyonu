using System.Text;

namespace HastaneRandevuSimulasyonu.DataStructures
{
    // Genel amaçlı önek ağacı (Trie). Anahtarlar harf harf saklanır; yazılan önekle
    // başlayan tüm değerler bulunur. Türkçe karakterler normalize edilir:
    // "Şükrü" ile "sukru" aynı kökten aranır.
    public class PrefixTrie<T>
    {
        private sealed class Node
        {
            public SortedDictionary<char, Node> Children { get; } = new();
            public List<T> Values { get; } = new();
        }

        private readonly Node _root = new();

        public static string Normalize(string text)
        {
            var sb = new StringBuilder(text.Length);
            foreach (char ch in text.Trim())
            {
                char c = ch switch
                {
                    'İ' or 'I' or 'ı' => 'i',
                    'Ş' or 'ş' => 's',
                    'Ğ' or 'ğ' => 'g',
                    'Ü' or 'ü' => 'u',
                    'Ö' or 'ö' => 'o',
                    'Ç' or 'ç' => 'c',
                    _ => char.ToLowerInvariant(ch)
                };
                sb.Append(c);
            }
            return sb.ToString();
        }

        public void Insert(string key, T value)
        {
            var node = _root;
            foreach (char ch in Normalize(key))
            {
                if (!node.Children.TryGetValue(ch, out var next))
                {
                    next = new Node();
                    node.Children[ch] = next;
                }
                node = next;
            }
            node.Values.Add(value);
        }

        public List<T> Search(string prefix, int limit = 10)
        {
            var result = new List<T>();
            var node = _root;
            foreach (char ch in Normalize(prefix))
            {
                if (!node.Children.TryGetValue(ch, out var next))
                    return result;
                node = next;
            }
            Collect(node, result, limit);
            return result;
        }

        private static void Collect(Node node, List<T> result, int limit)
        {
            foreach (var value in node.Values)
            {
                if (result.Count >= limit) return;
                result.Add(value);
            }
            foreach (var child in node.Children.Values)
            {
                if (result.Count >= limit) return;
                Collect(child, result, limit);
            }
        }
    }
}
