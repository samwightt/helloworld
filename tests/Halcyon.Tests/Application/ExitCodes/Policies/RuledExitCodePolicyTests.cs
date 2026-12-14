using Halcyon.Application.ExitCodes.Policies;
using Halcyon.Application.ExitCodes.Rules;
using Halcyon.Application.ExitCodes;

namespace Halcyon.Tests.Application.ExitCodes.Policies;

public class RuledExitCodePolicyTests
{
    private sealed class DecliningRule : IExitCodeRule<string>
    {
        public int Asked { get; private set; }

        public ExitCode? Decide(string result)
        {
            Asked++;
            return null;
        }
    }

    private sealed class MatchingRule(string expected, ExitCode code) : IExitCodeRule<string>
    {
        public ExitCode? Decide(string result) => result == expected ? code : null;
    }

    [Fact]
    public void CodeFor_UsesTheFirstCodeARuleNames()
    {
        var policy = RuledExitCodePolicy<string>.Of(
        [
            new MatchingRule("bad", ExitCode.Failure),
            ExitCodeRules.Always<string>(new ExitCode(9)),
        ]);

        Assert.Equal(ExitCode.Failure, policy.CodeFor("bad"));
        Assert.Equal(new ExitCode(9), policy.CodeFor("anything else"));
    }

    [Fact]
    public void CodeFor_DoesNotAskRulesAfterOneDecides()
    {
        var later = new DecliningRule();
        var policy = RuledExitCodePolicy<string>.Of([new MatchingRule("x", ExitCode.Success), later]);

        Assert.Equal(ExitCode.Success, policy.CodeFor("x"));
        Assert.Equal(0, later.Asked);
    }

    [Fact]
    public void CodeFor_AsksDecliningRulesBeforeLaterOnes()
    {
        var first = new DecliningRule();
        var policy = RuledExitCodePolicy<string>.Of([first, ExitCodeRules.Always<string>(new ExitCode(3))]);

        Assert.Equal(new ExitCode(3), policy.CodeFor("x"));
        Assert.Equal(1, first.Asked);
    }

    [Fact]
    public void CodeFor_NamesTheBreachWhenNoRuleDecides()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => RuledExitCodePolicy<string>.Of([new DecliningRule()]).CodeFor("x"));

        Assert.Contains("No exit code rule", failure.Message);
        Assert.Contains("Consulted: DecliningRule. For a String result: rule 1 (DecliningRule) declined: it gave no reason.", failure.Message);
    }

    [Fact]
    public void CodeFor_ListsEveryConsultedRuleInOrder()
    {
        var policy = RuledExitCodePolicy<string>.Of([new MatchingRule("a", ExitCode.Failure), new DecliningRule()]);

        var failure = Assert.Throws<InvalidOperationException>(() => policy.CodeFor("b"));

        Assert.Contains("Consulted: MatchingRule, DecliningRule. For a String result: ", failure.Message);
        Assert.Contains("rule 2 (DecliningRule) declined: it gave no reason.", failure.Message);
    }

    [Fact]
    public void CodeFor_WithNoRulesSaysNoneWereConsulted()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => RuledExitCodePolicy<string>.Of([]).CodeFor("x"));

        Assert.EndsWith("Consulted: none. For a String result: There are no rules.", failure.Message);
    }

    [Fact]
    public void CodeFor_WithNoRulesHasNoDecision() =>
        Assert.Throws<InvalidOperationException>(() => RuledExitCodePolicy<string>.Of([]).CodeFor("x"));

    [Fact]
    public void Of_RejectsNullRulesAndNullElements()
    {
        Assert.Throws<ArgumentNullException>(() => RuledExitCodePolicy<string>.Of(null!));
        Assert.Throws<ArgumentNullException>(() => RuledExitCodePolicy<string>.Of([null!]));
    }

    [Fact]
    public void Always_RejectsANullCode() =>
        Assert.Throws<ArgumentNullException>(() => ExitCodeRules.Always<string>(null!));

    [Fact]
    public void Always_AnswersItsCodeForAnyResult()
    {
        var rule = ExitCodeRules.Always<string>(new ExitCode(4));

        Assert.Equal(new ExitCode(4), rule.Decide(""));
        Assert.Equal(new ExitCode(4), rule.Decide("x"));
    }

    [Fact]
    public void CodeFor_SaysWhichConditionOfAWhenRuleWasNotMet()
    {
        var condition = Halcyon.Domain.Patterns.Rules.Specification<string>.Where("is long", static text => text.Length > 5);
        var policy = RuledExitCodePolicy<string>.Of([ExitCodeRules.When(condition, ExitCode.Failure)]);

        var failure = Assert.Throws<InvalidOperationException>(() => policy.CodeFor("x"));

        Assert.Contains("rule 1 (When is long: 1 (failure)) declined: is long not met.", failure.Message);
    }

    [Fact]
    public void CodeFor_WithManyRules_GivesReasonsForTheFirstFiveAndCountsTheRest()
    {
        var rules = Enumerable.Range(0, 8).Select(_ => (IExitCodeRule<string>)new DecliningRule()).ToArray();

        var failure = Assert.Throws<InvalidOperationException>(() => RuledExitCodePolicy<string>.Of(rules).CodeFor("x"));

        Assert.Contains("rule 5 (DecliningRule) declined: it gave no reason; and 3 more rules declined.", failure.Message);
        Assert.DoesNotContain("rule 6 (", failure.Message);
    }

    [Fact]
    public void CodeFor_ANestedRuleSetExplainsItsOwnRules()
    {
        var condition = Halcyon.Domain.Patterns.Rules.Specification<string>.Where("is long", static text => text.Length > 5);
        var inner = ExitCodeRuleSet<string>.Of([ExitCodeRules.When(condition, ExitCode.Failure)]);

        var failure = Assert.Throws<InvalidOperationException>(() => RuledExitCodePolicy<string>.Of([inner]).CodeFor("x"));

        Assert.Contains("declined: rule 1 (When is long: 1 (failure)) declined: is long not met.", failure.Message);
    }
}
