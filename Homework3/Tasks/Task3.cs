using Algorithms.Algorithms.Sorters;

namespace Homework3.Tasks;

public static class Task3
{
    public static void Solve()
    {
        var input = Console.In.ReadToEnd()
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var limit = int.Parse(input[0]);
        var n = int.Parse(input[1]);
        var points = new int[n];
        for (var i = 0; i < n; i++)
            points[i] = int.Parse(input[i + 2]);

        Console.WriteLine(Solve(limit, points));
    }

    public static int Solve(int limit, int[] points)
    {
        Sorters.QuickSortInPlace(points);

        var groups = 0;
        var i = 0;

        while (i < points.Length)
        {
            // Все точки группы могут встретиться в sorted[i] + limit.
            var right = points[i] + 2 * limit;
            groups++;
            while (i < points.Length && points[i] <= right)
                i++;
        }

        return groups;
    }
}
