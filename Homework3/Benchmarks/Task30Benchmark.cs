using BenchmarkDotNet.Attributes;
using Homework3.Tasks;
using Homework3.TestCases;

namespace Homework3.Benchmarks;

public class Task30Benchmark
{
    [ParamsSource(typeof(Task30Cases), nameof(Task30Cases.Cases))]
    public Task30Cases.TeamCase Data { get; set; } = null!;

    [Benchmark]
    public int[] Solve()
    {
        return Task30.Solve(Data.Friends);
    }
}
