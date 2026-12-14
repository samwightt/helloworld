using Halcyon.Composition.Cli;
using Halcyon.Composition.Cli.Choices;
using Halcyon.Composition.Hosting;
using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Composition.Cli;

public class GreetingRequestTests
{
    private static Greeting To(string name) => Greeting.Of(Salutation.Hello, new Recipient(name));

    [Fact]
    public void Greeting_IsTheFirstOfTheGreetings() =>
        Assert.Equal(To("Ada"), new GreetingRequest([To("Ada"), To("Grace")], GreetingLayout.Classic).Greeting);

    [Fact]
    public void Singles_SplitsIntoOneRequestPerGreetingInOrder()
    {
        var singles = new GreetingRequest([To("Ada"), To("Grace")], GreetingLayout.Classic, 3).Singles();

        Assert.Equal([To("Ada"), To("Grace")], singles.Select(single => single.Greeting));
        Assert.All(singles, single => Assert.Equal(1, single.Times));
    }

    [Fact]
    public void Equality_ComparesGreetingsByValueAndOrder()
    {
        var one = new GreetingRequest([To("Ada"), To("Grace")], GreetingLayout.Classic);

        Assert.Equal(one, new GreetingRequest([To("Ada"), To("Grace")], GreetingLayout.Classic));
        Assert.Equal(one.GetHashCode(), new GreetingRequest([To("Ada"), To("Grace")], GreetingLayout.Classic).GetHashCode());
        Assert.NotEqual(one, new GreetingRequest([To("Grace"), To("Ada")], GreetingLayout.Classic));
        Assert.NotEqual(one, new GreetingRequest([To("Ada"), To("Grace")], GreetingLayout.Classic, 2));
        Assert.NotEqual(one, new GreetingRequest([To("Ada"), To("Grace")], new GreetingLayout(", ", ".")));
        Assert.False(one.Equals(null));
    }

    [Fact]
    public void Equality_ComparesTheAlignment()
    {
        var left = new GreetingRequest(To("Ada"), GreetingLayout.Classic);
        var right = new GreetingRequest(To("Ada"), new LinePresentation(GreetingLayout.Classic, null, new LineAlignment(GreetingAlignment.Right, 40)));

        Assert.NotEqual(left, right);
        Assert.Equal(right, new GreetingRequest(To("Ada"), new LinePresentation(GreetingLayout.Classic, null, new LineAlignment(GreetingAlignment.Right, 40))));
    }

    [Fact]
    public void Equality_ComparesDryRun()
    {
        var real = new GreetingRequest(To("Ada"), GreetingLayout.Classic);
        var dry = new GreetingRequest(To("Ada"), new LinePresentation(GreetingLayout.Classic), 1, null, LineNumbering.None, true);

        Assert.NotEqual(real, dry);
        Assert.NotEqual(real.GetHashCode(), dry.GetHashCode());
        Assert.Equal(dry, new GreetingRequest(To("Ada"), new LinePresentation(GreetingLayout.Classic), 1, null, LineNumbering.None, true));
    }

    [Fact]
    public void Destination_OfADryRun_IsTheScreenWhateverTheTarget()
    {
        var dry = new GreetingRequest(To("Ada"), new LinePresentation(GreetingLayout.Classic), 1, OutputTarget.File("out.txt"), LineNumbering.None, true);

        Assert.Equal(OutputTarget.Screen, dry.Destination);
        Assert.Equal(OutputTarget.File("out.txt"), dry.Target);
        Assert.All(dry.Singles(), single => Assert.True(single.DryRun));
    }

    [Fact]
    public void Equality_ComparesSummary_AndLineCountMultipliesGreetingsByRounds()
    {
        var plain = new GreetingRequest([To("Ada"), To("Bob")], GreetingLayout.Classic, 3);
        var summed = new GreetingRequest([To("Ada"), To("Bob")], GreetingLayout.Classic, 3) { Summary = true };

        Assert.NotEqual(plain, summed);
        Assert.NotEqual(plain.GetHashCode(), summed.GetHashCode());
        Assert.Equal(6, plain.LineCount);
    }

    [Fact]
    public void Equality_ComparesCheck()
    {
        var plain = new GreetingRequest(To("Ada"), GreetingLayout.Classic);
        var check = new GreetingRequest(To("Ada"), GreetingLayout.Classic) { Check = true };

        Assert.NotEqual(plain, check);
        Assert.NotEqual(plain.GetHashCode(), check.GetHashCode());
    }

    [Fact]
    public void Equality_ComparesTheRoundGap()
    {
        var plain = new GreetingRequest(To("Ada"), GreetingLayout.Classic, 2);
        var gapped = new GreetingRequest(To("Ada"), GreetingLayout.Classic, 2) { RoundGap = 1 };

        Assert.NotEqual(plain, gapped);
        Assert.NotEqual(plain.GetHashCode(), gapped.GetHashCode());
    }

