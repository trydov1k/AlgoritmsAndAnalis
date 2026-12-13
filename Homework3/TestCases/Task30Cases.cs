namespace Homework3.TestCases;

public static class Task30Cases
{
    public static IEnumerable<TeamCase> Cases
    {
        get
        {
            yield return new TeamCase("Example", [[2,3], [3,1], [1,2,4,5], [3], [3], [7], [6]]);
            yield return new TeamCase("Pair", [[2], [1]]);
            yield return new TeamCase("Triangle", [[2,3], [1,3], [1,2]]);
            yield return new TeamCase("TwoPairs", [[2], [1], [4], [3]]);
            yield return new TeamCase("Cycle", [[2,4], [1,3], [2,4], [1,3]]);
            yield return new TeamCase("Chain", [[2], [1,3], [2,4], [3,5], [4]]);
            yield return new TeamCase("MaxStar", Build((i, j) => i == 1 || j == 1));
            yield return new TeamCase("MaxChain", Build((i, j) => Math.Abs(i - j) == 1));
            yield return new TeamCase("MaxPairs", Build((i, j) => (i - 1) / 2 == (j - 1) / 2));
            yield return new TeamCase("MaxComplete", Build((i, j) => true));
            // Дополнительная проверка защитной ветви вне гарантированных входных данных.
            yield return new TeamCase("Isolated", [[2], [1], []], false);
        }
    }

    private static int[][] Build(Func<int, int, bool> connected)
    {
        return Enumerable.Range(1, 100).Select(i =>
            Enumerable.Range(1, 100).Where(j => i != j && connected(i, j)).ToArray()).ToArray();
    }

    public sealed record TeamCase(string Name, int[][] Friends, bool Possible = true)
    {
        public override string ToString() => Name;
    }
}
