namespace Homework3.Tasks;

public static class Task14
{
    public static void Solve()
    {
        var size = Console.ReadLine()!.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        int n = int.Parse(size[0]);
        int m = int.Parse(size[1]);
        var costs = new int[n, m];
        for (int i = 0; i < n; i++)
        {
            var row = Console.ReadLine()!.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            for (int j = 0; j < m; j++)
                costs[i, j] = int.Parse(row[j]);
        }

        var (route, cost) = Solve(costs);
        Console.WriteLine(string.Join(" ", route));
        Console.WriteLine(cost);
    }

    public static (int[] Route, int Cost) Solve(int[,] costs)
    {
        int n = costs.GetLength(0);
        int m = costs.GetLength(1);
        var dp = (int[,])costs.Clone();

        // dp[i, j] включает стоимость текущего города и всего пути до конца.
        for (int j = m - 2; j >= 0; j--)
        {
            for (int i = 0; i < n; i++)
            {
                int next = BestRow(dp, j + 1, i - 1, i + 1);
                dp[i, j] += dp[next, j + 1];
            }
        }

        var route = new int[m];
        int row = BestRow(dp, 0, 0, n - 1);
        int cost = dp[row, 0];
        route[0] = row + 1;
        for (int j = 1; j < m; j++)
        {
            row = BestRow(dp, j, row - 1, row + 1);
            route[j] = row + 1;
        }

        return (route, cost);
    }

    private static int BestRow(int[,] dp, int column, int first, int last)
    {
        int best = Math.Max(0, first);
        last = Math.Min(dp.GetLength(0) - 1, last);
        // При равенстве сохраняем первую строку с минимальной стоимостью.
        for (int i = best + 1; i <= last; i++)
            if (dp[i, column] < dp[best, column])
                best = i;

        return best;
    }
}
