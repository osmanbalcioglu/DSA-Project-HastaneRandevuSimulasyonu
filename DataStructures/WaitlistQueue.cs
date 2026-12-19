using HastaneRandevuSimulasyonu.Models;

namespace HastaneRandevuSimulasyonu.DataStructures
{
    public class WaitlistQueue
    {
        private readonly Queue<WaitlistEntry> _queue = new();

        public int Count => _queue.Count;

        public bool IsEmpty => _queue.Count == 0;

        public void Enqueue(WaitlistEntry entry)
        {
            if (entry == null) return;
            _queue.Enqueue(entry);
        }

        public WaitlistEntry? Dequeue()
        {
            return _queue.Count > 0 ? _queue.Dequeue() : null;
        }

        public WaitlistEntry? Peek()
        {
            return _queue.Count > 0 ? _queue.Peek() : null;
        }

        public List<WaitlistEntry> ToList()
        {
            return _queue.ToList();
        }
    }
}