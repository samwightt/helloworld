using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.NumberTheory;

namespace Halcyon.Tests.Composition.Subcommands.Generators.NumberTheory;

public class CheckdigitSubcommandTests
{
    private static (Halcyon.Application.ExitCodes.ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new CheckdigitSubcommand(), args);

    private static string[] Lines(string output) => output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    [Fact]
    public void LuhnIsTheDefault() => Assert.Equal(["7992739871 → 79927398713"], Lines(Run("7992739871").Out));

    [Theory]
    [InlineData("isbn13", "978030640615", "978030640615 → 9780306406157")]
    [InlineData("isbn10", "043942089", "043942089 → 043942089X")]
    [InlineData("verhoeff", "236", "236 → 2363")]
    [InlineData("damm", "572", "572 → 5724")]
    public void SchemesAreSelectable(string scheme, string number, string expected) => Assert.Equal([expected], Lines(Run(number, "--scheme", scheme).Out));

    [Fact]
    public void HyphensAndSpacesAreIgnored() => Assert.Equal(["9780306406157"], Lines(Run("978-0-306-40615", "--scheme", "isbn13").Out).Select(line => line.Split(' ')[^1]));

    [Fact]
    public void ValidateReportsEachNumberAndFailsOnAnyWrongOne()
    {
        var (code, output, _) = Run("79927398713", "79927398710", "--validate");
        Assert.Equal(["79927398713: valid", "79927398710: invalid (the check digit should be 3)"], Lines(output));
        Assert.Equal(Halcyon.Application.ExitCodes.ExitCode.Of(1), code);
    }

    [Fact]
    public void ValidateSucceedsWhenAllAreRight() => Assert.Equal(Halcyon.Application.ExitCodes.ExitCode.Success, Run("79927398713", "--validate").Code);

    [Theory]
    [InlineData]
    [InlineData("12a")]
    [InlineData("12", "--scheme", "isbn13")]
    [InlineData("7", "--validate")]
    [InlineData("5", "--scheme", "rot13")]
    public void BadArgumentsAreUsageErrors(params string[] args) => Assert.Equal(SubcommandCatalog.UsageError, Run(args).Code);
}
