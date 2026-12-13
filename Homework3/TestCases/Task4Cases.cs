namespace Homework3.TestCases;

public static class Task4Cases
{
    public static IEnumerable<PrimeCase> Cases
    {
        get
        {
            yield return new PrimeCase("Example1", 4, 10, 3);
            yield return new PrimeCase("Example2", 3, 15, 14);
            yield return new PrimeCase("FirstWindow", 5, 10, 2);
            yield return new PrimeCase("SinglePrime", 1, 1, 2);
            yield return new PrimeCase("SingleComposite", 0, 1, 4);
            yield return new PrimeCase("ConsecutivePrimes", 2, 2, 2);
            yield return new PrimeCase("NoPrimes", 0, 3, 8);
            yield return new PrimeCase("TooManyPrimes", 4, 3, -1);
            yield return new PrimeCase("FullSearch", 1, 200, -1);
            yield return new PrimeCase("LargeFirstWindow", 1_270_607, 20_000_000, 2);
            yield return new PrimeCase("NearLimit", 1_163_032, 20_000_000, 19_997_912);
            yield return new PrimeCase("LargeFullSearch", 1_163_031, 20_000_000, -1);
        }
    }

    public sealed record PrimeCase(string Name, int M, int N, int Expected)
    {
        public override string ToString()
        {
            return Name;
        }
    }
}