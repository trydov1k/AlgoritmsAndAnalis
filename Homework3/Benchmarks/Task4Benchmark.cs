using BenchmarkDotNet.Attributes;
using Homework3.Tasks;
using Homework3.TestCases;

namespace Homework3.Benchmarks;

public class Task4Benchmark
{
    [ParamsSource(typeof(Task4Cases), nameof(Task4Cases.Cases))]
    public Task4Cases.PrimeCase Data { get; set; } = null!;

    [Benchmark]
    public int Solve()
    {
        return Task4.Solve(Data.M, Data.N);
    }
}
