using BenchmarkDotNet.Attributes;
using Homework3.Tasks;
using Homework3.TestCases;

namespace Homework3.Benchmarks;

public class Task3Benchmark
{
    [ParamsSource(typeof(Task3Cases), nameof(Task3Cases.Cases))]
    public Task3Cases.DanceCase Data { get; set; } = null!;

    [Benchmark]
    public int Solve()
    {
        return Task3.Solve(Data.Limit, Data.Points);
    }
}
