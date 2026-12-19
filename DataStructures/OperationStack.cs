namespace HastaneRandevuSimulasyonu.DataStructures
{
    public class OperationLog
    {
        public string ActionType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }

    public class OperationStack
    {
        private readonly Stack<OperationLog> _stack = new();

        public int Count => _stack.Count;

        public bool IsEmpty => _stack.Count == 0;

        public void Push(string actionType, string description)
        {
            _stack.Push(new OperationLog
            {
                ActionType = actionType,
                Description = description,
                Timestamp = DateTime.Now
            });
        }

        public OperationLog? Pop()
        {
            return _stack.Count > 0 ? _stack.Pop() : null;
        }

        public OperationLog? Peek()
        {
            return _stack.Count > 0 ? _stack.Peek() : null;
        }

        public List<OperationLog> ToList()
        {
            return _stack.ToList();
        }
    }
}