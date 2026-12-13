using BenchmarkDotNet.Attributes;
using Homework3.Tasks;
using Homework3.TestCases;

namespace Homework3.Benchmarks;

public class Task14Benchmark
{
    [ParamsSource(typeof(Task14Cases), nameof(Task14Cases.Cases))]
    public Task14Cases.TripCase Data { get; set; } = null!;

    [Benchmark]
    public (int[] Route, int Cost) Solve()
    {
        return Task14.Solve(Data.Costs);
    }
}
