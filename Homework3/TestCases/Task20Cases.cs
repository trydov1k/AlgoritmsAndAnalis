namespace Homework3.TestCases;

public static class Task20Cases
{
    public static IEnumerable<SumCase> Cases
    {
        get
        {
            yield return new SumCase(1, 10);
            yield return new SumCase(2, 45);
            yield return new SumCase(9, 24_310);
            yield return new SumCase(10, 43_749);
            yield return new SumCase(20, 2_714_319);
            yield return new SumCase(30, 22_505_751);
            yield return new SumCase(40, 45_433_800);
            yield return new SumCase(41, 45_433_800);
            yield return new SumCase(71, 43_749);
            yield return new SumCase(79, 45);
            yield return new SumCase(80, 9);
            yield return new SumCase(81, 1);
        }
    }

    public sealed record SumCase(int S, int Expected)
    {
        public override string ToString() => $"S={S:D2}";
    }
}
