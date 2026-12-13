namespace Homework3.Tasks;

public static class Task25
{
    public static void Solve()
    {
        var size = Console.ReadLine()!.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        int n = int.Parse(size[0]);
        int m = int.Parse(size[1]);
        var heights = new int[n, m];
        for (int i = 0; i < n; i++)
        {
            var row = Console.ReadLine()!.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            for (int j = 0; j < m; j++)
                heights[i, j] = int.Parse(row[j]);
        }

        Console.WriteLine(Solve(heights));
    }

    public static int Solve(int[,] heights)
    {
        int n = heights.GetLength(0);
        int m = heights.GetLength(1);
        var energy = new int[n, m];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
                energy[i, j] = int.MaxValue;

        var queue = new Algorithms.Structures.PriorityQueue<(int Row, int Col, int Cost), int>();
        energy[0, 0] = 0;
        queue.Enqueue((0, 0, 0), 0);

        while (queue.Count > 0)
        {
            var (row, col, cost) = queue.Dequeue();
            if (cost != energy[row, col]) continue;
            if (row == n - 1 && col == m - 1) return cost;

            Visit(row - 1, col);
            Visit(row + 1, col);
            Visit(row, col - 1);
            Visit(row, col + 1);

            void Visit(int i, int j)
            {
                if (i < 0 || i >= n || j < 0 || j >= m) return;

                int next = cost + Math.Max(0, heights[i, j] - heights[row, col]);
                if (next >= energy[i, j]) return;

                energy[i, j] = next;
                queue.Enqueue((i, j, next), next);
            }
        }

        return energy[n - 1, m - 1];
    }
}
