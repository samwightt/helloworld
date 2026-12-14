using Halcyon.Composition.Cli.Options;
using Halcyon.Composition.Cli;

namespace Halcyon.Tests.Composition.Cli.Options;

public class NumberingOptionsTests
{
    private static (bool Ok, LineNumbering Numbering, int From, string? Problem) Read(params string[] pairs)
    {
        var values = new Dictionary<string, string>();
        for (var i = 0; i < pairs.Length; i += 2)
        {
            values[pairs[i]] = pairs[i + 1];
        }

        var ok = NumberingOptions.TryRead(values, out var numbering, out var from, out var problem);
        return (ok, numbering, from, problem);
    }

    [Fact]
    public void TryRead_WithNoOptions_DoesNotNumber() =>
        Assert.Equal((true, LineNumbering.None, 1, (string?)null), Read());

    [Fact]
    public void TryRead_WithANumbering_StartsAtOne() =>
        Assert.Equal((true, LineNumbering.Roman, 1, (string?)null), Read("--number", "roman"));

    [Fact]
    public void TryRead_WithAStart_UsesIt() =>
        Assert.Equal((true, LineNumbering.Dot, 5, (string?)null), Read("--number", "dot", "--number-from", "5"));

    [Fact]
    public void TryRead_WithAStartButNoNumbering_IsRefused() =>
        Assert.Equal("--number-from needs --number, to say how the lines are numbered.", Read("--number-from", "5").Problem);

    [Theory]
    [InlineData("0")]
    [InlineData("1001")]
    [InlineData("x")]
    public void TryRead_WithABadStart_IsRefused(string start) =>
        Assert.Equal($"--number-from needs a whole number from 1 to {GreetingRequest.MostNumberFrom}, not '{start}'.", Read("--number", "dot", "--number-from", start).Problem);

    private static (bool Ok, int Step, string? Problem) ReadStep(LineNumbering numbering, params string[] pairs)
    {
        var values = new Dictionary<string, string>();
        for (var i = 0; i < pairs.Length; i += 2)
        {
            values[pairs[i]] = pairs[i + 1];
        }

        var ok = NumberingOptions.TryReadStep(values, numbering, out var step, out var problem);
        return (ok, step, problem);
    }

    [Fact]
    public void TryReadStep_WithoutTheOption_StepsByOne() =>
        Assert.Equal((true, 1, (string?)null), ReadStep(LineNumbering.Dot));

    [Fact]
    public void TryReadStep_WithAStep_UsesIt() =>
        Assert.Equal((true, 10, (string?)null), ReadStep(LineNumbering.Dot, "--number-step", "10"));

    [Fact]
    public void TryReadStep_WithoutNumbering_IsRefused() =>
        Assert.Equal("--number-step needs --number, to say how the lines are numbered.", ReadStep(LineNumbering.None, "--number-step", "2").Problem);

    [Theory]
    [InlineData("0")]
    [InlineData("101")]
    [InlineData("x")]
    public void TryReadStep_WithABadStep_IsRefused(string step) =>
        Assert.Equal($"--number-step needs a whole number from 1 to {GreetingRequest.MostNumberStep}, not '{step}'.", ReadStep(LineNumbering.Dot, "--number-step", step).Problem);

    private static (bool Ok, int Width, string? Problem) ReadWidth(LineNumbering numbering, params string[] pairs)
    {
        var values = new Dictionary<string, string>();
        for (var i = 0; i < pairs.Length; i += 2)
        {
            values[pairs[i]] = pairs[i + 1];
        }

        var ok = NumberingOptions.TryReadWidth(values, numbering, out var width, out var problem);
        return (ok, width, problem);
    }

    [Fact]
    public void TryReadWidth_WithoutTheOption_DoesNotPad() =>
        Assert.Equal((true, 1, (string?)null), ReadWidth(LineNumbering.Dot));

    [Fact]
    public void TryReadWidth_WithAWidth_UsesIt() =>
        Assert.Equal((true, 3, (string?)null), ReadWidth(LineNumbering.Dot, "--number-width", "3"));

