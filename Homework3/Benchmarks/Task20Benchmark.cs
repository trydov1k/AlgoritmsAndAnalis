using BenchmarkDotNet.Attributes;
using Homework3.Tasks;
using Homework3.TestCases;

namespace Homework3.Benchmarks;

public class Task20Benchmark
{
    [ParamsSource(typeof(Task20Cases), nameof(Task20Cases.Cases))]
    public Task20Cases.SumCase Data { get; set; } = null!;

    [Benchmark]
    public int Solve()
    {
        return Task20.Solve(Data.S);
    }
}