    [Fact]
    public void Equality_ComparesHeaderAndFooter()
    {
        var plain = new GreetingRequest(To("Ada"), GreetingLayout.Classic);

        Assert.NotEqual(plain, new GreetingRequest(To("Ada"), GreetingLayout.Classic) { Header = "h" });
        Assert.NotEqual(plain, new GreetingRequest(To("Ada"), GreetingLayout.Classic) { Footer = "f" });
        Assert.Equal(
            new GreetingRequest(To("Ada"), GreetingLayout.Classic) { Header = "h", Footer = "f" }.GetHashCode(),
            new GreetingRequest(To("Ada"), GreetingLayout.Classic) { Header = "h", Footer = "f" }.GetHashCode());
    }

    [Fact]
    public void Singles_CountFromNumberFrom()
    {
        var request = new GreetingRequest([To("Ada"), To("Grace")], new LinePresentation(GreetingLayout.Classic), 1, null, LineNumbering.Dot) { Numbers = new NumberSequence(From: 9) };

        Assert.Equal(["9. ", "10. "], request.Singles().Select(single => single.Frame.Prefix));
    }

    [Fact]
    public void Singles_CountInStepsOfNumberStep()
    {
        var request = new GreetingRequest([To("Ada"), To("Grace"), To("Linus")], new LinePresentation(GreetingLayout.Classic), 1, null, LineNumbering.Dot) { Numbers = new NumberSequence(From: 5, Step: 5) };

        Assert.Equal(["5. ", "10. ", "15. "], request.Singles().Select(single => single.Frame.Prefix));
    }

    [Fact]
    public void Singles_PadTheNumbersToNumberWidth()
    {
        var request = new GreetingRequest([To("Ada"), To("Grace")], new LinePresentation(GreetingLayout.Classic), 1, null, LineNumbering.Paren) { Numbers = new NumberSequence(Width: 3) };

        Assert.Equal(["001) ", "002) "], request.Singles().Select(single => single.Frame.Prefix));
    }

    [Fact]
    public void Singles_StartTheCountOverAfterNumberRestartLines()
    {
        var request = new GreetingRequest([To("A"), To("B"), To("C"), To("D"), To("E")], new LinePresentation(GreetingLayout.Classic), 1, null, LineNumbering.Dot) { Numbers = new NumberSequence(From: 10, Step: 5, Restart: 2) };

        Assert.Equal(["10. ", "15. ", "10. ", "15. ", "10. "], request.Singles().Select(single => single.Frame.Prefix));
    }

    [Theory]
    [InlineData(0, 5, "5. 4. 3. 2. 1. ")]
    [InlineData(2, 5, "2. 1. 2. 1. 1. ")]
    [InlineData(3, 4, "3. 2. 1. 1. ")]
    [InlineData(10, 3, "3. 2. 1. ")]
    public void Singles_WithNumberDown_CountDownWithinEachBlock(int restart, int count, string expected)
    {
        var names = Enumerable.Range(0, count).Select(index => To("N" + index)).ToArray();
        var request = new GreetingRequest(names, new LinePresentation(GreetingLayout.Classic), 1, null, LineNumbering.Dot) { Numbers = new NumberSequence(Restart: restart, Down: true) };

        Assert.Equal(expected, string.Concat(request.Singles().Select(single => single.Frame.Prefix)));
    }

    [Fact]
    public void Equality_ComparesRoundOrder()
    {
        var same = new GreetingRequest(To("Ada"), GreetingLayout.Classic);
        var rotating = new GreetingRequest(To("Ada"), GreetingLayout.Classic) { RoundOrder = Halcyon.Domain.Addressing.RoundOrder.Rotate };

        Assert.NotEqual(same, rotating);
        Assert.NotEqual(same.GetHashCode(), rotating.GetHashCode());
    }

    [Fact]
    public void SinglesByRound_WithTheSameOrder_SharesOneListBetweenRounds()
    {
        var request = new GreetingRequest([To("Ada"), To("Grace")], new LinePresentation(GreetingLayout.Classic), 3);
        var rounds = request.SinglesByRound();

        Assert.Equal(3, rounds.Count);
        Assert.Same(rounds[0], rounds[2]);
    }

    [Fact]
    public void SinglesByRound_WithRotation_NumbersByPlaceInEachRound()
    {
        var request = new GreetingRequest([To("Ada"), To("Grace")], new LinePresentation(GreetingLayout.Classic), 2, null, LineNumbering.Dot) { RoundOrder = Halcyon.Domain.Addressing.RoundOrder.Rotate };
        var rounds = request.SinglesByRound();

        Assert.Equal(["Ada", "Grace"], rounds[0].Select(single => single.Greetings[0].Recipient.ToString()));
        Assert.Equal(["Grace", "Ada"], rounds[1].Select(single => single.Greetings[0].Recipient.ToString()));
        Assert.Equal(["1. ", "2. "], rounds[1].Select(single => single.Frame.Prefix));
    }

