using Halcyon.Domain.Patterns.Lazy;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Domain.Patterns;

namespace Halcyon.Tests.Domain.Patterns.Sequencing;

public class CompositeTests
{
    private interface IPart
    {
        void Touch(List<string> log);
    }

    private sealed class Part(string name) : IPart
    {
        public void Touch(List<string> log) => log.Add(name);
    }

    private sealed class Group : Composite<Group, IPart>, IPart
    {
        private Group(Fanout<IPart> members) : base(members)
        {
        }

        public static Group Of(params IPart[] parts) => new(Fanout<IPart>.Of(parts));

        public void TouchWithoutState(List<string> log) => Broadcast(part => part.Touch(log));

        public void TouchWithNullCall() => Broadcast<int>(0, null!);

        public void TouchWithNullPlainCall() => Broadcast(null!);

        public static Group WithNullFanout() => new(null!);

        protected override Group Create(Fanout<IPart> members) => new(members);

        public void Touch(List<string> log) => Broadcast(log, static (part, into) => part.Touch(into));
    }

    [Fact]
    public void Then_ReturnsTheConcreteTypeWithTheMemberLast()
    {
        var log = new List<string>();

        Group grown = Group.Of(new Part("a")).Then(new Part("b"));
        grown.Touch(log);

        Assert.Equal(["a", "b"], log);
    }

    [Fact]
    public void Then_LeavesTheOriginalCompositeUnchanged()
    {
        var original = Group.Of(new Part("a"));
        var log = new List<string>();

        original.Then(new Part("b"));
        original.Touch(log);

        Assert.Equal(["a"], log);
    }

    [Fact]
    public void Then_RejectsANullMember() =>
        Assert.Throws<ArgumentNullException>(() => Group.Of().Then(null!));

    [Fact]
    public void Constructor_RejectsANullFanout() =>
        Assert.Throws<ArgumentNullException>(Group.WithNullFanout);

    [Fact]
    public void Broadcast_VisitsEveryMemberInOrderWithTheState()
    {
        var log = new List<string>();

        Group.Of(new Part("a"), new Part("b"), new Part("c")).Touch(log);

        Assert.Equal(["a", "b", "c"], log);
    }

    [Fact]
    public void Broadcast_WithoutStateVisitsEveryMemberInOrder()
    {
        var log = new List<string>();

        Group.Of(new Part("a"), new Part("b")).TouchWithoutState(log);

        Assert.Equal(["a", "b"], log);
    }

    [Fact]
    public void Broadcast_OnAnEmptyCompositeVisitsNothing()
    {
        var log = new List<string>();

        Group.Of().Touch(log);

        Assert.Empty(log);
    }

    [Fact]
    public void Broadcast_RejectsANullCall()
    {
        Assert.Throws<ArgumentNullException>(Group.Of().TouchWithNullCall);
        Assert.Throws<ArgumentNullException>(Group.Of().TouchWithNullPlainCall);
    }
}
