using Halcyon.Domain;
using Halcyon.Domain.Rendering;

namespace Halcyon.Tests.Domain;

public class LongGreetingTests
{
    [Fact]
    public void AGreetingOfTheLongestAllowedPartsStillRenders()
    {
        var salutation = new Salutation(new string('s', 200));
        var recipient = new Recipient(new string('r', 200));

        var text = Greeting.Of(salutation, recipient).Render(Punctuation.Standard());

        Assert.Equal(200 + ", ".Length + 200 + "!".Length, text.ToString().Length);
    }

    [Fact]
    public void ALineAtTheLongestLineLengthIsAcceptedAndOneMoreIsRefused()
    {
        Assert.Equal(GreetingText.LongestLine, new GreetingText(new string('a', GreetingText.LongestLine)).ToString().Length);
        Assert.Throws<ArgumentException>(() => new GreetingText(new string('a', GreetingText.LongestLine + 1)));
    }

    [Fact]
    public void TheLongestLineIsTwiceTheLongestTextPlusTwiceTheLongestMark() =>
        Assert.Equal((2 * 200) + (2 * 32), GreetingText.LongestLine);

    [Fact]
    public void AMaximalGreetingWithMaximalPunctuationRenders()
    {
        var punctuation = new Punctuation(new string(';', 32), new string('?', 32));

        var text = Greeting.Of(new Salutation(new string('s', 200)), new Recipient(new string('r', 200))).Render(punctuation);

        Assert.Equal(GreetingText.LongestLine, text.ToString().Length);
    }
}
