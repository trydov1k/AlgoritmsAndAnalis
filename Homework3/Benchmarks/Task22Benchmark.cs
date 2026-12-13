using BenchmarkDotNet.Attributes;
using Homework3.Tasks;
using Homework3.TestCases;

namespace Homework3.Benchmarks;

public class Task22Benchmark
{
    [ParamsSource(typeof(Task22Cases), nameof(Task22Cases.Cases))]
    public Task22Cases.NetworkCase Data { get; set; } = null!;

    [Benchmark]
    public int? Solve()
    {
        return Task22.Solve(Data.N, Data.Edges);
    }
}
