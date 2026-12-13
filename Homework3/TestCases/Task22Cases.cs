using Edge = Homework3.Tasks.Task22.Edge;

namespace Homework3.TestCases;

public static class Task22Cases
{
    public static IEnumerable<NetworkCase> Cases
    {
        get
        {
            yield return new NetworkCase("Example1", 4,
                [new(1,2,5), new(1,3,6), new(2,4,8), new(3,4,3)], 19);
            yield return new NetworkCase("Example2", 3, [new(1,2,1), new(1,2,2), new(2,3,1)], 3);
            yield return new NetworkCase("Example3", 2, [], null);
            yield return new NetworkCase("Single", 1, [], 0);
            yield return new NetworkCase("LoopsOnly", 2, [new(1,1,10000), new(2,2,10000)], null);
            yield return new NetworkCase("ZeroBridge", 3, [new(1,2,0), new(3,2,7)], 7);
            yield return new NetworkCase("Parallel", 2, [new(1,2,10), new(2,1,3), new(1,1,10000)], 10);
            yield return new NetworkCase("Cycle", 4,
                [new(1,2,9), new(2,3,8), new(3,1,7), new(3,4,1)], 18);
            yield return new NetworkCase("TwoComponents", 4, [new(1,2,5), new(3,4,6)], null);
            yield return new NetworkCase("MaxEmpty", 1000, [], null);
            yield return new NetworkCase("MaxWeight", 1000, LargeGraph(1000, 10000), 9_990_000);
            yield return new NetworkCase("MaxZero", 1000, LargeGraph(1000, 0), 0);
            yield return new NetworkCase("MaxDisconnected", 1000, LargeGraph(999, 10000), null);
        }
    }

    // Первые n - 1 рёбер образуют цепь. Остальные соединяют более дальние вершины.
    private static Edge[] LargeGraph(int n, int weight)
    {
        var edges = new Edge[100_000];
        int index = 0;
        for (int gap = 1; index < edges.Length; gap++)
            for (int u = 1; u + gap <= n && index < edges.Length; u++)
                edges[index++] = new Edge(u, u + gap, weight);
        return edges;
    }

    public sealed record NetworkCase(string Name, int N, Edge[] Edges, int? Expected)
    {
        public override string ToString() => Name;
    }
}