    [Fact]
    public void Equality_ComparesRoundDividers()
    {
        var none = new GreetingRequest(To("Ada"), GreetingLayout.Classic);
        var divided = new GreetingRequest(To("Ada"), GreetingLayout.Classic) { RoundDividers = ["--"] };

        Assert.NotEqual(none, divided);
        Assert.Equal(divided, new GreetingRequest(To("Ada"), GreetingLayout.Classic) { RoundDividers = ["--"] });
    }

    [Fact]
    public void Equality_ComparesRoundFooters()
    {
        var none = new GreetingRequest(To("Ada"), GreetingLayout.Classic);
        var footed = new GreetingRequest(To("Ada"), GreetingLayout.Classic) { RoundFooters = ["End"] };

        Assert.NotEqual(none, footed);
        Assert.Equal(footed, new GreetingRequest(To("Ada"), GreetingLayout.Classic) { RoundFooters = ["End"] });
    }

    [Fact]
    public void Equality_ComparesRoundHeaders()
    {
        var none = new GreetingRequest(To("Ada"), GreetingLayout.Classic);
        var headed = new GreetingRequest(To("Ada"), GreetingLayout.Classic) { RoundHeaders = ["One"] };
        var same = new GreetingRequest(To("Ada"), GreetingLayout.Classic) { RoundHeaders = ["One"] };

        Assert.NotEqual(none, headed);
        Assert.Equal(headed, same);
        Assert.Equal(headed.GetHashCode(), same.GetHashCode());
    }

    [Fact]
    public void Equality_ComparesNumberDown()
    {
        var up = new GreetingRequest(To("Ada"), GreetingLayout.Classic);
        var down = new GreetingRequest(To("Ada"), GreetingLayout.Classic) { Numbers = new NumberSequence(Down: true) };

        Assert.NotEqual(up, down);
        Assert.NotEqual(up.GetHashCode(), down.GetHashCode());
    }

    [Fact]
    public void Equality_ComparesNumberRestart()
    {
        var one = new GreetingRequest(To("Ada"), GreetingLayout.Classic);
        var restarting = new GreetingRequest(To("Ada"), GreetingLayout.Classic) { Numbers = new NumberSequence(Restart: 3) };

        Assert.NotEqual(one, restarting);
        Assert.NotEqual(one.GetHashCode(), restarting.GetHashCode());
    }

    [Fact]
    public void Equality_ComparesNumberWidth()
    {
        var one = new GreetingRequest(To("Ada"), GreetingLayout.Classic);
        var wide = new GreetingRequest(To("Ada"), GreetingLayout.Classic) { Numbers = new NumberSequence(Width: 2) };

        Assert.NotEqual(one, wide);
        Assert.NotEqual(one.GetHashCode(), wide.GetHashCode());
    }

    [Fact]
    public void Equality_ComparesNumberStep()
    {
        var one = new GreetingRequest(To("Ada"), GreetingLayout.Classic);
        var two = new GreetingRequest(To("Ada"), GreetingLayout.Classic) { Numbers = new NumberSequence(Step: 2) };

        Assert.NotEqual(one, two);
        Assert.NotEqual(one.GetHashCode(), two.GetHashCode());
    }

    [Fact]
    public void Equality_ComparesNumberFrom()
    {
        var one = new GreetingRequest(To("Ada"), GreetingLayout.Classic);
        var five = new GreetingRequest(To("Ada"), GreetingLayout.Classic) { Numbers = new NumberSequence(From: 5) };

        Assert.NotEqual(one, five);
        Assert.NotEqual(one.GetHashCode(), five.GetHashCode());
    }

    [Fact]
    public void Equality_ComparesTheStream()
    {
        var screen = new GreetingRequest(To("Ada"), GreetingLayout.Classic);
        var error = new GreetingRequest(To("Ada"), GreetingLayout.Classic) { ToStandardError = true };

        Assert.NotEqual(screen, error);
        Assert.NotEqual(screen.GetHashCode(), error.GetHashCode());
    }

    [Fact]
    public void Equality_ComparesTheOutputPath()
    {
        var screen = new GreetingRequest(To("Ada"), GreetingLayout.Classic);
        var file = new GreetingRequest(To("Ada"), new LinePresentation(GreetingLayout.Classic), 1, OutputTarget.File("out.txt"));

        Assert.NotEqual(screen, file);
        Assert.Equal(file, new GreetingRequest(To("Ada"), new LinePresentation(GreetingLayout.Classic), 1, OutputTarget.File("out.txt")));
        Assert.Equal(file.GetHashCode(), new GreetingRequest(To("Ada"), new LinePresentation(GreetingLayout.Classic), 1, OutputTarget.File("out.txt")).GetHashCode());
    }

