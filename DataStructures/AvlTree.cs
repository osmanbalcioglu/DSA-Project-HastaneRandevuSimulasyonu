namespace HastaneRandevuSimulasyonu.DataStructures
{
    public class AvlNode<TKey, TValue> where TKey : IComparable<TKey>
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }
        public int Height { get; set; } = 1;
        public AvlNode<TKey, TValue>? Left { get; set; }
        public AvlNode<TKey, TValue>? Right { get; set; }

        public AvlNode(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }
    }

    public class AvlTree<TKey, TValue> where TKey : IComparable<TKey>
    {
        private AvlNode<TKey, TValue>? _root;

        public int Count { get; private set; }

        public void Insert(TKey key, TValue value)
        {
            _root = InsertInternal(_root, key, value);
            Count++;
        }

        public bool Remove(TKey key)
        {
            bool removed = false;
            _root = RemoveInternal(_root, key, ref removed);
            if (removed) Count--;
            return removed;
        }

        public bool TryGetValue(TKey key, out TValue? value)
        {
            var current = _root;
            while (current != null)
            {
                int cmp = key.CompareTo(current.Key);
                if (cmp == 0)
                {
                    value = current.Value;
                    return true;
                }
                current = cmp < 0 ? current.Left : current.Right;
            }

            value = default;
            return false;
        }

        public List<TValue> InOrderTraversal()
        {
            var result = new List<TValue>();
            InOrderInternal(_root, result);
            return result;
        }

        private void InOrderInternal(AvlNode<TKey, TValue>? node, List<TValue> result)
        {
            if (node == null) return;
            InOrderInternal(node.Left, result);
            result.Add(node.Value);
            InOrderInternal(node.Right, result);
        }

        private int GetHeight(AvlNode<TKey, TValue>? node) => node?.Height ?? 0;

        private void UpdateHeight(AvlNode<TKey, TValue> node)
        {
            int leftH = GetHeight(node.Left);
            int rightH = GetHeight(node.Right);
            node.Height = 1 + (leftH > rightH ? leftH : rightH);
        }

        private int GetBalanceFactor(AvlNode<TKey, TValue>? node)
        {
            if (node == null) return 0;
            return GetHeight(node.Left) - GetHeight(node.Right);
        }

        private AvlNode<TKey, TValue> RotateRight(AvlNode<TKey, TValue> y)
        {
            var x = y.Left!;
            var t2 = x.Right;

            x.Right = y;
            y.Left = t2;

            UpdateHeight(y);
            UpdateHeight(x);
            return x;
        }

        private AvlNode<TKey, TValue> RotateLeft(AvlNode<TKey, TValue> x)
        {
            var y = x.Right!;
            var t2 = y.Left;

            y.Left = x;
            x.Right = t2;

            UpdateHeight(x);
            UpdateHeight(y);
            return y;
        }

        private AvlNode<TKey, TValue> Balance(AvlNode<TKey, TValue> node)
        {
            UpdateHeight(node);
            int balance = GetBalanceFactor(node);

            if (balance > 1)
            {
                if (GetBalanceFactor(node.Left) < 0)
                    node.Left = RotateLeft(node.Left!);
                return RotateRight(node);
            }

            if (balance < -1)
            {
                if (GetBalanceFactor(node.Right) > 0)
                    node.Right = RotateRight(node.Right!);
                return RotateLeft(node);
            }

            return node;
        }

        private AvlNode<TKey, TValue>? InsertInternal(AvlNode<TKey, TValue>? node, TKey key, TValue value)
        {
            if (node == null)
                return new AvlNode<TKey, TValue>(key, value);

            int cmp = key.CompareTo(node.Key);
            if (cmp < 0)
                node.Left = InsertInternal(node.Left, key, value);
            else if (cmp > 0)
                node.Right = InsertInternal(node.Right, key, value);
            else
            {
                node.Value = value;
                Count--;
                return node;
            }

            return Balance(node);
        }

        private AvlNode<TKey, TValue>? RemoveInternal(AvlNode<TKey, TValue>? node, TKey key, ref bool removed)
        {
            if (node == null) return null;

            int cmp = key.CompareTo(node.Key);
            if (cmp < 0)
                node.Left = RemoveInternal(node.Left, key, ref removed);
            else if (cmp > 0)
                node.Right = RemoveInternal(node.Right, key, ref removed);
            else
            {
                removed = true;
                if (node.Left == null || node.Right == null)
                {
                    return node.Left ?? node.Right;
                }

                var minRight = GetMinNode(node.Right);
                node.Key = minRight.Key;
                node.Value = minRight.Value;
                node.Right = RemoveInternal(node.Right, minRight.Key, ref removed);
            }

            return Balance(node);
        }

        private AvlNode<TKey, TValue> GetMinNode(AvlNode<TKey, TValue> node)
        {
            var current = node;
            while (current.Left != null)
                current = current.Left;
            return current;
        }
    }
}