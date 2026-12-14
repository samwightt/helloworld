using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Generators.Combinatorics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Combinatorics;

public class SatSubcommandTests
{
    private const string Example = "a b\n-a c\n-b -c\n";

    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new SatSubcommand(), args, input);

    [Fact]
    public void ItFindsAModel()
    {
        var (code, output, _) = Run(Example);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("SAT\na -b c\n".Replace("\n", Environment.NewLine), output);
    }

    [Fact]
    public void AllListsTheModelsUpToTheLimit()
    {
        Assert.Equal("SAT\na -b c\n-a b -c\n".Replace("\n", Environment.NewLine), Run(Example, "--all").Out);
        Assert.Equal("SAT\na -b c\n".Replace("\n", Environment.NewLine), Run(Example, "--all", "--limit", "1").Out);
    }

    [Fact]
    public void CountReportsTheModels()
    {
        Assert.Equal("2 models" + Environment.NewLine, Run(Example, "--count").Out);
        Assert.Equal("1 model" + Environment.NewLine, Run("a\nb\n", "--count").Out);
    }

    [Fact]
    public void AnUnsatisfiableFormulaExitsOne()
    {
        var (code, output, _) = Run("a\n-a\n");

        Assert.Equal(ExitCode.Of(1), code);
        Assert.Equal("UNSAT" + Environment.NewLine, output);
        Assert.Equal(ExitCode.Of(1), Run("a\n-a\n", "--count").Code);
    }

    [Fact]
    public void BadFormulasAndOptionsAreRefused()
    {
        Assert.Equal(ExitCode.Of(2), Run("# nothing\n").Code);
        Assert.Equal(ExitCode.Of(2), Run(Example, "--all", "--count").Code);
        Assert.Equal(ExitCode.Of(2), Run(Example, "--limit", "0").Code);
    }
}