    [Fact]
    public void Equality_ComparesTheFrame()
    {
        var plain = new GreetingRequest(To("Ada"), GreetingLayout.Classic);
        var framed = new GreetingRequest(To("Ada"), new LinePresentation(GreetingLayout.Classic, new LineFrame("> ", "")));

        Assert.NotEqual(plain, framed);
        Assert.Equal(framed, new GreetingRequest(To("Ada"), new LinePresentation(GreetingLayout.Classic, new LineFrame("> ", ""))));
    }

    [Fact]
    public void Formatter_FramesTheLayoutThenAlignsTheWholeLine() =>
        Assert.Equal("   > Hello, Ada!", new GreetingRequest(To("Ada"), new LinePresentation(GreetingLayout.Classic, new LineFrame("> ", ""), new LineAlignment(GreetingAlignment.Right, 16))).Formatter.Format(To("Ada")));

    [Fact]
    public void Formatter_IsTheLayoutWhenUnaligned() =>
        Assert.Same(GreetingLayout.Classic, new GreetingRequest(To("Ada"), GreetingLayout.Classic).Formatter);

    [Fact]
    public void Formatter_PlacesTheLayoutsLineWhenAligned() =>
        Assert.Equal("   Hello, Ada!", new GreetingRequest(To("Ada"), new LinePresentation(GreetingLayout.Classic, null, new LineAlignment(GreetingAlignment.Right, 14))).Formatter.Format(To("Ada")));

    [Fact]
    public void Equality_ComparesTheNumbering()
    {
        var plain = new GreetingRequest([To("Ada")], new LinePresentation(GreetingLayout.Classic));
        var numbered = new GreetingRequest([To("Ada")], new LinePresentation(GreetingLayout.Classic), 1, null, LineNumbering.Dot);

        Assert.NotEqual(plain, numbered);
        Assert.NotEqual(plain.GetHashCode(), numbered.GetHashCode());
    }

    [Theory]
    [InlineData(LineNumbering.None, "Hello, Ada!", "Hello, Grace!")]
    [InlineData(LineNumbering.Dot, "1. Hello, Ada!", "2. Hello, Grace!")]
    [InlineData(LineNumbering.Paren, "1) Hello, Ada!", "2) Hello, Grace!")]
    public void Singles_NumberEachLineFromOne(LineNumbering numbering, string first, string second)
    {
        var singles = new GreetingRequest([To("Ada"), To("Grace")], new LinePresentation(GreetingLayout.Classic), 1, null, numbering).Singles();

        Assert.Equal(first, singles[0].Formatter.Format(singles[0].Greeting));
        Assert.Equal(second, singles[1].Formatter.Format(singles[1].Greeting));
    }

    [Fact]
    public void Singles_PutTheNumberBeforeTheUsersPrefix()
    {
        var single = new GreetingRequest([To("Ada")], new LinePresentation(GreetingLayout.Classic, new LineFrame("> ", "")), 1, null, LineNumbering.Dot).Singles()[0];

        Assert.Equal("1. > Hello, Ada!", single.Formatter.Format(single.Greeting));
    }

    [Fact]
    public void Singles_KeepTheTarget() =>
        Assert.All(
            new GreetingRequest([To("A"), To("B")], new LinePresentation(GreetingLayout.Classic), 1, OutputTarget.File("o", append: true)).Singles(),
            single => Assert.Equal(OutputTarget.File("o", append: true), single.Target));

    [Fact]
    public void Constructors_RejectMissingParts()
    {
        Assert.Equal("greetings", Assert.Throws<ArgumentNullException>(() => new GreetingRequest((IReadOnlyList<Greeting>)null!, GreetingLayout.Classic)).ParamName);
        Assert.Equal("greetings", Assert.Throws<ArgumentException>(() => new GreetingRequest(Array.Empty<Greeting>(), GreetingLayout.Classic)).ParamName);
        Assert.Equal("greeting", Assert.Throws<ArgumentNullException>(() => new GreetingRequest((Greeting)null!, GreetingLayout.Classic)).ParamName);
        Assert.Equal("layout", Assert.Throws<ArgumentNullException>(() => new GreetingRequest(To("Ada"), (GreetingLayout)null!)).ParamName);
        Assert.Equal("presentation", Assert.Throws<ArgumentNullException>(() => new GreetingRequest(To("Ada"), (LinePresentation)null!)).ParamName);
    }
}
