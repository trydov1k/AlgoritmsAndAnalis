using FluentAssertions;
using Homework3.Tasks;
using Homework3.TestCases;
using NUnit.Framework;

namespace Homework3.Tests;

[TestFixture]
public class Task8Tests
{
    [TestCaseSource(typeof(Task8Cases), nameof(Task8Cases.Cases))]
    public void Solve_ReturnsGameValue(Task8Cases.GameCase data)
    {
        var result = Task8.Solve(data.Columns);

        result.Should().Be(data.Expected);
    }
}
