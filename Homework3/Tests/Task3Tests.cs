using FluentAssertions;
using Homework3.Tasks;
using Homework3.TestCases;
using NUnit.Framework;

namespace Homework3.Tests;

[TestFixture]
public class Task3Tests
{
    [TestCaseSource(typeof(Task3Cases), nameof(Task3Cases.Cases))]
    public void Solve_ReturnsMinimumPointCount(Task3Cases.DanceCase data)
    {
        var result = Task3.Solve(data.Limit, data.Points);

        result.Should().Be(data.Expected);
    }
}
