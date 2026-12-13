using Benchmark.Configs;
using BenchmarkDotNet.Running;
using Homework3.Benchmarks;
using Homework3.Tasks;
using Perfolizer.Horology;
using Perfolizer.Metrology;

namespace Homework3;

internal class Program
{
    private static void Main(string[] args)
    {
        if (args.Contains("--solve"))
        {
            Task14.Solve();
            return;
        }

        BenchmarkRunner.Run<Task14Benchmark>(new MyConfig(
            timeUnit: TimeUnit.Millisecond,
            sizeUnit: SizeUnit.KB,
            hideMethods: true,
            launchCount: 1,
            warmupCount: 1,
            iterationCount: 3));
    }
}
