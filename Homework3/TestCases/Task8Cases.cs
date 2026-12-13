namespace Homework3.TestCases;

public static class Task8Cases
{
    public static IEnumerable<GameCase> Cases
    {
        get
        {
            yield return new GameCase("Example1", [(1, 1)], 1);
            yield return new GameCase("Example2", [(1, 1), (1, 1)], 0);
            yield return new GameCase("Example3", [(1, 2), (3, 4), (5, 6)], 2);
            yield return new GameCase("SingleMaximum", [(3000, 3000)], 3000);
            yield return new GameCase("BlockOpponent", [(10, 1), (1, 100)], 0);
            yield return new GameCase("EqualSums", [(1, 9), (4, 6), (7, 3)], 2);
            yield return new GameCase("SecondWins", [(1, 10), (2, 20)], -8);
            yield return new GameCase("MixedOrder", [(5, 2), (1, 1), (8, 3), (2, 7)], 5);
            yield return new GameCase("AllMaximum", Enumerable.Repeat((3000, 3000), 300_000).ToArray(), 0);
            yield return new GameCase("MaxWin", Enumerable.Repeat((3000, 1), 300_000).ToArray(), 449_850_000);
            yield return new GameCase("MaxLoss", Enumerable.Repeat((1, 3000), 300_000).ToArray(), -449_850_000);
            yield return new GameCase("LargeOdd", Enumerable.Repeat((3000, 3000), 299_999).ToArray(), 3000);
            yield return new GameCase("LargeMixed", Enumerable.Range(0, 300_000)
                .Select(i => i % 2 == 0 ? (1, 1) : (3000, 1)).ToArray(), 224_925_000);
        }
    }

    public sealed record GameCase(string Name, (int A, int B)[] Columns, int Expected)
    {
        public override string ToString()
        {
            return Name;
        }
    }
}