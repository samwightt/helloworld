using Halcyon.Application.ExitCodes;
using Halcyon.Application.ExitCodes.Policies;
using Halcyon.Application.ExitCodes.Rules;
using Halcyon.Application.Delivery.Receipts;
using Halcyon.Domain;
using Halcyon.Domain.Patterns.Rules;

namespace Halcyon.Tests.Application.ExitCodes.Rules;

public class WhenRuleTests
{
    private static readonly Specification<string> NotEmpty = Specification<string>.Where("not empty", static s => s.Length > 0);

    [Fact]
    public void Decide_AnswersTheCodeForAResultThatMeetsTheCondition() =>
        Assert.Equal(new ExitCode(3), ExitCodeRules.When(NotEmpty, new ExitCode(3)).Decide("x"));

    [Fact]
    public void Decide_DeclinesAResultThatFailsTheCondition() =>
        Assert.Null(ExitCodeRules.When(NotEmpty, new ExitCode(3)).Decide(string.Empty));

    [Fact]
    public void Decide_LeavesADeclinedResultToTheNextRuleInASet()
    {
        var set = ExitCodeRuleSet<string>.Of([ExitCodeRules.When(NotEmpty, new ExitCode(3)), ExitCodeRules.Always<string>(new ExitCode(9))]);

        Assert.Equal(new ExitCode(3), set.Decide("x"));
        Assert.Equal(new ExitCode(9), set.Decide(string.Empty));
    }

    [Fact]
    public void When_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => ExitCodeRules.When<string>(null!, new ExitCode(1)));
        Assert.Throws<ArgumentNullException>(() => ExitCodeRules.When(NotEmpty, null!));
    }

    [Fact]
    public void TheDeliveryPolicy_ReportsItsCodeForAReceipt()
    {
        var receipt = DeliveryReceipt.For(Greeting.HelloWorld);

        Assert.Equal(ExitCode.Success, new DeliveryExitCodePolicy().CodeFor(receipt));
        Assert.Equal(new ExitCode(7), new DeliveryExitCodePolicy(new ExitCode(7)).CodeFor(receipt));
    }

    [Fact]
    public void Describe_UsesTheRulesOwnWordsWhereTheyHaveThem()
    {
        var set = ExitCodeRuleSet<string>.Of([ExitCodeRules.When(NotEmpty, new ExitCode(3)), ExitCodeRules.Always<string>(new ExitCode(9))]);

        Assert.Equal("When not empty: 3 (custom), Always 9 (custom)", set.Describe());
    }

    [Fact]
    public void TheDeliveryPolicyFailureName_ListsItsConditionAndCode()
    {
        var rules = ExitCodeRuleSet<DeliveryReceipt>.Of([ExitCodeRules.When(
            Specification<DeliveryReceipt>.Where("never", static _ => false), ExitCode.Success)]);

        Assert.Equal("When never: 0 (success)", rules.Describe());
    }

    [Fact]
    public void ANestedSet_IsExplainedAsTheFirstOfItsRules()
    {
        var inner = ExitCodeRuleSet<string>.Of([ExitCodeRules.When(NotEmpty, new ExitCode(3))]);
        var outer = ExitCodeRuleSet<string>.Of([inner, ExitCodeRules.Always<string>(new ExitCode(9))]);

        Assert.Equal("First of (When not empty: 3 (custom)), Always 9 (custom)", outer.Describe());
    }
}
