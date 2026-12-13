namespace Homework3.Tasks;

public static class Task30
{
    public static void Solve()
    {
        int n = int.Parse(Console.ReadLine()!);
        var friends = new int[n][];
        for (int i = 0; i < n; i++)
        {
            var line = Console.ReadLine()!.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            friends[i] = new int[line.Length - 1]; // Последний ноль завершает список.
            for (int j = 0; j < friends[i].Length; j++)
                friends[i][j] = int.Parse(line[j]);
        }

        var first = Solve(friends);
        Console.WriteLine(first.Length);
        if (first.Length > 0)
            Console.WriteLine(string.Join(" ", first));
    }

    public static int[] Solve(int[][] friends)
    {
        int n = friends.Length;
        var team = new int[n + 1];
        var queue = new Algorithms.Structures.Queue<int>();
        int count = 0;

        for (int start = 1; start <= n; start++)
        {
            if (team[start] != 0) continue;
            team[start] = 1;
            count++;
            queue.Enqueue(start);

            while (!queue.IsEmpty())
            {
                int person = queue.Dequeue();
                foreach (int friend in friends[person - 1])
                {
                    // Уже распределённые друзья могут играть в одной команде.
                    if (team[friend] != 0) continue;
                    team[friend] = team[person] == 1 ? 2 : 1;
                    if (team[friend] == 1) count++;
                    queue.Enqueue(friend);
                }

                // Если у начальной вершины нет соседей, разделение невозможно.
                if (person == start && queue.IsEmpty()) return [];
            }
        }

        var first = new int[count];
        int index = 0;
        for (int i = 1; i <= n; i++)
            if (team[i] == 1)
                first[index++] = i;

        return first;
    }
}
