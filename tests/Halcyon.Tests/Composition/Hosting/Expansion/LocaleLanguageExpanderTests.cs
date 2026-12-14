using Halcyon.Composition.Hosting;
using Halcyon.Composition.Hosting.Expansion;

namespace Halcyon.Tests.Composition.Hosting.Expansion;

public class LocaleLanguageExpanderTests
{
    private static ProcessContext With(params (string Name, string Value)[] variables) =>
        ProcessContext.Real.WithEnvironment(name => variables.Where(v => v.Name == name).Select(v => v.Value).FirstOrDefault());

    private readonly LocaleLanguageExpander expander = new();

    [Fact]
    public void Expand_WithoutTheMarker_DoesNotReadTheEnvironment()
    {
        var args = new[] { "--language", "german", "--name", "auto" };
        var context = ProcessContext.Real.WithEnvironment(name => name == "HALCYON_LANGUAGE" ? null : throw new InvalidOperationException("The locale must not be read."));

        Assert.Same(args, expander.Expand(args, context).Args);
    }

    [Theory]
    [InlineData("fr_FR.UTF-8", "french")]
    [InlineData("pt-BR", "portuguese")]
    [InlineData("DE", "german")]
    [InlineData("zh_CN@pinyin", "chinese")]
    [InlineData("lo_LA", "lao")]
    public void Expand_UsesTheLanguageOfTheLocale(string locale, string language) =>
        Assert.Equal(["--language", language], expander.Expand(["--language", "AUTO"], With(("LANG", locale))).Args);

    [Fact]
    public void Expand_PrefersLcAllOverLcMessagesOverLang() =>
        Assert.Equal(["--language", "spanish"], expander.Expand(["--language", "auto"], With(("LANG", "fr_FR"), ("LC_MESSAGES", "de_DE"), ("LC_ALL", "es_ES"))).Args);

    [Fact]
    public void Expand_SkipsBlankAndUnknownLocalesToTheNextVariable() =>
        Assert.Equal(["--language", "german"], expander.Expand(["--language", "auto"], With(("LC_ALL", " "), ("LC_MESSAGES", "xx_YY"), ("LANG", "de_DE"))).Args);

    [Theory]
    [InlineData("C")]
    [InlineData("POSIX")]
    [InlineData("xx_YY")]
    public void Expand_FallsBackToEnglish(string locale) =>
        Assert.Equal(["--language", "english"], expander.Expand(["--language", "auto"], With(("LANG", locale))).Args);

    [Fact]
    public void Expand_WithNothingSet_FallsBackToEnglish() =>
        Assert.Equal(["--language", "english"], expander.Expand(["--language", "auto"], With()).Args);

    [Fact]
    public void Expand_WithTheVariableSetToAuto_AddsTheLanguageArgument() =>
        Assert.Equal(["--name", "Ada", "--language", "french"], expander.Expand(["--name", "Ada"], With(("HALCYON_LANGUAGE", " Auto "), ("LANG", "fr_FR"))).Args);

    [Fact]
    public void Expand_WithTheVariableSetToAuto_LeavesAnExplicitLanguageToWin() =>
        Assert.Equal(["--language", "spanish"], expander.Expand(["--language", "spanish"], With(("HALCYON_LANGUAGE", "auto"), ("LANG", "fr_FR"))).Args);

    [Fact]
    public void Expand_WithTheVariableSetToAnotherLanguage_ChangesNothing()
    {
        var args = new[] { "--name", "Ada" };

        Assert.Same(args, expander.Expand(args, With(("HALCYON_LANGUAGE", "german"), ("LANG", "fr_FR"))).Args);
    }

    [Fact]
    public void Expand_WithNullArguments_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => expander.Expand(null!, With()));
        Assert.Throws<ArgumentNullException>(() => expander.Expand([], null!));
    }

    [Fact]
    public void Standard_PipelineResolvesTheLanguage() =>
        Assert.Equal(["--language", "french"], ExpansionPipeline.Standard.Run(["--language", "auto"], With(("LANG", "fr_CA"))).Args);
}
