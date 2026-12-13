using Benchmark.Configs;
using BenchmarkDotNet.Running;
using Homework3.Benchmarks;
using Perfolizer.Horology;
using Perfolizer.Metrology;

namespace Homework3;

internal class Program
{
    private static void Main(string[] args)
    {

        if (args.Contains("--solve"))
        {
            Tasks.Task4.Solve();
            return;
        }

        BenchmarkRunner.Run<Task4Benchmark>(new MyConfig(
            timeUnit: TimeUnit.Millisecond,
            sizeUnit: SizeUnit.MB,
            hideMethods: true,
            launchCount: 1,
            warmupCount: 1,
            iterationCount: 3));

    }
}
