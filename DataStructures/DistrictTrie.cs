namespace HastaneRandevuSimulasyonu.DataStructures
{
    // Önek ağacı (Trie): ilçe adlarını harf harf saklar, yazılan önekle başlayanları bulur.
    public class DistrictTrie
    {
        private sealed class TrieNode
        {
            public Dictionary<char, TrieNode> Children { get; } = new();
            public string? DisplayName { get; set; }
        }

        private readonly TrieNode _root = new();

        // normalizedKey: küçük harf ve Türkçe karaktersiz anahtar, displayName: ekranda gösterilen ad
        public void Insert(string normalizedKey, string displayName)
        {
            var node = _root;
            foreach (var ch in normalizedKey)
            {
                if (!node.Children.TryGetValue(ch, out var next))
                {
                    next = new TrieNode();
                    node.Children[ch] = next;
                }
                node = next;
            }
            node.DisplayName = displayName;
        }

        // Önekle başlayan kelimeleri en fazla "limit" kadar döndürür
        public List<string> StartsWith(string normalizedPrefix, int limit)
        {
            var result = new List<string>();
            var node = _root;
            foreach (var ch in normalizedPrefix)
            {
                if (!node.Children.TryGetValue(ch, out var next))
                {
                    return result;
                }
                node = next;
            }
            Collect(node, result, limit);
            return result;
        }

        // Derinlik öncelikli dolaşım: her düğümde kelime bitiyorsa topla
        private static void Collect(TrieNode node, List<string> result, int limit)
        {
            if (result.Count >= limit)
            {
                return;
            }
            if (node.DisplayName != null)
            {
                result.Add(node.DisplayName);
            }
            foreach (var key in node.Children.Keys.OrderBy(k => k))
            {
                Collect(node.Children[key], result, limit);
                if (result.Count >= limit)
                {
                    return;
                }
            }
        }
    }
}
