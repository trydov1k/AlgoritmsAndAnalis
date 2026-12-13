using BenchmarkDotNet.Attributes;
using Homework3.Tasks;
using Homework3.TestCases;

namespace Homework3.Benchmarks;

public class Task32Benchmark
{
    [ParamsSource(typeof(Task32Cases), nameof(Task32Cases.Cases))]
    public Task32Cases.FamilyCase Data { get; set; } = null!;

    [Benchmark]
    public int[] Solve()
    {
        return Task32.Solve(Data.Children);
    }
}
