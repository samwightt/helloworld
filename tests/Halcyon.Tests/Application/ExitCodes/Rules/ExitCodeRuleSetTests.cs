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

    private sealed class Claiming(ExitCode code) : IExitCodeRule<string>
    {
        public ExitCode? Decide(string result) => code;
    }

    [Fact]
    public void Decide_ReturnsTheFirstCodeNamed()
    {
        var set = ExitCodeRuleSet<string>.Of([new Declining(), new Claiming(new ExitCode(4)), ExitCodeRules.Always<string>(new ExitCode(5))]);

        Assert.Equal(new ExitCode(4), set.Decide("x"));
    }

    [Fact]
    public void Decide_StopsAskingOnceARuleHasDecided()
    {
        var later = new Declining();
        var set = ExitCodeRuleSet<string>.Of([new Claiming(ExitCode.Success), later]);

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
        Assert.Equal("Declining, Always 0 (success)", ExitCodeRuleSet<string>.Of([new Declining(), ExitCodeRules.Always<string>(ExitCode.Success)]).Describe());
        Assert.Equal("none", ExitCodeRuleSet<string>.Of([]).Describe());
    }

    [Fact]
    public void Of_RejectsMissingRules()
    {
        Assert.Throws<ArgumentNullException>(() => ExitCodeRuleSet<string>.Of(null!));
        Assert.Throws<ArgumentNullException>(() => ExitCodeRuleSet<string>.Of([null!]));
    }

    [Fact]
    public void Of_RefusesARuleThatCouldNeverRunBehindAnAlwaysRule()
    {
        var refused = Assert.Throws<InvalidOperationException>(() =>
            ExitCodeRuleSet<string>.Of([new Declining(), ExitCodeRules.Always<string>(ExitCode.Success), new Declining()]));

        Assert.Contains("Rule 2 (Always 0 (success)) decides every result, so rule 3 (Declining) could never run.", refused.Message);
        Assert.Contains("Rules: Declining, Always 0 (success), Declining.", refused.Message);
    }

    [Fact]
    public void Of_AcceptsAnAlwaysRuleLastAndRulesThatMerelyClaimEverything()
    {
        ExitCodeRuleSet<string>.Of([new Declining(), ExitCodeRules.Always<string>(ExitCode.Failure)]);
        var claimed = ExitCodeRuleSet<string>.Of([new Claiming(ExitCode.Failure), new Declining()]);

        Assert.Equal(ExitCode.Failure, claimed.Decide("x"));
    }

    [Fact]
    public void AlwaysDecides_IsTrueOnlyForAlwaysRules()
    {
        Assert.True(ExitCodeRules.Always<string>(ExitCode.Success).AlwaysDecides);
        Assert.False(((IExitCodeRule<string>)new Declining()).AlwaysDecides);
    }

    private sealed class Throwing(Exception failure) : IExitCodeRule<string>
    {
        public ExitCode? Decide(string result) => throw failure;
    }

    [Fact]
    public void Decide_NamesTheRuleThatThrew()
    {
        var set = ExitCodeRuleSet<string>.Of([new Declining(), new Throwing(new ArgumentException("bad\ninput"))]);

        var failure = Assert.Throws<InvalidOperationException>(() => set.Decide("x"));

        Assert.StartsWith("Rule 2 of 2 (Throwing) failed: bad input", failure.Message);
        Assert.IsType<ArgumentException>(failure.InnerException);
    }

    [Fact]
    public void Decide_LetsFatalFailuresThrough() =>
        Assert.Throws<OutOfMemoryException>(() => ExitCodeRuleSet<string>.Of([new Throwing(new OutOfMemoryException())]).Decide("x"));

    [Fact]
    public void Decide_DoesNotAskRulesAfterOneThrows()
    {
        var later = new Declining();
        var set = ExitCodeRuleSet<string>.Of([new Throwing(new InvalidOperationException("x")), later]);

        Assert.Throws<InvalidOperationException>(() => set.Decide("x"));
        Assert.Equal(0, later.Asked);
    }
}
