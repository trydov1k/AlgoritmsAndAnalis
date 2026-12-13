namespace Homework3.Tasks;

public static class Task11
{
    public static void Solve()
    {
        var s = Console.ReadLine()!;
        var t = Console.ReadLine()!;
        Console.WriteLine(Solve(s, t));
    }

    public static int Solve(string s, string t)
    {
        var d = new int[s.Length + 1, t.Length + 1];
        for (int i = 0; i <= s.Length; i++)
            d[i, 0] = i;
        for (int j = 0; j <= t.Length; j++)
            d[0, j] = j;

        for (int i = 1; i <= s.Length; i++)
        {
            for (int j = 1; j <= t.Length; j++)
            {
                int deletion = d[i - 1, j] + 1;
                int insertion = d[i, j - 1] + 1;
                int replacement = d[i - 1, j - 1] + (s[i - 1] == t[j - 1] ? 0 : 1);
                d[i, j] = Math.Min(Math.Min(deletion, insertion), replacement);
            }
        }

        return d[s.Length, t.Length];
    }
}
