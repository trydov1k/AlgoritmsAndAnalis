using Algorithms.Algorithms.Sorters;

namespace Homework3.Tasks;

public static class Task8
{
    public static void Solve()
    {
        if (File.Exists("INPUT.TXT"))
        {
            using var input = File.OpenText("INPUT.TXT");
            File.WriteAllText("OUTPUT.TXT", ReadGame(input).ToString());
            return;
        }

        Console.WriteLine(ReadGame(Console.In));
    }

    private static int ReadGame(TextReader input)
    {
        var n = int.Parse(input.ReadLine()!);
        var columns = new (int A, int B)[n];
        for (var i = 0; i < n; i++)
        {
            var line = input.ReadLine().AsSpan().Trim();
            var space = line.IndexOf(' ');
            columns[i] = (int.Parse(line[..space]), int.Parse(line[(space + 1)..]));
        }

        return Solve(columns);
    }

    public static int Solve((int A, int B)[] columns)
    {
        var sums = new int[columns.Length];
        var result = 0;
        for (var i = 0; i < columns.Length; i++)
        {
            sums[i] = columns[i].A + columns[i].B;
            result -= columns[i].B;
        }

        // Каждый выбор первого игрока заменяет вклад -B на +A.
        var sorted = Sorters.CountingSort(sums, 6001);
        for (var i = sorted.Length - 1; i >= 0; i -= 2)
            result += sorted[i];

        return result;
    }
}