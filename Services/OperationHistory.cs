using HastaneRandevuSimulasyonu.DataStructures;

namespace HastaneRandevuSimulasyonu.Services
{
    // Uygulama genelinde tek bir işlem yığını (LIFO). Tekil (singleton) olduğu için
    // sayfa yenilemelerinde ve farklı isteklerde geri alma geçmişi korunur.
    public class OperationHistory
    {
        private readonly object _sync = new();
        private readonly OperationStack _stack = new();

        public void Record(string actionType, string description)
        {
            lock (_sync)
            {
                _stack.Push(actionType, description);
            }
        }

        public OperationLog? Undo()
        {
            lock (_sync)
            {
                return _stack.Pop();
            }
        }

        public List<OperationLog> Snapshot()
        {
            lock (_sync)
            {
                return _stack.ToList();
            }
        }
    }
}
