namespace Homework3.TestCases;

public static class Task11Cases
{
    public static IEnumerable<DistanceCase> Cases
    {
        get
        {
            yield return new DistanceCase("Example1", "abacaba", "abaabc", 2);
            // В условии указано 3, но достаточно вставить k и заменить y на a.
            yield return new DistanceCase("Example2", "innokentiy", "innokkentia", 2);
            yield return new DistanceCase("Example3", "r", "x", 1);
            yield return new DistanceCase("Equal", "hello", "hello", 0);
            yield return new DistanceCase("Insertion", "cat", "cart", 1);
            yield return new DistanceCase("Deletion", "cart", "cat", 1);
            yield return new DistanceCase("Swap", "ab", "ba", 2);
            yield return new DistanceCase("Mixed", "kitten", "sitting", 3);
            yield return new DistanceCase("Empty", "", "", 0);

            var a = new string('a', 1000);
            yield return new DistanceCase("MaxInsertions", "", a, 1000);
            yield return new DistanceCase("MaxDeletions", a, "", 1000);
            yield return new DistanceCase("MaxEqual", a, a, 0);
            yield return new DistanceCase("MaxDifferent", a, new string('z', 1000), 1000);
            var alternating = string.Concat(Enumerable.Repeat("ab", 500));
            yield return new DistanceCase("MaxShift", alternating, alternating[1..] + "a", 2);
        }
    }

    public sealed record DistanceCase(string Name, string S, string T, int Expected)
    {
        public override string ToString() => Name;
    }
}
