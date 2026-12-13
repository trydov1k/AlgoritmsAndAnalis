using BenchmarkDotNet.Attributes;
using Homework3.Tasks;
using Homework3.TestCases;

namespace Homework3.Benchmarks;

public class Task25Benchmark
{
    [ParamsSource(typeof(Task25Cases), nameof(Task25Cases.Cases))]
    public Task25Cases.ScooterCase Data { get; set; } = null!;

    [Benchmark]
    public int Solve()
    {
        return Task25.Solve(Data.Heights);
    }
}
