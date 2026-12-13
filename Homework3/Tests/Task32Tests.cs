using FluentAssertions;
using Homework3.Tasks;
using Homework3.TestCases;
using NUnit.Framework;

namespace Homework3.Tests;

[TestFixture]
public class Task32Tests
{
    [TestCaseSource(typeof(Task32Cases), nameof(Task32Cases.Cases))]
    public void Solve_EachParentPrecedesChildren(Task32Cases.FamilyCase data)
    {
        var order = Task32.Solve(data.Children);
        int n = data.Children.Length;
        order.Should().BeEquivalentTo(Enumerable.Range(1, n));

        var position = new int[n + 1];
        for (int i = 0; i < n; i++)
            position[order[i]] = i;

        for (int parent = 1; parent <= n; parent++)
            foreach (int child in data.Children[parent - 1])
                position[parent].Should().BeLessThan(position[child]);
    }
}
