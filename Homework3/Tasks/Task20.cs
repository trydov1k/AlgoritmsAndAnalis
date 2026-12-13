namespace Homework3.Tasks;

public static class Task20
{
    public static void Solve()
    {
        Console.WriteLine(Solve(int.Parse(Console.ReadLine()!)));
    }

    public static int Solve(int s)
    {
        // dp[i, sum] — количество записей из i цифр с заданной суммой.
        var dp = new int[10, s + 1];
        dp[0, 0] = 1;

        for (int i = 1; i <= 9; i++) // единицы, десятки, сотни, ..., 10^9
            for (int sum = 0; sum <= s; sum++)
                for (int digit = 0; digit <= 9 && digit <= sum; digit++)
                    dp[i, sum] += dp[i - 1, sum - digit];

        // Единственное десятизначное число в диапазоне — миллиард.
        return dp[9, s] + (s == 1 ? 1 : 0);
    }
}
