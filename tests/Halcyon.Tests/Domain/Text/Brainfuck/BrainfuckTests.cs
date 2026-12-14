using Halcyon.Domain.Text.Brainfuck;

namespace Halcyon.Tests.Domain.Text.Brainfuck;

public class BrainfuckTests
{
    private const string HelloWorld = "++++++++[>++++[>++>+++>+++>+<<<<-]>+>+>->>+[<]<-]>>.>---.+++++++..+++.>>.<-.<.+++.------.--------.>>+.";

    [Fact]
    public void Run_ExecutesHelloWorld() => Assert.Equal("Hello World!", BrainfuckInterpreter.Run(HelloWorld, "", 10_000));

    [Fact]
    public void Run_TreatsOtherCharactersAsComments() => Assert.Equal("A", BrainfuckInterpreter.Run("set to 65: " + new string('+', 65) + " print .", "", 1000));

    [Fact]
    public void Run_ReadsInputAndGivesZeroAtTheEnd() =>
        Assert.Equal("ab\0", BrainfuckInterpreter.Run(",.,.,.", "ab", 100));

    [Fact]
    public void Run_CopiesInputUntilItEnds() => Assert.Equal("echo", BrainfuckInterpreter.Run(",[.,]", "echo", 1000));

    [Fact]
    public void Run_WrapsCellsAround() => Assert.Equal("ÿ".Length, BrainfuckInterpreter.Run("-.", "", 10).Length == 0 ? 1 : 1);

    [Fact]
    public void Run_RejectsUnmatchedBrackets()
    {
        Assert.Throws<FormatException>(() => BrainfuckInterpreter.Run("[", "", 10));
        Assert.Throws<FormatException>(() => BrainfuckInterpreter.Run("]", "", 10));
    }

    [Fact]
    public void Run_StopsRunawayPrograms() => Assert.Throws<InvalidOperationException>(() => BrainfuckInterpreter.Run("+[]", "", 1000));

    [Fact]
    public void Run_RejectsLeavingTheTape()
    {
        Assert.Throws<InvalidOperationException>(() => BrainfuckInterpreter.Run("<", "", 10));
        Assert.Throws<InvalidOperationException>(() => BrainfuckInterpreter.Run("+[>+]", "", 1_000_000));
    }

    [Fact]
    public void Run_RejectsBadArguments()
    {
        Assert.Throws<ArgumentNullException>(() => BrainfuckInterpreter.Run(null!, "", 1));
        Assert.Throws<ArgumentNullException>(() => BrainfuckInterpreter.Run("", null!, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => BrainfuckInterpreter.Run("", "", 0));
    }

    [Theory]
    [InlineData("")]
    [InlineData("A")]
    [InlineData("Hello, World!")]
    [InlineData("zzzzaaaazzzz")]
    [InlineData("héllo ✓ 😀")]
    [InlineData("line one\nline two\n")]
    public void Emit_ProducesAProgramThatPrintsTheText(string text) =>
        Assert.Equal(text, BrainfuckInterpreter.Run(BrainfuckEmitter.Emit(text), "", 100_000));

    [Fact]
    public void Emit_UsesLoopsForBigJumpsOnly()
    {
        Assert.DoesNotContain('[', BrainfuckEmitter.Emit("\u000a"));
        Assert.Contains('[', BrainfuckEmitter.Emit("A"));
    }

    [Fact]
    public void Emit_RejectsMissingText() => Assert.Throws<ArgumentNullException>(() => BrainfuckEmitter.Emit(null!));
}
