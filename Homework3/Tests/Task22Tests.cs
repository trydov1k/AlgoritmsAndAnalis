using FluentAssertions;
using Homework3.Tasks;
using Homework3.TestCases;
using NUnit.Framework;

namespace Homework3.Tests;

[TestFixture]
public class Task22Tests
{
    [TestCaseSource(typeof(Task22Cases), nameof(Task22Cases.Cases))]
    public void Solve_ReturnsMaximumTreeWeight(Task22Cases.NetworkCase data)
    {
        Task22.Solve(data.N, data.Edges).Should().Be(data.Expected);
    }
}
