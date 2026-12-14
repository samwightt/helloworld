using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Tests.Domain.Patterns.Diagnostics;

public class BreachTests
{
    [Fact]
    public void Message_IsTheGivenWording() => Assert.Equal("nothing came back", Breach.Of("nothing came back").Message);

    [Fact]
    public void Of_RejectsBlankWording()
    {
        Assert.Throws<ArgumentException>(() => Breach.Of(""));
        Assert.Throws<ArgumentException>(() => Breach.Of("   "));
        Assert.Throws<ArgumentNullException>(() => Breach.Of(null!));
    }

    [Fact]
    public void Unless_ReturnsThePromisedValue()
    {
        var value = new object();

        Assert.Same(value, Breach.Of("breach").Unless(value));
    }

    [Fact]
    public void Unless_FailsWithTheBreachWordingWhenNothingWasSupplied()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => Breach.Of("nothing was supplied").Unless<string>(null));

        Assert.Equal("nothing was supplied", failure.Message);
    }

    [Fact]
    public void Unless_AcceptsAnEmptyButPresentValue() => Assert.Equal("", Breach.Of("breach").Unless(""));

    [Fact]
    public void Breaches_WithTheSameWordingAreEqual() => Assert.Equal(Breach.Of("x"), Breach.Of("x"));

    [Fact]
    public void ToString_IsTheMessage() => Assert.Equal("x", Breach.Of("x").ToString());

    [Fact]
    public void Unmet_ReturnsAPresentResultOfAnyKind()
    {
        Assert.Equal(0, Breach.Of("breach").Unmet(0));
        Assert.Equal("a", Breach.Of("breach").Unmet("a"));
        Assert.Equal(3, Breach.Of("breach").Unmet<int?>(3));
    }

    [Fact]
    public void Unmet_FailsWithTheBreachWordingForNullReferencesAndEmptyNullables()
    {
        var breach = Breach.Of("no result");

        Assert.Equal("no result", Assert.Throws<InvalidOperationException>(() => breach.Unmet<string>(null!)).Message);
        Assert.Equal("no result", Assert.Throws<InvalidOperationException>(() => breach.Unmet<int?>(null)).Message);
    }

    [Fact]
    public void UnlessHolds_ReturnsQuietlyWhenThePromiseHolds() =>
        Breach.Of("Broken.").UnlessHolds(true);

    [Fact]
    public void UnlessHolds_FailsWithTheBreachsMessageWhenItDoesNot()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => Breach.Of("The promise was broken.").UnlessHolds(false));

        Assert.Equal("The promise was broken.", failure.Message);
    }

    [Fact]
    public void ToException_CarriesTheBreachMessage()
    {
        var failure = Breach.Of("Broken.").ToException();

        Assert.IsType<InvalidOperationException>(failure);
        Assert.Equal("Broken.", failure.Message);
    }

    [Fact]
    public void ToException_MatchesWhatTheChecksThrow()
    {
        var breach = Breach.Of("Broken.");

        var thrown = Assert.Throws<InvalidOperationException>(() => breach.UnlessHolds(false));

        Assert.Equal(breach.ToException().Message, thrown.Message);
    }

    [Fact]
    public void UnlessNone_ReturnsQuietlyWhenThereAreNoOffenders() =>
        Breach.Of("Broken.").UnlessNone([], "Missing");

    [Fact]
    public void UnlessNone_NamesEightOffendersInFull()
    {
        var names = Enumerable.Range(1, 8).Select(i => $"n{i}").ToList();

        var thrown = Assert.Throws<InvalidOperationException>(() => Breach.Of("Broken.").UnlessNone(names, "Missing"));

        Assert.Equal("Broken. Missing: n1, n2, n3, n4, n5, n6, n7, n8.", thrown.Message);
    }

    [Fact]
    public void UnlessNone_CountsTheOffendersBeyondTheFirstEight()
    {
        var names = Enumerable.Range(1, 11).Select(i => $"n{i}").ToList();

        var thrown = Assert.Throws<InvalidOperationException>(() => Breach.Of("Broken.").UnlessNone(names, "Missing", "Profile x."));

        Assert.Equal("Broken. Missing: n1, n2, n3, n4, n5, n6, n7, n8 and 3 more. Profile x.", thrown.Message);
    }

    [Fact]
    public void UnlessNone_NamesTheOffendersAfterTheMessage()
    {
        var error = Assert.Throws<InvalidOperationException>(() => Breach.Of("Broken.").UnlessNone(["a", "b"], "Missing"));

        Assert.Equal("Broken. Missing: a, b.", error.Message);
    }

    [Fact]
    public void UnlessNone_AppendsTheNoteWhenThereIsOne()
    {
        var error = Assert.Throws<InvalidOperationException>(() => Breach.Of("Broken.").UnlessNone(["a"], "Repeated", "Profile: Draft."));

        Assert.Equal("Broken. Repeated: a. Profile: Draft.", error.Message);
    }

    [Fact]
    public void UnlessNone_RejectsMissingArguments()
    {
        var breach = Breach.Of("Broken.");

        Assert.Throws<ArgumentNullException>(() => breach.UnlessNone(null!, "Missing"));
        Assert.Throws<ArgumentNullException>(() => breach.UnlessNone([], null!));
    }

    [Fact]
    public void About_AppendsTheReadableTypeOfTheSubject()
    {
        var about = Breach.Of("it broke.").About(new List<string>());

        Assert.Equal("it broke. [List<String>]", about.Message);
    }

    [Fact]
    public void About_LeavesTheOriginalBreachUnchanged()
    {
        var breach = Breach.Of("it broke.");

        breach.About(new object());

        Assert.Equal("it broke.", breach.Message);
    }

    [Fact]
    public void About_RejectsAMissingSubject() => Assert.Throws<ArgumentNullException>(() => Breach.Of("it broke.").About(null!));

    [Fact]
    public void About_DoesNotNameTheSameTypeTwice()
    {
        var once = Breach.Of("it broke.").About(new object());

        Assert.Same(once, once.About(new object()));
    }

    [Fact]
    public void UnlessNone_NamesWhichInputWasMissing()
    {
        var breach = Breach.Of("breach");
        var offenders = Assert.Throws<ArgumentNullException>(() => breach.UnlessNone(null!, "things"));
        var label = Assert.Throws<ArgumentNullException>(() => breach.UnlessNone([], null!));
        Assert.Equal("offenders", offenders.ParamName);
        Assert.Contains("without the offenders", offenders.Message);
        Assert.Equal("label", label.ParamName);
        Assert.Contains("without saying what they are", label.Message);
    }
}
