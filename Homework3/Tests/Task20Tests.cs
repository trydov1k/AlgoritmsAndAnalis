using FluentAssertions;
using Homework3.Tasks;
using Homework3.TestCases;
using NUnit.Framework;

namespace Homework3.Tests;

[TestFixture]
public class Task20Tests
{
    [TestCaseSource(typeof(Task20Cases), nameof(Task20Cases.Cases))]
    public void Solve_CountsNumbersWithDigitSum(Task20Cases.SumCase data)
    {
        Task20.Solve(data.S).Should().Be(data.Expected);
    }

    [Test]
    public void AllSums_CoverOneBillionNumbers()
    {
        long total = 0;
        for (int s = 1; s <= 81; s++)
            total += Task20.Solve(s);

        total.Should().Be(1_000_000_000L);
    }
}
