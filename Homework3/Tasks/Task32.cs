namespace Homework3.Tasks;

public static class Task32
{
    public static void Solve()
    {
        int n = int.Parse(Console.ReadLine()!);
        var children = new int[n][];
        for (int i = 0; i < n; i++)
        {
            var line = Console.ReadLine()!.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            children[i] = new int[line.Length - 1]; // Последний ноль завершает список.
            for (int j = 0; j < children[i].Length; j++)
                children[i][j] = int.Parse(line[j]);
        }

        Console.WriteLine(string.Join(" ", Solve(children)));
    }

    public static int[] Solve(int[][] children)
    {
        int n = children.Length;
        var remainingParents = new int[n + 1];
        foreach (var family in children)
            foreach (int child in family)
                remainingParents[child]++;

        var queue = new Algorithms.Structures.Queue<int>();
        for (int person = 1; person <= n; person++)
            if (remainingParents[person] == 0)
                queue.Enqueue(person);

        var order = new int[n];
        int index = 0;
        while (!queue.IsEmpty())
        {
            int parent = queue.Dequeue();
            order[index++] = parent;

            // Номера участников начинаются с 1, индексы списков — с 0.
            foreach (int child in children[parent - 1])
            {
                remainingParents[child]--;
                if (remainingParents[child] == 0)
                    queue.Enqueue(child);
            }
        }

        return order;
    }
}
