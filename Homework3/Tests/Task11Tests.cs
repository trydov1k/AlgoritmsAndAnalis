using FluentAssertions;
using Homework3.Tasks;
using Homework3.TestCases;
using NUnit.Framework;

namespace Homework3.Tests;

[TestFixture]
public class Task11Tests
{
    [TestCaseSource(typeof(Task11Cases), nameof(Task11Cases.Cases))]
    public void Solve_ReturnsLevenshteinDistance(Task11Cases.DistanceCase data)
    {
        var result = Task11.Solve(data.S, data.T);

        result.Should().Be(data.Expected);
    }
}
