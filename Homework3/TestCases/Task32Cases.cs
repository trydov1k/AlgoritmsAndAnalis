namespace Homework3.TestCases;

public static class Task32Cases
{
    public static IEnumerable<FamilyCase> Cases
    {
        get
        {
            yield return new FamilyCase("Example", [[], [4,5,1], [1], [5,3], [3]]);
            yield return new FamilyCase("Single", [[]]);
            yield return new FamilyCase("ReversePair", [[], [1]]);
            yield return new FamilyCase("SharedChild", [[3], [3], []]);
            yield return new FamilyCase("Diamond", [[3,2], [4], [4], []]);
            yield return new FamilyCase("SeparateFamilies", [[2], [], [], [3], []]);
            yield return new FamilyCase("LateParent", [[], [1], [1], [3], [4]]);
            yield return new FamilyCase("MaxIndependent", Build((p, c) => false));
            yield return new FamilyCase("MaxChain", Build((p, c) => p == c + 1));
            yield return new FamilyCase("MaxChildren", Build((p, c) => p == 100 && c < 100));
            yield return new FamilyCase("MaxParents", Build((p, c) => p > 1 && c == 1));
            yield return new FamilyCase("MaxDense", Build((p, c) => p > c));
        }
    }

    private static int[][] Build(Func<int, int, bool> isParent)
    {
        return Enumerable.Range(1, 100).Select(p =>
            Enumerable.Range(1, 100).Where(c => isParent(p, c)).ToArray()).ToArray();
    }

    public sealed record FamilyCase(string Name, int[][] Children)
    {
        public override string ToString() => Name;
    }
}
