using BenchmarkDotNet.Attributes;
using Homework3.Tasks;
using Homework3.TestCases;

namespace Homework3.Benchmarks;

public class Task11Benchmark
{
    [ParamsSource(typeof(Task11Cases), nameof(Task11Cases.Cases))]
    public Task11Cases.DistanceCase Data { get; set; } = null!;

    [Benchmark]
    public int Solve()
    {
        return Task11.Solve(Data.S, Data.T);
    }
}
