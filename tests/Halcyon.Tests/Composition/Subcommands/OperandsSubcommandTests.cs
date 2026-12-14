using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Mathematics;
using Halcyon.Composition.Subcommands.Generators.NumberTheory;
using Halcyon.Composition.Subcommands.Generators.Combinatorics;

namespace Halcyon.Tests.Composition.Subcommands;

public class OperandsSubcommandTests
{
    [Fact]
    public void ABadOperandRefusesTheWholeCommandBeforeAnyOutput()
    {
        var (code, output, error) = SubcommandTestHost.Run(new FactorSubcommand(), ["12", "nope"]);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Equal(string.Empty, output);
        Assert.Contains("'nope'", error);
    }

    [Fact]
    public void NoOperandsShowsTheSubclassMessage()
    {
        var (code, _, error) = SubcommandTestHost.Run(new BaseSubcommand(), []);

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Give at least one number to convert.", error);
    }

    [Fact]
    public void OptionsAreValidatedBeforeOperands()
    {
        var (_, _, error) = SubcommandTestHost.Run(new BaseSubcommand(), ["zzz", "--from", "99"]);

        Assert.Contains("--from", error);
    }
}
