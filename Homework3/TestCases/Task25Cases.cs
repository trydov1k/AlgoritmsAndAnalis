namespace Homework3.TestCases;

public static class Task25Cases
{
    public static IEnumerable<ScooterCase> Cases
    {
        get
        {
            yield return new ScooterCase("Example", new int[,]
                {{3,1,4,1,5}, {9,2,6,5,3}, {5,9,7,9,3}}, 5);
            yield return new ScooterCase("Single", new int[,] {{1000}}, 0);
            yield return new ScooterCase("Up", new int[,] {{0, 1000}}, 1000);
            yield return new ScooterCase("Down", new int[,] {{1000}, {0}}, 0);
            yield return new ScooterCase("Hills", new int[,] {{3, 8, 1, 7, 2}}, 11);
            yield return new ScooterCase("NoDiagonal", new int[,] {{0, 9}, {4, 0}}, 4);
            yield return new ScooterCase("Detour", new int[,] {{1,9,1}, {2,3,1}, {9,9,4}}, 5);
            yield return new ScooterCase("MoveLeft", new int[,]
                {{0,0,0}, {9,9,0}, {0,0,0}, {0,9,9}, {0,0,0}}, 0);
            yield return new ScooterCase("MoveUp", new int[,]
                {{0,9,0,0,0}, {0,9,0,9,0}, {0,0,0,9,0}}, 0);
            yield return new ScooterCase("MaxFlat", new int[1000, 1000], 0);
            var high = new int[1000, 1000];
            var alternating = new int[1000, 1000];
            for (int i = 0; i < 1000; i++)
                for (int j = 0; j < 1000; j++)
                {
                    high[i, j] = 1000;
                    alternating[i, j] = (i + j) % 2 * 1000;
                }

            yield return new ScooterCase("MaxHeight", high, 0);
            // 1998 шагов, каждый второй переход требует 1000 единиц энергии.
            yield return new ScooterCase("MaxAlternating", alternating, 999_000);
        }
    }

    public sealed record ScooterCase(string Name, int[,] Heights, int Expected)
    {
        public override string ToString() => Name;
    }
}
