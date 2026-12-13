using FluentAssertions;
using Homework3.Tasks;
using Homework3.TestCases;
using NUnit.Framework;

namespace Homework3.Tests;

[TestFixture]
public class Task25Tests
{
    [TestCaseSource(typeof(Task25Cases), nameof(Task25Cases.Cases))]
    public void Solve_ReturnsMinimumEnergy(Task25Cases.ScooterCase data)
    {
        Task25.Solve(data.Heights).Should().Be(data.Expected);
    }
}
