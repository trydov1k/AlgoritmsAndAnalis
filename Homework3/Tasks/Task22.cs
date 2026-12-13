namespace Homework3.Tasks;

public static class Task22
{
    public readonly record struct Edge(int U, int V, int Weight);

    public static void Solve()
    {
        var size = Console.ReadLine()!.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        int n = int.Parse(size[0]);
        var edges = new Edge[int.Parse(size[1])];
        for (int i = 0; i < edges.Length; i++)
        {
            var line = Console.ReadLine()!.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            edges[i] = new Edge(int.Parse(line[0]), int.Parse(line[1]), int.Parse(line[2]));
        }

        Console.WriteLine(Solve(n, edges)?.ToString() ?? "Oops! I did it again");
    }

    public static int? Solve(int n, Edge[] edges)
    {
        // -1 означает отсутствие ребра, так как нулевой вес допустим.
        var weights = new int[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                weights[i, j] = -1;

        foreach (var edge in edges)
        {
            int u = edge.U - 1, v = edge.V - 1;
            if (u != v && edge.Weight > weights[u, v])
                weights[u, v] = weights[v, u] = edge.Weight;
        }

        // Алгоритм Прима для максимального остовного дерева.
        var visited = new bool[n];
        var best = new int[n];
        Array.Fill(best, -1);
        best[0] = 0;
        int total = 0;
        for (int step = 0; step < n; step++)
        {
            int next = -1;
            for (int v = 0; v < n; v++)
                if (!visited[v] && (next == -1 || best[v] > best[next]))
                    next = v;

            if (best[next] == -1) return null;
            visited[next] = true;
            total += best[next];

            for (int v = 0; v < n; v++)
                if (!visited[v] && weights[next, v] > best[v])
                    best[v] = weights[next, v];
        }

        return total;
    }
}
