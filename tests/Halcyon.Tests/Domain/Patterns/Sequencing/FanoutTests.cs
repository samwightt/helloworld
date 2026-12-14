using Halcyon.Domain.Patterns.Lazy;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Domain.Patterns;

namespace Halcyon.Tests.Domain.Patterns.Sequencing;

public class FanoutTests
{
    [Fact]
    public void Each_VisitsEveryMemberInOrder()
    {
        var seen = new List<string>();

        Fanout<string>.Of("a", "b", "c").Each(seen.Add);

        Assert.Equal(["a", "b", "c"], seen);
    }

    [Fact]
    public void Each_OnAnEmptyFanoutVisitsNothing()
    {
        var seen = new List<string>();

        Fanout<string>.Of().Each(seen.Add);

        Assert.Empty(seen);
    }

    [Fact]
    public void Each_StillVisitsLaterMembersAfterAFailure()
    {
        var seen = new List<string>();

        Assert.Throws<InvalidOperationException>(() => Fanout<string>.Of("a", "b", "c").Each(member =>
        {
            seen.Add(member);
            if (member == "b")
            {
                throw new InvalidOperationException();
            }
        }));

        Assert.Equal(["a", "b", "c"], seen);
    }

    [Fact]
    public void Each_RejectsANullAction() =>
        Assert.Throws<ArgumentNullException>(() => Fanout<string>.Of("a").Each(null!));

    [Fact]
    public void Of_CopiesTheMembersAndRejectsNulls()
    {
        var members = new[] { "a" };
        var fanout = Fanout<string>.Of(members);
        members[0] = "z";
        var seen = new List<string>();
        fanout.Each(seen.Add);

        Assert.Equal(["a"], seen);
        Assert.Throws<ArgumentNullException>(() => Fanout<string>.Of(null!));
        Assert.Throws<ArgumentNullException>(() => Fanout<string>.Of(new string?[] { null }!));
    }

    [Fact]
    public void Then_AddsAMemberAndLeavesTheOriginalUnchanged()
    {
        var original = Fanout<string>.Of("a");
        var extended = original.Then("b");
        var seenOriginal = new List<string>();
        var seenExtended = new List<string>();

        original.Each(seenOriginal.Add);
        extended.Each(seenExtended.Add);

        Assert.Equal(["a"], seenOriginal);
        Assert.Equal(["a", "b"], seenExtended);
        Assert.Throws<ArgumentNullException>(() => original.Then(null!));
    }

    [Fact]
    public void Each_WithState_HandsTheStateToEveryMemberInOrder()
    {
        var seen = new List<string>();

        Fanout<string>.Of("a", "b").Each(seen, static (member, into) => into.Add(member + "!"));

        Assert.Equal(["a!", "b!"], seen);
    }

    [Fact]
    public void Each_WithState_OnAnEmptyFanoutVisitsNothing()
    {
        var seen = new List<string>();

        Fanout<string>.Of().Each(seen, static (member, into) => into.Add(member));

        Assert.Empty(seen);
    }

    [Fact]
    public void Each_WithState_StillVisitsLaterMembersAfterAFailure()
    {
        var seen = new List<string>();

        Assert.Throws<InvalidOperationException>(() => Fanout<string>.Of("a", "b", "c").Each(seen, static (member, into) =>
        {
            into.Add(member);
            if (member == "b")
            {
                throw new InvalidOperationException();
            }
        }));

        Assert.Equal(["a", "b", "c"], seen);
    }

    [Fact]
    public void Each_WithState_RejectsANullAction() =>
        Assert.Throws<ArgumentNullException>(() => Fanout<string>.Of("a").Each(1, null!));

    [Fact]
    public void Then_KeepsEarlierMembersFirstAndLeavesTheOriginalAlone()
    {
        var original = Fanout<string>.Of("a");
        var grown = original.Then("b").Then("c");
        var seenGrown = new List<string>();
        var seenOriginal = new List<string>();

        grown.Each(seenGrown.Add);
        original.Each(seenOriginal.Add);

        Assert.Equal(["a", "b", "c"], seenGrown);
        Assert.Equal(["a"], seenOriginal);
    }

    private sealed class Member;

    [Fact]
    public void Of_RefusesTheSameInstanceTwiceNamingBothPositions()
    {
        var once = new Member();

        var failure = Assert.Throws<ArgumentException>(() => Fanout<Member>.Of(once, new Member(), once));

        Assert.Contains("only once", failure.Message);
        Assert.Contains("Member is at positions 1 and 3", failure.Message);
    }

    [Fact]
    public void Then_RefusesAMemberAlreadyHeld()
    {
        var once = new Member();
        var fanout = Fanout<Member>.Of(new Member(), once);

        var failure = Assert.Throws<ArgumentException>(() => fanout.Then(once));

        Assert.Contains("positions 2 and 3", failure.Message);
    }

    [Fact]
    public void Then_AcceptsDifferentInstancesAndEqualStrings()
    {
        var seen = new List<string>();

        Fanout<string>.Of("a").Then(new string('a', 1)).Each(seen.Add);

        Assert.Equal(2, seen.Count);
    }

    [Fact]
    public void Each_NamesTheMemberTypeWhenTheActionIsMissing()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => Fanout<string>.Of("a").Each(null!));

        Assert.Contains("A fanout of String was asked to run a missing action", failure.Message);
    }
}
