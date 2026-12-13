namespace Homework3.TestCases;

public static class Task3Cases
{
    public static IEnumerable<DanceCase> Cases
    {
        get
        {
            yield return new DanceCase("Example", 10, [30, 3, 14, 19, 21], 2);
            yield return new DanceCase("SinglePoint", 0, [-7], 1);
            yield return new DanceCase("ZeroLimit", 0, [3, -1, 3, 0, -1], 3);
            yield return new DanceCase("AllEqual", 5, [7, 7, 7, 7], 1);
            yield return new DanceCase("ExactBoundary", 5, [-5, 0, 5], 1);
            yield return new DanceCase("BeyondBoundary", 5, [-5, 6], 2);
            yield return new DanceCase("Chain", 2, [12, 8, 4, 0], 2);
            yield return new DanceCase("SeparatePoints", 1, [9, 0, 6, 3], 4);
            yield return new DanceCase("ExtremeCoordinates", 100_000_000,
                [-1_000_000_000, -800_000_000, 0, 1_000_000_000], 3);
            yield return new DanceCase("MaximumCount", 1,
                Enumerable.Range(0, 10_000).Reverse().ToArray(), 3334);
            yield return new DanceCase("AllMaximum", 100_000_000,
                Enumerable.Repeat(1_000_000_000, 10_000).ToArray(), 1);
            yield return new DanceCase("MaxCountBothEnds", 100_000_000,
                Enumerable.Range(0, 10_000)
                    .Select(i => i % 2 == 0 ? -1_000_000_000 : 1_000_000_000)
                    .ToArray(), 2);

            // Перестановка 10 000 разных координат на всём отрезке.
            // В группу помещается ровно 1000 соседних точек после сортировки.
            var spread = new int[10_000];
            for (var i = 0; i < spread.Length; i++)
                spread[i * 7919 % spread.Length] =
                    (int)(-1_000_000_000L + i * 2_000_000_000L / (spread.Length - 1));

            yield return new DanceCase("MaxCountFullRange", 100_000_000, spread, 10);
            yield return new DanceCase("MaxGroups", 0, spread, 10_000);
        }
    }

    public sealed record DanceCase(string Name, int Limit, int[] Points, int Expected)
    {
        public override string ToString()
        {
            return Name;
        }
    }
}