using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands;
using Halcyon.Composition.Subcommands.Transforms.Encoding;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Encoding;

public class BarcodeReadSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) =>
        SubcommandTestHost.Run(new BarcodeReadSubcommand(), args, input);

    [Fact]
    public void ItReadsABarcodeDrawnByTheBarcodeCommand()
    {
        var drawing = SubcommandTestHost.Run(new BarcodeSubcommand(), ["Hello 42", "--scale", "2"]).Out;

        var (code, output, _) = Run(drawing);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("HELLO 42" + Environment.NewLine, output);
    }

    [Fact]
    public void ALabelUnderTheBarsIsIgnored()
    {
        var drawing = SubcommandTestHost.Run(new BarcodeSubcommand(), ["12", "--ascii", "--label"]).Out;

        Assert.Equal("12" + Environment.NewLine, Run(drawing).Out);
    }

    [Theory]
    [InlineData("")]
    [InlineData("## ##")]
    public void UnreadableDrawingsAreUsageErrors(string input) => Assert.Equal(SubcommandCatalog.UsageError, Run(input).Code);
}
