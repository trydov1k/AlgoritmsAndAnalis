using FluentAssertions;
using Homework3.Tasks;
using Homework3.TestCases;
using NUnit.Framework;

namespace Homework3.Tests;

[TestFixture]
public class Task4Tests
{
    [TestCaseSource(typeof(Task4Cases), nameof(Task4Cases.Cases))]
    public void Solve_ReturnsSmallestStart(Task4Cases.PrimeCase data)
    {
        var result = Task4.Solve(data.M, data.N);

        result.Should().Be(data.Expected);
    }
}
