using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Application.Commands.Stacking;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Output.Sinks.Stacking;
using Halcyon.Output.Writers;
using Halcyon.Output.Writers.Assembly;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Tests.Domain.Patterns.Layering;

public class LayerOrderTests
{
    [Fact]
    public void LockOutsideGuard_AcceptsALockThatWrapsTheGuard()
    {
        var chain = Chain<string>.Of(["checked", "guard", "lock"]);

        Assert.Same(chain, chain.LockOutsideGuard("lock", "guard"));
    }

    [Fact]
    public void LockOutsideGuard_ExplainsWhyALockBeneathTheGuardIsRefused()
    {
        var chain = Chain<string>.Of(["lock", "guard"]);

        var failure = Assert.Throws<InvalidOperationException>(() => chain.LockOutsideGuard("lock", "guard"));

        Assert.Contains("mistaken for a nested call", failure.Message);
    }

    [Fact]
    public void LockOutsideGuard_RefusesAStackMissingTheLock()
    {
        var chain = Chain<string>.Of(["guard"]);

        Assert.Throws<InvalidOperationException>(() => chain.LockOutsideGuard("lock", "guard"));
    }

    [Fact]
    public void LockOutsideGuard_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => ((Chain<string>)null!).LockOutsideGuard("a", "b"));
        Assert.Throws<ArgumentNullException>(() => Chain<string>.Of(["a", "b"]).LockOutsideGuard(null!, "a"));
    }

    [Fact]
    public void ValidatorInnermost_IsAppliedToTheCommandStackThroughItsRealLayers()
    {
        // The command stack builds its chain per result type; a violation would throw here.
        Assert.NotNull(CommandStack.Safe(new Constant()));
    }

    [Fact]
    public void ArgumentGuardOutermost_AcceptsTheLastLayer()
    {
        var chain = Chain<string>.Of(["lock", "argumentGuard"]);

        Assert.Same(chain, chain.ArgumentGuardOutermost("argumentGuard"));
    }

    [Fact]
    public void ArgumentGuardOutermost_RefusesAGuardWithLayersOutsideIt()
    {
        var chain = Chain<string>.Of(["argumentGuard", "lock"]);

        var failure = Assert.Throws<InvalidOperationException>(() => chain.ArgumentGuardOutermost("argumentGuard"));

        Assert.Contains("must be the outermost layer", failure.Message);
        Assert.Contains("It is layer 1 of 2, counted from the innermost.", failure.Message);
    }

    [Fact]
    public void ArgumentGuardOutermost_RefusesAnEmptyStackAndAMissingGuard()
    {
        Assert.Throws<InvalidOperationException>(() => Chain<string>.Of([]).ArgumentGuardOutermost("argumentGuard"));
        Assert.Throws<InvalidOperationException>(() => Chain<string>.Of(["a"]).ArgumentGuardOutermost("argumentGuard"));
    }

    [Fact]
    public void ArgumentGuardOutermost_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => ((Chain<string>)null!).ArgumentGuardOutermost("a"));
        Assert.Throws<ArgumentNullException>(() => Chain<string>.Of(["a"]).ArgumentGuardOutermost(null!));
    }

    [Fact]
    public void ValidatorInnermost_AcceptsTheFirstLayer()
    {
        var chain = Chain<string>.Of(["validator", "lock"]);

        Assert.Same(chain, chain.ValidatorInnermost("validator"));
    }

    [Fact]
    public void ValidatorInnermost_RefusesAValidatorWithLayersBeneathIt()
    {
        var failure = Assert.Throws<InvalidOperationException>(() =>
            Chain<string>.Of(["lock", "validator"]).ValidatorInnermost("validator"));

        Assert.Contains("must be the innermost layer", failure.Message);
        Assert.Contains("It is layer 2 of 2, counted from the innermost.", failure.Message);
    }

    [Fact]
    public void ValidatorInnermost_SaysWhenTheValidatorIsNotInTheStackAtAll()
    {
        var failure = Assert.Throws<InvalidOperationException>(() =>
            Chain<string>.Of(["lock"]).ValidatorInnermost("validator"));

        Assert.Contains("It is not in the stack.", failure.Message);
    }

    [Fact]
    public void ValidatorInnermost_RefusesAnEmptyStackAndRejectsNulls()
    {
        Assert.Throws<InvalidOperationException>(() => Chain<string>.Of([]).ValidatorInnermost("validator"));
        Assert.Throws<ArgumentNullException>(() => ((Chain<string>)null!).ValidatorInnermost("a"));
        Assert.Throws<ArgumentNullException>(() => Chain<string>.Of(["a"]).ValidatorInnermost(null!));
    }

    [Fact]
    public void ReentryGuardOutermost_AcceptsTheLastLayer()
    {
        var chain = Chain<string>.Of(["checked", "reentry"]);

        Assert.Same(chain, chain.ReentryGuardOutermost("reentry"));
    }

    [Fact]
    public void ReentryGuardOutermost_ExplainsAGuardWithLayersOutsideIt()
    {
        var failure = Assert.Throws<InvalidOperationException>(() =>
            Chain<string>.Of(["reentry", "other"]).ReentryGuardOutermost("reentry"));

        Assert.Contains("must be the outermost layer so a nested call is refused", failure.Message);
        Assert.EndsWith("Stack: String > String (2nd).", failure.Message);
    }

    [Fact]
    public void ReentryGuardOutermost_RefusesEmptyAndRejectsNulls()
    {
        Assert.Throws<InvalidOperationException>(() => Chain<string>.Of([]).ReentryGuardOutermost("reentry"));
        Assert.Throws<ArgumentNullException>(() => ((Chain<string>)null!).ReentryGuardOutermost("a"));
        Assert.Throws<ArgumentNullException>(() => Chain<string>.Of(["a"]).ReentryGuardOutermost(null!));
    }

    private sealed class SameKind;

    private sealed class OtherKind;

    [Fact]
    public void DistinctLayerTypes_AcceptsLayersOfDifferentKinds()
    {
        var chain = Chain<object>.Of([new SameKind(), new OtherKind()]);

        Assert.Same(chain, chain.DistinctLayerTypes());
    }

    [Fact]
    public void DistinctLayerTypes_RefusesTwoInstancesOfOneKindAndNamesItWithTheStack()
    {
        var chain = Chain<object>.Of([new SameKind(), new OtherKind(), new SameKind()]);

        var failure = Assert.Throws<InvalidOperationException>(() => chain.DistinctLayerTypes());

        Assert.Contains("each kind of layer once", failure.Message);
        Assert.Contains("Repeated: SameKind", failure.Message);
        Assert.Contains("Stack: SameKind > OtherKind > SameKind (2nd).", failure.Message);
    }

    private sealed class Echo(string name) : Named(name);

    private sealed class OtherEcho(string name) : Named(name);

    [Fact]
    public void DistinctLayerNames_AcceptsLayersThatSayDifferentThings()
    {
        var chain = Chain<object>.Of([new Echo("Checked"), new OtherEcho("Guarded")]);

        Assert.Same(chain, chain.DistinctLayerNames());
    }

    [Fact]
    public void DistinctLayerNames_RefusesTwoKindsOfLayerThatShareAName()
    {
        var chain = Chain<object>.Of([new Echo("Checked"), new OtherEcho("Checked")]);

        var failure = Assert.Throws<InvalidOperationException>(() => chain.DistinctLayerNames());

        Assert.Contains("name of its own", failure.Message);
        Assert.Contains("Same name: Checked", failure.Message);
        Assert.Contains("Stack: Checked > Checked (2nd).", failure.Message);
    }

    [Fact]
    public void DistinctLayerTypes_AlsoRefusesSharedNames()
    {
        var chain = Chain<object>.Of([new Echo("Checked"), new OtherEcho("Checked")]);

        Assert.Throws<InvalidOperationException>(() => chain.DistinctLayerTypes());
    }

    [Fact]
    public void DistinctLayerNames_AcceptsAnEmptyStackAndRejectsNull()
    {
        Assert.NotNull(Chain<object>.Of([]).DistinctLayerNames());
        Assert.Throws<ArgumentNullException>(() => ((Chain<object>)null!).DistinctLayerNames());
    }

    [Fact]
    public void ValidatorsInnermost_AcceptsTheValidatorsFirstInOrder()
    {
        var one = new Echo("One");
        var two = new OtherEcho("Two");
        var chain = Chain<object>.Of([one, two, new SameKind()]);

        Assert.Same(chain, chain.ValidatorsInnermost(one, two));
    }

    [Fact]
    public void ValidatorsInnermost_RefusesAnotherLayerBetweenOrBeneathThemAndNamesThePlace()
    {
        var one = new Echo("One");
        var two = new OtherEcho("Two");

        var between = Assert.Throws<InvalidOperationException>(() => Chain<object>.Of([one, new SameKind(), two]).ValidatorsInnermost(one, two));
        var swapped = Assert.Throws<InvalidOperationException>(() => Chain<object>.Of([two, one]).ValidatorsInnermost(one, two));

        Assert.Contains("Two must be innermost layer 2", between.Message);
        Assert.Contains("It is layer 3 of 3, counted from the innermost.", between.Message);
        Assert.Contains("One must be innermost layer 1", swapped.Message);
    }

    [Fact]
    public void ValidatorsInnermost_RefusesAStackShorterThanTheValidators() =>
        Assert.Throws<InvalidOperationException>(() => Chain<object>.Of([]).ValidatorsInnermost(new Echo("One")));

    [Fact]
    public void ValidatorsInnermost_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => ((Chain<object>)null!).ValidatorsInnermost());
        Assert.Throws<ArgumentNullException>(() => Chain<object>.Of([]).ValidatorsInnermost(null!));
    }

    [Fact]
    public void DistinctLayerTypes_AcceptsAnEmptyStackAndRejectsNull()
    {
        Assert.NotNull(Chain<object>.Of([]).DistinctLayerTypes());
        Assert.Throws<ArgumentNullException>(() => ((Chain<object>)null!).DistinctLayerTypes());
    }

    [Fact]
    public void EveryStandardStack_BuildsWithItsLockOutsideItsGuard()
    {
        // Each stack checks its order in its static initialiser; using one proves the rule holds.
        Assert.NotNull(LineSinkStack.For(new StringWriter()));
        Assert.NotNull(GreetingWriterStack.Around(new NullWriter()));
        Assert.NotNull(CommandStack.Safe(new Constant()));
    }

    private sealed class NullWriter : IGreetingWriter
    {
        public void Write(Halcyon.Domain.Greeting greeting)
        {
        }
    }

    private sealed class Constant : Halcyon.Application.Commands.ICommand<string>
    {
        public string Execute() => "x";
    }

    [Fact]
    public void NullArguments_NameTheRuleThatNeededThem()
    {
        string Message(Action act) => Assert.Throws<ArgumentNullException>(act).Message;
        var chain = Chain<string>.Of(["a"]);

        Assert.Contains("lock-outside-guard rule needs a chain", Message(() => ((Chain<string>)null!).LockOutsideGuard("a", "b")));
        Assert.Contains("outermost-layer rule needs a chain", Message(() => ((Chain<string>)null!).ArgumentGuardOutermost("a")));
        Assert.Contains("needs the layer that must be outermost", Message(() => chain.ArgumentGuardOutermost(null!)));
        Assert.Contains("validator-innermost rule needs a chain", Message(() => ((Chain<string>)null!).ValidatorInnermost("a")));
        Assert.Contains("needs the validator layer", Message(() => chain.ValidatorInnermost(null!)));
        Assert.Contains("validators-innermost rule needs a chain", Message(() => ((Chain<object>)null!).ValidatorsInnermost()));
        Assert.Contains("needs the validator layers", Message(() => Chain<object>.Of([]).ValidatorsInnermost(null!)));
        Assert.Contains("distinct-layer-types rule needs a chain", Message(() => ((Chain<object>)null!).DistinctLayerTypes()));
        Assert.Contains("distinct-layer-names rule needs a chain", Message(() => ((Chain<object>)null!).DistinctLayerNames()));
    }
}
