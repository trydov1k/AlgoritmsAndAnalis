namespace Homework3.Tasks;

public static class Task4
{
    private const int MaxStart = 20_000_000;

    public static void Solve()
    {
        var input = Console.In.ReadToEnd()
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < input.Length; i += 2)
            Console.WriteLine(Solve(int.Parse(input[i]), int.Parse(input[i + 1])));
    }

    public static int Solve(int m, int n)
    {
        if (m < 0 || n < 1 || m > n) return -1;

        var isPrime = Sieve((long)MaxStart + n - 1);
        int count = 0;
        for (long x = 2; x <= (long)n + 1; x++)
            if (isPrime[x])
                count++;

        if (count == m) return 2;

        for (int k = 3; k <= MaxStart; k++)
        {
            if (isPrime[k - 1]) count--;
            if (isPrime[(long)k + n - 1]) count++;
            if (count == m) return k;
        }

        return -1;
    }

    private static bool[] Sieve(long maximum)
    {
        var isPrime = new bool[maximum + 1];
        for (long i = 2; i <= maximum; i++)
            isPrime[i] = true;

        for (long p = 2; p * p <= maximum; p++)  // Идем до корня из maximum
        {
            if (!isPrime[p]) continue;

            for (long i = p * p; i <= maximum; i += p)
                isPrime[i] = false;
        }

        return isPrime;
    }
}
