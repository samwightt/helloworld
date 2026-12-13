using HelloWorld.Domain;

namespace HelloWorld.Tests.Domain;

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

        public static Group WithNullFanout() => new(null!);

        protected override Group Create(Fanout<IPart> members) => new(members);

        public void Touch(List<string> log) => Members.Each(log, static (part, into) => part.Touch(into));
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
}
