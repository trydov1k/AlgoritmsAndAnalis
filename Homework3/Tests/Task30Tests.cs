using FluentAssertions;
using Homework3.Tasks;
using Homework3.TestCases;
using NUnit.Framework;

namespace Homework3.Tests;

[TestFixture]
public class Task30Tests
{
    [TestCaseSource(typeof(Task30Cases), nameof(Task30Cases.Cases))]
    public void Solve_EveryoneHasFriendOnOtherTeam(Task30Cases.TeamCase data)
    {
        var first = Task30.Solve(data.Friends);
        if (!data.Possible)
        {
            first.Should().BeEmpty();
            return;
        }

        int n = data.Friends.Length;
        first.Should().NotBeEmpty().And.OnlyHaveUniqueItems();
        first.Should().OnlyContain(i => i >= 1 && i <= n);
        for (int i = 1; i <= n; i++)
        {
            bool hasFriend = data.Friends[i - 1].Any(j => first.Contains(i) != first.Contains(j));
            hasFriend.Should().BeTrue($"участнику {i} нужен друг в другой команде");
        }
    }
}
