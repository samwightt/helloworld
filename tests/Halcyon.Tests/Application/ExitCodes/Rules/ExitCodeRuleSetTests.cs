using Halcyon.Application.ExitCodes;
using Halcyon.Application.ExitCodes.Rules;

namespace Halcyon.Tests.Application.ExitCodes.Rules;

public class ExitCodeRuleSetTests
{
    private sealed class Declining : IExitCodeRule<string>
    {
        public int Asked { get; private set; }

        public ExitCode? Decide(string result)
        {
            Asked++;
            return null;
        }
    }

    [Fact]
    public void Decide_ReturnsTheFirstCodeNamed()
    {
        var set = ExitCodeRuleSet<string>.Of([new Declining(), ExitCodeRules.Always<string>(new ExitCode(4)), ExitCodeRules.Always<string>(new ExitCode(5))]);

        Assert.Equal(new ExitCode(4), set.Decide("x"));
    }

    [Fact]
    public void Decide_StopsAskingOnceARuleHasDecided()
    {
        var later = new Declining();
        var set = ExitCodeRuleSet<string>.Of([ExitCodeRules.Always<string>(ExitCode.Success), later]);

        set.Decide("x");

        Assert.Equal(0, later.Asked);
    }

    [Fact]
    public void Decide_IsNullWhenEveryRuleDeclinesOrThereAreNone()
    {
        Assert.Null(ExitCodeRuleSet<string>.Of([new Declining()]).Decide("x"));
        Assert.Null(ExitCodeRuleSet<string>.Of([]).Decide("x"));
    }

    [Fact]
    public void Describe_ListsTheRulesInOrderOrSaysNone()
    {
        Assert.Equal("Declining, AlwaysRule<String>", ExitCodeRuleSet<string>.Of([new Declining(), ExitCodeRules.Always<string>(ExitCode.Success)]).Describe());
        Assert.Equal("none", ExitCodeRuleSet<string>.Of([]).Describe());
    }

    [Fact]
    public void Of_RejectsMissingRules()
    {
        Assert.Throws<ArgumentNullException>(() => ExitCodeRuleSet<string>.Of(null!));
        Assert.Throws<ArgumentNullException>(() => ExitCodeRuleSet<string>.Of([null!]));
    }
}
