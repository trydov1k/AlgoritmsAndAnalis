namespace Homework3.TestCases;

public static class Task14Cases
{
    public static IEnumerable<TripCase> Cases
    {
        get
        {
            yield return new TripCase("Example1", new int[,]
            {
                {1, 7, 4, 3}, {5, 1, 6, 7}, {4, 1, 9, 2}, {7, 3, 7, 5}, {8, 2, 4, 1}
            }, [1, 2, 1, 1], 9);
            yield return new TripCase("Example2", new int[,]
            {
                {3, 4, 6, 2, 8, 6}, {6, 1, 8, 2, 7, 4}, {5, 9, 3, 9, 9, 5},
                {8, 4, 1, 3, 9, 6}, {3, 7, 2, 8, 6, 4}
            }, [1, 2, 3, 2, 2, 2], 20);
            yield return new TripCase("Zero", new int[3, 3], [1, 1, 1], 0);
            yield return new TripCase("Down", new int[,]
                {{-5, 2, 2}, {2, -4, 2}, {2, 2, -3}}, [1, 2, 3], -12);
            yield return new TripCase("Up", new int[,]
                {{9, 9, 1}, {9, 2, 9}, {3, 9, 9}}, [3, 2, 1], 6);
            yield return new TripCase("NoWrap", new int[,]
                {{-10, 0, 0}, {0, 1, 0}, {0, -5, 0}}, [1, 1, 1], -10);
            yield return new TripCase("TieStart", new int[,]
                {{0, 9, 9}, {9, 1, 9}, {0, 9, 0}}, [1, 2, 3], 1);
            yield return new TripCase("TieNext", new int[,]
                {{9, 3, 0}, {0, 9, 9}, {9, 1, 2}}, [2, 1, 1], 3);
            yield return new TripCase("LookAhead", new int[,]
                {{0, 0, 0}, {9, 2, 9}, {9, 9, -10}}, [1, 2, 3], -8);

            foreach (int value in new[] {1000, -1000})
            {
                var costs = new int[150, 1000];
                for (int i = 0; i < 150; i++)
                    for (int j = 0; j < 1000; j++)
                        costs[i, j] = value;
                yield return new TripCase(value > 0 ? "MaxPositive" : "MaxNegative",
                    costs, Enumerable.Repeat(1, 1000).ToArray(), value * 1000);
            }

            var mixed = new int[150, 1000];
            var route = new int[1000];
            for (int j = 0; j < 1000; j++)
            {
                route[j] = 150 - j % 2;
                for (int i = 0; i < 150; i++)
                    mixed[i, j] = i + 1 == route[j] ? -1000 : 1000;
            }
            yield return new TripCase("MaxZigzag", mixed, route, -1_000_000);
        }
    }

    public sealed record TripCase(string Name, int[,] Costs, int[] Route, int Cost)
    {
        public override string ToString() => Name;
    }
}
