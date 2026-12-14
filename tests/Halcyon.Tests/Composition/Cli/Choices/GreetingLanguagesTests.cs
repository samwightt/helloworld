using Halcyon.Composition.Cli.Choices;
using Halcyon.Composition.Cli;
using Halcyon.Composition.Hosting;

namespace Halcyon.Tests.Composition.Cli.Choices;

public class GreetingLanguagesTests
{
    [Fact]
    public void EveryListedName_HasAWord()
    {
        foreach (var name in GreetingLanguages.Names)
        {
            Assert.True(GreetingLanguages.TryFind(name, out var word), name);
            Assert.False(string.IsNullOrWhiteSpace(word), name);
        }
    }

    [Fact]
    public void English_IsTheDefaultSalutation()
    {
        Assert.True(GreetingLanguages.TryFind("english", out var word));
        Assert.Equal(Halcyon.Domain.Salutation.Hello.ToString(), word);
    }

    [Fact]
    public void TryFind_IgnoresCase()
    {
        Assert.True(GreetingLanguages.TryFind("FrEnCh", out var word));
        Assert.Equal("Bonjour", word);
    }

    [Fact]
    public void TryFind_RefusesAnUnknownName() =>
        Assert.False(GreetingLanguages.TryFind("klingon", out _));

    [Fact]
    public void TryFind_RejectsNull() =>
        Assert.Equal("name", Assert.Throws<ArgumentNullException>(() => GreetingLanguages.TryFind(null!, out _)).ParamName);
}
