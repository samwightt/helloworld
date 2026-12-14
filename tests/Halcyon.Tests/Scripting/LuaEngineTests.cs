using Halcyon.Scripting.Lua;

namespace Halcyon.Tests.Scripting;

public class LuaEngineTests
{
    private static (object? Result, string Output) Run(string source, params LuaFunction[] functions)
    {
        var output = new StringWriter { NewLine = "\n" };
        var result = LuaEngine.Run(source, "test", functions, output);
        return (result, output.ToString());
    }

    [Fact]
    public void Print_WritesOneLinePerCall() =>
        Assert.Equal("a\nb\n", Run("print('a') print('b')").Output);

    [Fact]
    public void TheScript_CanReturnAValue()
    {
        Assert.Equal(3d, Run("return 1 + 2").Result);
        Assert.Equal("hi", Run("return 'hi'").Result);
        Assert.Equal(true, Run("return 1 < 2").Result);
        Assert.Null(Run("local x = 1").Result);
    }

    [Fact]
    public void HostFunctions_AreCalledThroughTheHalcyonTable()
    {
        var shout = new LuaFunction("shout", args => ((string)args[0]!).ToUpperInvariant() + "!");
        var twice = new LuaFunction("twice", args => (double)args[0]! * 2);

        Assert.Equal("HEY!\n42\n", Run("print(halcyon.shout('hey')) print(halcyon.twice(21))", shout, twice).Output);
    }

    [Fact]
    public void HostFunctions_CanReturnIntegersBooleansAndNothing()
    {
        var functions = new[]
        {
            new LuaFunction("seven", _ => 7),
            new LuaFunction("yes", _ => true),
            new LuaFunction("nothing", _ => null),
            new LuaFunction("other", _ => new object()),
        };

        var (_, output) = Run("print(halcyon.seven(), halcyon.yes(), halcyon.nothing(), type(halcyon.other()))", functions);

        Assert.Equal("7\ttrue\tnil\tstring\n", output);
    }

    [Fact]
    public void AHostFunction_RefusingItsArguments_ReportsItByName()
    {
        var picky = new LuaFunction("picky", _ => throw new ArgumentException("needs a name"));

        var failure = Assert.Throws<LuaException>(() => Run("halcyon.picky()", picky));

        Assert.Contains("halcyon.picky: needs a name", failure.Message);
    }

    [Fact]
    public void ASyntaxError_ThrowsLuaException() =>
        Assert.Throws<LuaException>(() => Run("this is not lua"));

    [Fact]
    public void ARuntimeError_ThrowsLuaException() =>
        Assert.Contains("boom", Assert.Throws<LuaException>(() => Run("error('boom')")).Message);

    [Fact]
    public void TheSandbox_HasNoFileOrOperatingSystemAccess() =>
        Assert.Equal("nil\tnil\n", Run("print(io, os and os.execute)").Output);

    [Fact]
    public void Run_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => LuaEngine.Run(null!, "x", [], TextWriter.Null));
        Assert.Throws<ArgumentNullException>(() => LuaEngine.Run("", null!, [], TextWriter.Null));
        Assert.Throws<ArgumentNullException>(() => LuaEngine.Run("", "x", null!, TextWriter.Null));
        Assert.Throws<ArgumentNullException>(() => LuaEngine.Run("", "x", [], null!));
    }
}
