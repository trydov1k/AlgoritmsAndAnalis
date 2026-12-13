using BenchmarkDotNet.Attributes;
using Homework3.Tasks;
using Homework3.TestCases;

namespace Homework3.Benchmarks;

public class Task8Benchmark
{
    [ParamsSource(typeof(Task8Cases), nameof(Task8Cases.Cases))]
    public Task8Cases.GameCase Data { get; set; } = null!;

    [Benchmark]
    public int Solve()
    {
        return Task8.Solve(Data.Columns);
    }
}
