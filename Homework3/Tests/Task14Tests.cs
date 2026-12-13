using FluentAssertions;
using Homework3.Tasks;
using Homework3.TestCases;
using NUnit.Framework;

namespace Homework3.Tests;

[TestFixture]
public class Task14Tests
{
    [TestCaseSource(typeof(Task14Cases), nameof(Task14Cases.Cases))]
    public void Solve_ReturnsSmallestOptimalRoute(Task14Cases.TripCase data)
    {
        var (route, cost) = Task14.Solve(data.Costs);
        cost.Should().Be(data.Cost);
        route.Should().Equal(data.Route);
    }
}
