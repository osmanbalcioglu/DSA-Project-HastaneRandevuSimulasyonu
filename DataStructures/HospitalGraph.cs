namespace HastaneRandevuSimulasyonu.DataStructures
{
    public class GraphEdge
    {
        public string TargetCode { get; set; } = string.Empty;
        public double Weight { get; set; }
    }

    public class ShortestPathResult
    {
        public bool IsReachable { get; set; }
        public double TotalDistance { get; set; }
        public List<string> PathCodes { get; set; } = new();
    }

    public class HospitalGraph
    {
        private readonly Dictionary<string, List<GraphEdge>> _adjacencyList = new(StringComparer.OrdinalIgnoreCase);

        public void AddLocation(string locationCode)
        {
            if (string.IsNullOrWhiteSpace(locationCode)) return;
            if (!_adjacencyList.ContainsKey(locationCode))
            {
                _adjacencyList[locationCode] = new List<GraphEdge>();
            }
        }

        public void AddUndirectedEdge(string fromCode, string toCode, double distanceMeters)
        {
            if (distanceMeters < 0) return;
            AddLocation(fromCode);
            AddLocation(toCode);

            _adjacencyList[fromCode].Add(new GraphEdge { TargetCode = toCode, Weight = distanceMeters });
            _adjacencyList[toCode].Add(new GraphEdge { TargetCode = fromCode, Weight = distanceMeters });
        }

        public ShortestPathResult FindShortestPath(string startCode, string endCode)
        {
            if (!_adjacencyList.ContainsKey(startCode) || !_adjacencyList.ContainsKey(endCode))
            {
                return new ShortestPathResult { IsReachable = false };
            }

            if (string.Equals(startCode, endCode, StringComparison.OrdinalIgnoreCase))
            {
                return new ShortestPathResult
                {
                    IsReachable = true,
                    TotalDistance = 0,
                    PathCodes = new List<string> { startCode }
                };
            }

            var distances = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            var previous = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            var priorityQueue = new PriorityQueue<string, double>();

            foreach (var node in _adjacencyList.Keys)
            {
                distances[node] = double.PositiveInfinity;
                previous[node] = null;
            }

            distances[startCode] = 0;
            priorityQueue.Enqueue(startCode, 0);

            while (priorityQueue.Count > 0)
            {
                priorityQueue.TryDequeue(out string? current, out double currentDist);
                if (current == null || currentDist > distances[current])
                    continue;

                if (string.Equals(current, endCode, StringComparison.OrdinalIgnoreCase))
                    break;

                foreach (var edge in _adjacencyList[current])
                {
                    double newDist = currentDist + edge.Weight;
                    if (newDist < distances[edge.TargetCode])
                    {
                        distances[edge.TargetCode] = newDist;
                        previous[edge.TargetCode] = current;
                        priorityQueue.Enqueue(edge.TargetCode, newDist);
                    }
                }
            }

            if (double.IsInfinity(distances[endCode]))
            {
                return new ShortestPathResult { IsReachable = false };
            }

            var path = new List<string>();
            string? step = endCode;
            while (step != null)
            {
                path.Add(step);
                previous.TryGetValue(step, out step);
            }
            path.Reverse();

            return new ShortestPathResult
            {
                IsReachable = true,
                TotalDistance = distances[endCode],
                PathCodes = path
            };
        }
    }
}