    [Fact]
    public void TryReadWidth_WithoutNumbering_IsRefused() =>
        Assert.Equal("--number-width needs --number, to say how the lines are numbered.", ReadWidth(LineNumbering.None, "--number-width", "3").Problem);

    [Theory]
    [InlineData("0")]
    [InlineData("7")]
    [InlineData("x")]
    public void TryReadWidth_WithABadWidth_IsRefused(string width) =>
        Assert.Equal($"--number-width needs a whole number from 1 to {GreetingRequest.MostNumberWidth}, not '{width}'.", ReadWidth(LineNumbering.Dot, "--number-width", width).Problem);

    private static (bool Ok, int Every, string? Problem) ReadRestart(LineNumbering numbering, params string[] pairs)
    {
        var values = new Dictionary<string, string>();
        for (var i = 0; i < pairs.Length; i += 2)
        {
            values[pairs[i]] = pairs[i + 1];
        }

        var ok = NumberingOptions.TryReadRestart(values, numbering, out var every, out var problem);
        return (ok, every, problem);
    }

    [Fact]
    public void TryReadRestart_WithoutTheOption_NeverRestarts() =>
        Assert.Equal((true, 0, (string?)null), ReadRestart(LineNumbering.Dot));

    [Fact]
    public void TryReadRestart_WithACount_UsesIt() =>
        Assert.Equal((true, 3, (string?)null), ReadRestart(LineNumbering.Dot, "--number-restart", "3"));

    [Fact]
    public void TryReadRestart_WithoutNumbering_IsRefused() =>
        Assert.Equal("--number-restart needs --number, to say how the lines are numbered.", ReadRestart(LineNumbering.None, "--number-restart", "3").Problem);

    [Theory]
    [InlineData("0")]
    [InlineData("1001")]
    [InlineData("x")]
    public void TryReadRestart_WithABadCount_IsRefused(string count) =>
        Assert.Equal($"--number-restart needs a whole number from 1 to {GreetingRequest.MostNumberRestart}, not '{count}'.", ReadRestart(LineNumbering.Dot, "--number-restart", count).Problem);

    [Fact]
    public void TryReadDown_WithoutTheFlag_CountsUp()
    {
        Assert.True(NumberingOptions.TryReadDown(new Dictionary<string, string>(), LineNumbering.Dot, out var down, out var problem));
        Assert.False(down);
        Assert.Null(problem);
    }

    [Fact]
    public void TryReadDown_WithTheFlag_CountsDown()
    {
        Assert.True(NumberingOptions.TryReadDown(new Dictionary<string, string> { ["--number-down"] = "" }, LineNumbering.Dot, out var down, out _));
        Assert.True(down);
    }

    [Fact]
    public void TryReadDown_WithoutNumbering_IsRefused()
    {
        Assert.False(NumberingOptions.TryReadDown(new Dictionary<string, string> { ["--number-down"] = "" }, LineNumbering.None, out _, out var problem));
        Assert.Equal("--number-down needs --number, to say how the lines are numbered.", problem);
    }

    [Fact]
    public void TryReadDown_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => NumberingOptions.TryReadDown(null!, LineNumbering.Dot, out _, out _));

    [Fact]
    public void TryReadRestart_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => NumberingOptions.TryReadRestart(null!, LineNumbering.Dot, out _, out _));

    [Fact]
    public void TryReadWidth_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => NumberingOptions.TryReadWidth(null!, LineNumbering.Dot, out _, out _));

    [Fact]
    public void TryReadStep_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => NumberingOptions.TryReadStep(null!, LineNumbering.Dot, out _, out _));

    [Fact]
    public void TryRead_WithAnUnknownNumbering_ListsTheChoices() =>
        Assert.StartsWith("Unknown numbering 'hex'. Choose one of: none, dot,", Read("--number", "hex").Problem);

    [Fact]
    public void TryRead_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => NumberingOptions.TryRead(null!, out _, out _, out _));
}
