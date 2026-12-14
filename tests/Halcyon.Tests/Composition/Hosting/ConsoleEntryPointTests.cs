using Halcyon.Composition.Cli;
using Halcyon.Composition.Cli.Choices;
using Halcyon.Composition.Factories;
using Halcyon.Composition.Hosting;
using Halcyon.Application;
using Halcyon.Composition;
using Halcyon.Application.ExitCodes;

namespace Halcyon.Tests.Composition.Hosting;

[Collection("Console")]
public class ConsoleEntryPointTests
{
    [Fact]
    public void Run_PrintsHelloWorldToStandardOutputAndSucceeds()
    {
        var originalOut = Console.Out;
        var originalError = Console.Error;
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };
        try
        {
            Console.SetOut(output);
            Console.SetError(error);

            var code = ConsoleEntryPoint.Run();

            Assert.Equal(ExitCode.Success, code);
            Assert.Equal("Hello, World!\n", output.ToString());
            Assert.Equal("", error.ToString());
        }
        finally
        {
            Console.SetOut(originalOut);
            Console.SetError(originalError);
        }
    }

    [Fact]
    public void Run_CanBeCalledRepeatedlyWithTheSameResult()
    {
        var originalOut = Console.Out;
        var output = new StringWriter { NewLine = "\n" };
        try
        {
            Console.SetOut(output);

            ConsoleEntryPoint.Run();
            ConsoleEntryPoint.Run();

            Assert.Equal("Hello, World!\nHello, World!\n", output.ToString());
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    private sealed class FixedApplication(ExitCode code) : IApplication
    {
        public ExitCode Run() => code;
    }

    private sealed class FixedFactory(ExitCode code) : IApplicationFactory
    {
        public IApplication Create() => new FixedApplication(code);
    }

    [Fact]
    public void Run_WithAHost_ReturnsThatHostsExitCodeWithoutTouchingTheConsole()
    {
        var originalOut = Console.Out;
        var output = new StringWriter();
        try
        {
            Console.SetOut(output);

            var code = ConsoleEntryPoint.Run(new ApplicationHost(new FixedFactory(new ExitCode(42))));

            Assert.Equal(new ExitCode(42), code);
            Assert.Equal("", output.ToString());
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    [Fact]
    public void Run_WithAHost_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => ConsoleEntryPoint.Run((ApplicationHost)null!));

    [Fact]
    public void Run_NamesTheMissingHost()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => ConsoleEntryPoint.Run((ApplicationHost)null!));

        Assert.Equal("host", failure.ParamName);
        Assert.Contains("has no application host to run", failure.Message);
    }

    private static (ExitCode Code, string Out, string Err) RunWithArgs(params string[] args)
    {
        var originalOut = Console.Out;
        var originalError = Console.Error;
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };
        try
        {
            Console.SetOut(output);
            Console.SetError(error);
            return (ConsoleEntryPoint.Run(args), output.ToString(), error.ToString());
        }
        finally
        {
            Console.SetOut(originalOut);
            Console.SetError(originalError);
        }
    }

    [Fact]
    public void Run_WithNoArguments_GreetsTheWorld()
    {
        var (code, output, error) = RunWithArgs();

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hello, World!\n", output);
        Assert.Equal("", error);
    }

    [Fact]
    public void Run_WithAName_GreetsThatName()
    {
        var (code, output, error) = RunWithArgs("--name", "Ada");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hello, Ada!\n", output);
        Assert.Equal("", error);
    }

    [Fact]
    public void Run_WithASalutationAndAName_PrintsBoth()
    {
        var (code, output, error) = RunWithArgs("--salutation", "Howdy", "--name", "Ada");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Howdy, Ada!\n", output);
        Assert.Equal("", error);
    }

    [Theory]
    [InlineData("formal", "Hello, World.\n")]
    [InlineData("excited", "Hello, World!!!\n")]
    [InlineData("casual", "Hello World\n")]
    public void Run_WithAStyle_LaysTheGreetingOutThatWay(string style, string expected)
    {
        var (code, output, _) = RunWithArgs("--style", style);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(expected, output);
    }

    [Fact]
    public void Run_WithAnUnknownStyle_ReportsUsage()
    {
        var (code, output, error) = RunWithArgs("--style", "loud");

        Assert.Equal(ConsoleEntryPoint.UsageError, code);
        Assert.Equal("", output);
        Assert.StartsWith("halcyon: Unknown style 'loud'.", error);
    }

    [Theory]
    [InlineData("--help")]
    [InlineData("-h")]
    public void Run_WithHelp_PrintsTheHelpTextOnOutputAndSucceeds(string option)
    {
        var (code, output, error) = RunWithArgs(option);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(CommandLineHelp.HelpText + Environment.NewLine, output.Replace("\n", Environment.NewLine));
        Assert.Equal("", error);
    }

    [Fact]
    public void Run_WithVersion_PrintsTheVersionOnOutputAndSucceeds()
    {
        var (code, output, error) = RunWithArgs("--version");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(CommandLineHelp.VersionText + Environment.NewLine, output.Replace("\n", Environment.NewLine));
        Assert.Equal("", error);
    }

    [Fact]
    public void Run_WithHelp_DoesNotPrintAGreeting() =>
        Assert.NotEqual("Hello, World!\n", RunWithArgs("--help").Out);

    [Fact]
    public void Run_WithRepeat_PrintsTheGreetingThatManyTimes()
    {
        var (code, output, error) = RunWithArgs("--repeat", "3", "--name", "Ada");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hello, Ada!\nHello, Ada!\nHello, Ada!\n", output);
        Assert.Equal("", error);
    }

    [Fact]
    public void Run_WithABadRepeat_PrintsNothingAndReportsUsage()
    {
        var (code, output, error) = RunWithArgs("--repeat", "0");

        Assert.Equal(ConsoleEntryPoint.UsageError, code);
        Assert.Equal("", output);
        Assert.StartsWith("halcyon: --repeat needs a whole number from 1 to 100, not '0'.", error);
    }

    [Fact]
    public void Run_WithACase_PrintsTheRewrittenGreeting()
    {
        var (code, output, _) = RunWithArgs("--case", "upper", "--name", "Ada", "--style", "excited");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("HELLO, ADA!!!\n", output);
    }

    [Fact]
    public void Run_WithAnUnknownCase_ReportsUsage()
    {
        var (code, output, error) = RunWithArgs("--case", "bogus");

        Assert.Equal(ConsoleEntryPoint.UsageError, code);
        Assert.Equal("", output);
        Assert.StartsWith("halcyon: Unknown case 'bogus'.", error);
    }

    [Fact]
    public void Run_WithALanguage_OpensInThatLanguage()
    {
        var (code, output, error) = RunWithArgs("--language", "spanish", "--name", "Ada");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hola, Ada!\n", output);
        Assert.Equal("", error);
    }

    [Fact]
    public void Run_WithAnUnknownLanguage_ReportsUsage()
    {
        var (code, output, error) = RunWithArgs("--language", "klingon");

        Assert.Equal(ConsoleEntryPoint.UsageError, code);
        Assert.Equal("", output);
        Assert.StartsWith("halcyon: Unknown language 'klingon'.", error);
    }

    [Fact]
    public void Run_WithList_PrintsTheChoicesOnOutputAndSucceeds()
    {
        var (code, output, error) = RunWithArgs("--list", "styles");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("classic\nformal\nexcited\ncasual\nquestion\ndramatic\ndash\ncolon\nshout\nsurprised\ncheerful\nwavy\nsparkle\nhearty\ngrin\nwink\nkiss\n", output.Replace("\r\n", "\n"));
        Assert.Equal("", error);
    }

    [Fact]
    public void Run_WithAnUnknownList_ReportsUsage()
    {
        var (code, output, error) = RunWithArgs("--list", "colours");

        Assert.Equal(ConsoleEntryPoint.UsageError, code);
        Assert.Equal("", output);
        Assert.StartsWith("halcyon: Unknown list 'colours'.", error);
    }

    [Fact]
    public void Run_WithAnEnvironment_UsesItsDefaultsUnlessArgumentsOverrideThem()
    {
        var originalOut = Console.Out;
        var output = new StringWriter { NewLine = "\n" };
        try
        {
            Console.SetOut(output);
            Func<string, string?> env = name => name == "HALCYON_NAME" ? "Ada" : name == "HALCYON_LANGUAGE" ? "french" : null;

            ConsoleEntryPoint.Run([], env);
            ConsoleEntryPoint.Run(["--name", "Grace"], env);

            Assert.Equal("Bonjour, Ada!\nBonjour, Grace!\n", output.ToString());
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    [Fact]
    public void Run_WithABadVariable_ReportsUsageNamingIt()
    {
        var originalError = Console.Error;
        var error = new StringWriter { NewLine = "\n" };
        try
        {
            Console.SetError(error);

            var code = ConsoleEntryPoint.Run([], name => name == "HALCYON_REPEAT" ? "0" : null);

            Assert.Equal(ConsoleEntryPoint.UsageError, code);
            Assert.Contains("(Check the environment: HALCYON_REPEAT.)", error.ToString());
        }
        finally
        {
            Console.SetError(originalError);
        }
    }

    [Fact]
    public void Run_WithSeveralNames_GreetsThemTogether()
    {
        var (code, output, _) = RunWithArgs("--name", "Ada,Grace,Linus");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hello, Ada, Grace and Linus!\n", output);
    }

    [Fact]
    public void Run_WithAnEmptyNameInTheList_ReportsUsage()
    {
        var (code, output, error) = RunWithArgs("--name", "Ada,");

        Assert.Equal(ConsoleEntryPoint.UsageError, code);
        Assert.Equal("", output);
        Assert.StartsWith("halcyon: --name has an empty name in its list.", error);
    }

    [Fact]
    public void Run_WithNameDash_GreetsTheNamesReadFromInput()
    {
        var originalOut = Console.Out;
        var output = new StringWriter { NewLine = "\n" };
        try
        {
            Console.SetOut(output);

            var code = ConsoleEntryPoint.Run(["--name", "-"], _ => null, new StringReader("Ada\nGrace\nLinus\n"));

            Assert.Equal(ExitCode.Success, code);
            Assert.Equal("Hello, Ada, Grace and Linus!\n", output.ToString());
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    [Fact]
    public void Run_WithNameDashAndEmptyInput_ReportsUsage()
    {
        var originalError = Console.Error;
        var error = new StringWriter { NewLine = "\n" };
        try
        {
            Console.SetError(error);

            var code = ConsoleEntryPoint.Run(["--name", "-"], _ => null, new StringReader(""));

            Assert.Equal(ConsoleEntryPoint.UsageError, code);
            Assert.StartsWith("halcyon: --name needs a value that is not blank.", error.ToString());
        }
        finally
        {
            Console.SetError(originalError);
        }
    }

    [Fact]
    public void Run_WithGroupEach_PrintsALinePerName()
    {
        var (code, output, _) = RunWithArgs("--name", "Ada,Grace", "--group", "each");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hello, Ada!\nHello, Grace!\n", output);
    }

    [Fact]
    public void Run_WithGroupEachAndRepeat_RepeatsTheWholeRound()
    {
        var (_, output, _) = RunWithArgs("--name", "Ada,Grace", "--group", "each", "--repeat", "2");

        Assert.Equal("Hello, Ada!\nHello, Grace!\nHello, Ada!\nHello, Grace!\n", output);
    }

    [Theory]
    [InlineData(7, "Good morning, Ada!")]
    [InlineData(14, "Good afternoon, Ada!")]
    [InlineData(18, "Good evening, Ada!")]
    [InlineData(23, "Good night, Ada!")]
    public void Run_WithTimeOfDayAuto_UsesTheClock(int hour, string expected)
    {
        var originalOut = Console.Out;
        var output = new StringWriter { NewLine = "\n" };
        try
        {
            Console.SetOut(output);

            var code = ConsoleEntryPoint.Run(["--time-of-day", "auto", "--name", "Ada"], _ => null, TextReader.Null, () => new DateTime(2026, 12, 14, hour, 0, 0));

            Assert.Equal(ExitCode.Success, code);
            Assert.Equal(expected + "\n", output.ToString());
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    [Theory]
    [InlineData("time", "[14:05] Hello, Ada!\n", 0)]
    [InlineData("datetime", "[2026-12-14 14:05] Hello, Ada!\n", 0)]
    [InlineData("time", "", 2)]
    public void Run_WithATimestamp_PutsTheClockInFrontOfTheLine(string kind, string expected, int exit)
    {
        var originalOut = Console.Out;
        var originalError = Console.Error;
        var output = new StringWriter { NewLine = "\n" };
        Console.SetError(new StringWriter());
        try
        {
            Console.SetOut(output);

            var args = exit == 0 ? new[] { "--timestamp", kind, "--name", "Ada" } : new[] { "--timestamp", kind, "--prefix", "> " };
            var code = ConsoleEntryPoint.Run(args, _ => null, TextReader.Null, () => new DateTime(2026, 12, 14, 14, 5, 9));

            Assert.Equal(exit, code.Value);
            Assert.Equal(expected, output.ToString());
        }
        finally
        {
            Console.SetOut(originalOut);
            Console.SetError(originalError);
        }
    }

    [Fact]
    public void Run_WithANamedTimeOfDay_PrintsItsWords()
    {
        var (code, output, _) = RunWithArgs("--time-of-day", "morning");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Good morning, World!\n", output);
    }

    [Fact]
    public void Run_WithASeparatorAndATerminator_PrintsThem()
    {
        var (code, output, _) = RunWithArgs("--separator", " - ", "--terminator", "?", "--name", "Ada");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hello - Ada?\n", output);
    }

    [Fact]
    public void Run_WithAnEmptyTerminator_PrintsNoTerminator()
    {
        var (_, output, _) = RunWithArgs("--terminator", "");

        Assert.Equal("Hello, World\n", output);
    }

    [Fact]
    public void Run_WithAnUnprintableSeparator_ReportsUsage()
    {
        var (code, output, error) = RunWithArgs("--separator", "a\tb");

        Assert.Equal(ConsoleEntryPoint.UsageError, code);
        Assert.Equal("", output);
        Assert.StartsWith("halcyon: --separator cannot be used: ", error);
    }

    [Fact]
    public void Run_WithAlignRightAndAWidth_PadsTheLine()
    {
        var (code, output, _) = RunWithArgs("--align", "right", "--width", "20", "--name", "Ada");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("         Hello, Ada!\n", output);
    }

    [Fact]
    public void Run_WithAlignCenter_PadsEveryLineOfAGroup()
    {
        var (_, output, _) = RunWithArgs("--align", "center", "--width", "21", "--name", "Ada,Grace", "--group", "each");

        Assert.Equal("     Hello, Ada!\n    Hello, Grace!\n", output);
    }

    [Fact]
    public void Run_WithAWidthButNoAlign_ReportsUsage()
    {
        var (code, output, error) = RunWithArgs("--width", "20");

        Assert.Equal(ConsoleEntryPoint.UsageError, code);
        Assert.Equal("", output);
        Assert.StartsWith("halcyon: --width needs --align", error);
    }

    private static (ExitCode Code, string Out, string Err, Dictionary<string, StringWriter> Files) RunWithFiles(Func<string, bool, TextWriter>? opener, params string[] args)
    {
        var files = new Dictionary<string, StringWriter>();
        var context = ProcessContext.Real.WithEnvironment(_ => null).WithInput(TextReader.Null).WithOutputOpener(
            opener ?? ((path, _) => files[path] = new StringWriter { NewLine = "\n" }));
        var originalOut = Console.Out;
        var originalError = Console.Error;
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };
        try
        {
            Console.SetOut(output);
            Console.SetError(error);
            return (ConsoleEntryPoint.Run(args, context), output.ToString(), error.ToString(), files);
        }
        finally
        {
            Console.SetOut(originalOut);
            Console.SetError(originalError);
        }
    }

    [Fact]
    public void Run_WithDryRunAndAnOutputFile_ShowsTheLinesAndWritesNothing()
    {
        var opened = false;
        var (code, output, error, files) = RunWithFiles((_, _) => { opened = true; return new StringWriter(); }, "--dry-run", "--output", "out.txt", "--name", "Ada");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hello, Ada!\n", output);
        Assert.Equal("halcyon: dry run, nothing was written to 'out.txt'.\n", error);
        Assert.False(opened);
        Assert.Empty(files);
    }

    [Fact]
    public void Run_WithCheck_PrintsAndWritesNothingAndSucceeds()
    {
        var opened = false;
        var (code, output, error, _) = RunWithFiles((_, _) => { opened = true; return new StringWriter(); }, "--check", "--output", "o.txt", "--summary", "--name", "Ada");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("", output);
        Assert.Equal("", error);
        Assert.False(opened);
    }

    [Fact]
    public void Run_WithCheckAndABadValue_StillReportsUsage()
    {
        var (code, output, error) = RunWithArgs("--check", "--style", "loud");

        Assert.Equal(ConsoleEntryPoint.UsageError, code);
        Assert.Equal("", output);
        Assert.StartsWith("halcyon: Unknown style 'loud'.", error);
    }

    [Fact]
    public void Run_WithSummary_CountsEveryLinePrinted()
    {
        var (code, output, error) = RunWithArgs("--summary", "--name", "Ada,Grace", "--group", "each", "--repeat", "2");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hello, Ada!\nHello, Grace!\nHello, Ada!\nHello, Grace!\n", output);
        Assert.Equal("halcyon: printed 4 lines (2 people, 2 rounds).\n", error);
    }

    [Fact]
    public void Run_WithSummaryOfOneLine_UsesTheSingular()
    {
        var (_, _, error) = RunWithArgs("--summary");

        Assert.Equal("halcyon: printed 1 line.\n", error);
    }

    [Fact]
    public void Run_WithSummaryAndAFileThatCannotBeWritten_ReportsOnlyTheFailure()
    {
        var (code, _, error, _) = RunWithFiles((_, _) => throw new IOException("no way"), "--summary", "--output", "x.txt");

        Assert.Equal(ExitCode.Failure, code);
        Assert.DoesNotContain("printed", error);
    }

    [Fact]
    public void Run_WithDryRunAndNoOutputFile_JustPrintsWithoutANote()
    {
        var (code, output, error) = RunWithArgs("--dry-run", "--name", "Ada");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hello, Ada!\n", output);
        Assert.Equal("", error);
    }

    [Fact]
    public void Run_WithCsvFormat_WritesOneRecordPerGreeting()
    {
        var (code, output, error) = RunWithArgs("--format", "csv", "--name", "Ada,Grace", "--group", "each", "--salutation", "Hi");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hi,Ada,\"Hi, Ada!\"\nHi,Grace,\"Hi, Grace!\"\n", output);
        Assert.Equal("", error);
    }

    [Fact]
    public void Run_WithAlignAndFill_PadsWithTheCharacter()
    {
        var (code, output, _) = RunWithArgs("--align", "right", "--width", "20", "--fill", ".", "--name", "Ada");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(".........Hello, Ada!\n", output);
    }

    [Fact]
    public void Run_WithXmlFormat_WritesOneElementPerGreeting()
    {
        var (code, output, error) = RunWithArgs("--format", "xml", "--name", "Ada & Co");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("<greeting salutation=\"Hello\" recipient=\"Ada &amp; Co\">Hello, Ada &amp; Co!</greeting>\n", output);
        Assert.Equal("", error);
    }

    [Fact]
    public void Run_WithHtmlFormat_WritesOneEscapedListItemPerGreeting()
    {
        var (code, output, error) = RunWithArgs("--format", "html", "--name", "Ada & Co");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("<li>Hello, Ada &amp; Co!</li>\n", output);
        Assert.Equal("", error);
    }

    [Fact]
    public void Run_WithARoundGap_PutsBlankLinesBetweenRoundsOnly()
    {
        var (code, output, _) = RunWithArgs("--repeat", "3", "--round-gap", "2", "--name", "Ada");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hello, Ada!\n\n\nHello, Ada!\n\n\nHello, Ada!\n", output);
    }

    [Fact]
    public void Run_WithARoundGapAndAFile_PutsTheBlankLinesInTheFile()
    {
        var (_, output, _, files) = RunWithFiles(null, "--output", "o.txt", "--repeat", "2", "--round-gap", "1", "--name", "Ada");

        Assert.Equal("", output);
        Assert.Equal("Hello, Ada!\n\nHello, Ada!\n", files["o.txt"].ToString());
    }

    [Fact]
    public void Run_WithARoundGapButOneRound_AddsNothing()
    {
        var (_, output, _) = RunWithArgs("--round-gap", "4", "--name", "Ada");

        Assert.Equal("Hello, Ada!\n", output);
    }

    [Fact]
    public void Run_WithWidthAuto_RightAlignsToTheTerminalColumns()
    {
        Func<string, string?> env = name => name == "COLUMNS" ? "20" : null;
        var originalOut = Console.Out;
        var output = new StringWriter { NewLine = "\n" };
        try
        {
            Console.SetOut(output);

            var code = ConsoleEntryPoint.Run(["--align", "right", "--width", "auto", "--name", "Ada"], env, TextReader.Null);

            Assert.Equal(ExitCode.Success, code);
            Assert.Equal("         Hello, Ada!\n", output.ToString());
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    [Fact]
    public void Run_WithAnIndentAndNumbers_IndentsBeforeTheNumber()
    {
        var (code, output, _) = RunWithArgs("--indent", "3", "--number", "dot", "--name", "Ada,Grace", "--group", "each");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("   1. Hello, Ada!\n   2. Hello, Grace!\n", output);
    }

    [Fact]
    public void Run_WithAHeaderAndFooter_WrapsTheWholeOutputOnce()
    {
        var (code, output, _) = RunWithArgs("--header", "== Guests ==", "--footer", "-- end --", "--repeat", "2", "--name", "Ada");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("== Guests ==\nHello, Ada!\nHello, Ada!\n-- end --\n", output);
    }

    [Fact]
    public void Run_WithAHeaderAndFooterAndAFile_PutsThemInTheFile()
    {
        var (_, output, _, files) = RunWithFiles(null, "--output", "o.txt", "--header", "top", "--footer", "", "--name", "Ada");

        Assert.Equal("", output);
        Assert.Equal("top\nHello, Ada!\n\n", files["o.txt"].ToString());
    }

    [Fact]
    public void Run_WithAFooterAndAFailedWrite_WritesNoFooter()
    {
        var (code, _, error, _) = RunWithFiles((_, _) => throw new IOException("no way"), "--footer", "end", "--output", "o.txt");

        Assert.Equal(ExitCode.Failure, code);
        Assert.DoesNotContain("end", error.Replace("no way", ""));
    }

    [Fact]
    public void Run_WithNumberFrom_StartsEveryRoundAtThatNumber()
    {
        var (code, output, _) = RunWithArgs("--number", "roman", "--number-from", "4", "--name", "Ada,Grace", "--group", "each", "--repeat", "2");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("iv. Hello, Ada!\nv. Hello, Grace!\niv. Hello, Ada!\nv. Hello, Grace!\n", output);
    }

    [Fact]
    public void Run_WithRoundHeader_WritesALineBeforeEachRound()
    {
        var (code, output, _) = RunWithArgs("--name", "Ada", "--repeat", "2", "--round-header", "Round {round} of {rounds}");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Round 1 of 2\nHello, Ada!\nRound 2 of 2\nHello, Ada!\n", output);
    }

    [Fact]
    public void Run_WithRoundFooter_WritesALineAfterEachRound()
    {
        var (code, output, _) = RunWithArgs("--name", "Ada", "--repeat", "2", "--round-gap", "1", "--round-header", "[{round}", "--round-footer", "{round}]");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("[1\nHello, Ada!\n1]\n\n[2\nHello, Ada!\n2]\n", output);
    }

    [Fact]
    public void Run_WithRoundDivider_WritesALineBetweenTheRoundsOnly()
    {
        var (code, output, _) = RunWithArgs("--name", "Ada", "--repeat", "3", "--round-gap", "1", "--round-divider", "--- {round} ---");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hello, Ada!\n\n--- 2 ---\nHello, Ada!\n\n--- 3 ---\nHello, Ada!\n", output);
    }

    [Fact]
    public void Run_WithTheLoremSubcommand_WritesPlaceholderText()
    {
        var (code, output, _) = RunWithArgs("lorem", "--words", "4", "--seed", "1");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(4, output.Trim().Split(' ').Length);
    }

    [Fact]
    public void Run_WithTheLuaSubcommand_RunsTheScript()
    {
        var (code, output, _) = RunWithArgs("lua", "-e", "print(halcyon.case('upper', 'hi'))");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("HI\n", output);
    }

    [Fact]
    public void Run_WithABadSubcommandArgument_ReportsItsUsageAndExitsWithTwo()
    {
        var (code, output, error) = RunWithArgs("lorem", "--bogus");

        Assert.Equal(ConsoleEntryPoint.UsageError, code);
        Assert.Equal("", output);
        Assert.Contains("halcyon lorem: Unknown argument '--bogus'.", error);
    }

    [Fact]
    public void Run_WithHelp_ListsTheSubcommands()
    {
        var (_, output, _) = RunWithArgs("--help");

        Assert.Contains("lorem", output);
        Assert.Contains("lua", output);
    }

    [Fact]
    public void Run_WithRoundOrderRotate_StartsEachRoundOnTheNextName()
    {
        var (code, output, _) = RunWithArgs("--name", "Ada,Grace,Linus", "--group", "each", "--repeat", "3", "--round-order", "rotate", "--number", "dot");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("1. Hello, Ada!\n2. Hello, Grace!\n3. Hello, Linus!\n1. Hello, Grace!\n2. Hello, Linus!\n3. Hello, Ada!\n1. Hello, Linus!\n2. Hello, Ada!\n3. Hello, Grace!\n", output);
    }

    [Fact]
    public void Run_WithRoundOrderAlternate_ReversesEverySecondRound()
    {
        var (code, output, _) = RunWithArgs("--name", "Ada,Grace", "--group", "each", "--repeat", "3", "--round-order", "alternate");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hello, Ada!\nHello, Grace!\nHello, Grace!\nHello, Ada!\nHello, Ada!\nHello, Grace!\n", output);
    }

    [Fact]
    public void Run_WithNumberDown_CountsFromTheLastLine()
    {
        var (code, output, _) = RunWithArgs("--number", "dot", "--number-down", "--name", "Ada,Grace,Linus", "--group", "each");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("3. Hello, Ada!\n2. Hello, Grace!\n1. Hello, Linus!\n", output);
    }

    [Fact]
    public void Run_WithNumberRestart_StartsTheCountOver()
    {
        var (code, output, _) = RunWithArgs("--number", "dot", "--number-restart", "2", "--name", "Ada,Grace,Linus", "--group", "each");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("1. Hello, Ada!\n2. Hello, Grace!\n1. Hello, Linus!\n", output);
    }

    [Fact]
    public void Run_WithNumberWidth_PadsTheNumbers()
    {
        var (code, output, _) = RunWithArgs("--number", "dot", "--number-width", "3", "--name", "Ada,Grace", "--group", "each");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("001. Hello, Ada!\n002. Hello, Grace!\n", output);
    }

    [Fact]
    public void Run_WithNumberStep_CountsInSteps()
    {
        var (code, output, _) = RunWithArgs("--number", "dot", "--number-from", "10", "--number-step", "10", "--name", "Ada,Grace,Linus", "--group", "each");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("10. Hello, Ada!\n20. Hello, Grace!\n30. Hello, Linus!\n", output);
    }

    [Fact]
    public void Run_WithStreamStderr_WritesTheGreetingToStandardErrorOnly()
    {
        var (code, output, error) = RunWithArgs("--stream", "stderr", "--header", "top", "--name", "Ada");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("", output);
        Assert.Equal("top\nHello, Ada!\n", error);
    }

    [Fact]
    public void Run_WithStreamStderrAndASummary_PutsBothOnStandardError()
    {
        var (_, output, error) = RunWithArgs("--stream", "stderr", "--summary");

        Assert.Equal("", output);
        Assert.Equal("Hello, World!\nhalcyon: printed 1 line.\n", error);
    }

    [Fact]
    public void Run_WithStreamStderrAndADryRun_ShowsTheLinesOnStandardErrorWithTheNote()
    {
        var (_, output, error, files) = RunWithFiles(null, "--stream", "stderr", "--dry-run", "--output", "o.txt");

        Assert.Equal("", output);
        Assert.Equal("Hello, World!\nhalcyon: dry run, nothing was written to 'o.txt'.\n", error);
        Assert.Empty(files);
    }

    [Fact]
    public void Run_WithAnOutputFile_WritesTheGreetingThereAndNothingToTheScreen()
    {
        var (code, output, error, files) = RunWithFiles(null, "--output", "out.txt", "--name", "Ada");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("", output);
        Assert.Equal("", error);
        Assert.Equal("Hello, Ada!\n", files["out.txt"].ToString());
    }

    [Fact]
    public void Run_WithAnOutputFileAndGroupAndRepeat_WritesEveryLineToTheOneFile()
    {
        var (_, _, _, files) = RunWithFiles(null, "--output", "out.txt", "--name", "Ada,Grace", "--group", "each", "--repeat", "2");

        Assert.Equal("Hello, Ada!\nHello, Grace!\nHello, Ada!\nHello, Grace!\n", files["out.txt"].ToString());
    }

    [Fact]
    public void Run_WithOutputDash_StillPrintsToTheScreen()
    {
        var (_, output, _, files) = RunWithFiles(null, "--output", "-");

        Assert.Equal("Hello, World!\n", output);
        Assert.Empty(files);
    }

    [Theory]
    [InlineData(typeof(IOException))]
    [InlineData(typeof(UnauthorizedAccessException))]
    [InlineData(typeof(ArgumentException))]
    [InlineData(typeof(NotSupportedException))]
    public void Run_WhenTheOutputFileCannotBeOpened_SaysSoAndFails(Type failure)
    {
        var (code, output, error, _) = RunWithFiles((_, _) => throw (Exception)Activator.CreateInstance(failure, "no way")!, "--output", "/nope/out.txt");

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("", output);
        Assert.Equal("halcyon: cannot write '/nope/out.txt': no way\n", error);
    }

    [Fact]
    public void Run_WithAPrefixAndASuffix_FramesEveryLine()
    {
        var (code, output, _) = RunWithArgs("--prefix", "* ", "--suffix", " *", "--name", "Ada,Grace", "--group", "each");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("* Hello, Ada! *\n* Hello, Grace! *\n", output);
    }

    [Fact]
    public void Run_WithAPrefixAndAnAlignment_AlignsTheFramedLine()
    {
        var (_, output, _) = RunWithArgs("--prefix", "> ", "--align", "right", "--width", "17");

        Assert.Equal("  > Hello, World!\n", output);
    }

    [Fact]
    public void Run_WithAnUnprintablePrefix_ReportsUsage()
    {
        var (code, output, error) = RunWithArgs("--prefix", "a\tb");

        Assert.Equal(ConsoleEntryPoint.UsageError, code);
        Assert.Equal("", output);
        Assert.StartsWith("halcyon: --prefix cannot be used: ", error);
    }

    [Fact]
    public void Run_WithNumberDot_NumbersEachLineOfAGroup()
    {
        var (code, output, _) = RunWithArgs("--number", "dot", "--name", "Ada,Grace,Linus", "--group", "each");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("1. Hello, Ada!\n2. Hello, Grace!\n3. Hello, Linus!\n", output);
    }

    [Fact]
    public void Run_WithNumberAndRepeat_RestartsTheNumbersEachRound()
    {
        var (_, output, _) = RunWithArgs("--number", "paren", "--name", "Ada,Grace", "--group", "each", "--repeat", "2");

        Assert.Equal("1) Hello, Ada!\n2) Hello, Grace!\n1) Hello, Ada!\n2) Hello, Grace!\n", output);
    }

    [Fact]
    public void Run_WithNumberAndAPrefix_PutsTheNumberFirst()
    {
        var (_, output, _) = RunWithArgs("--number", "dot", "--prefix", "> ");

        Assert.Equal("1. > Hello, World!\n", output);
    }

    [Fact]
    public void Run_WithNumberAndAnOutputFile_NumbersTheFileLines()
    {
        var (_, output, _, files) = RunWithFiles(null, "--output", "o.txt", "--number", "dot", "--name", "A,B", "--group", "each");

        Assert.Equal("", output);
        Assert.Equal("1. Hello, A!\n2. Hello, B!\n", files["o.txt"].ToString());
    }

    [Fact]
    public void Run_WithFormatJson_PrintsOneObjectPerGreeting()
    {
        var (code, output, error) = RunWithArgs("--format", "json", "--name", "Ada,Grace", "--group", "each", "--salutation", "Hi");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal(
            "{\"salutation\":\"Hi\",\"recipient\":\"Ada\",\"text\":\"Hi, Ada!\"}\n{\"salutation\":\"Hi\",\"recipient\":\"Grace\",\"text\":\"Hi, Grace!\"}\n",
            output);
        Assert.Equal("", error);
    }

    [Fact]
    public void Run_WithFormatJsonAndNumber_NumbersTheLines()
    {
        var (_, output, _) = RunWithArgs("--format", "json", "--number", "dot");

        Assert.StartsWith("1. {\"salutation\":\"Hello\"", output);
    }

    [Fact]
    public void Run_WithFormatJsonAndAStyle_ReportsUsage()
    {
        var (code, output, error) = RunWithArgs("--format", "json", "--style", "formal");

        Assert.Equal(ConsoleEntryPoint.UsageError, code);
        Assert.Equal("", output);
        Assert.StartsWith("halcyon: --style has no effect on --format json", error);
    }

    private static (ExitCode Code, string Out, string Err) RunWithConfig(string? file, Func<string, string?>? environment, params string[] args)
    {
        var context = ProcessContext.Real
            .WithEnvironment(environment ?? (_ => null))
            .WithInput(TextReader.Null)
            .WithFileReader(path => file is null ? throw new FileNotFoundException($"no {path}") : new StringReader(file));
        var originalOut = Console.Out;
        var originalError = Console.Error;
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };
        try
        {
            Console.SetOut(output);
            Console.SetError(error);
            return (ConsoleEntryPoint.Run(args, context), output.ToString(), error.ToString());
        }
        finally
        {
            Console.SetOut(originalOut);
            Console.SetError(originalError);
        }
    }

    [Fact]
    public void Run_WithANamesFile_GreetsEveryNameInIt()
    {
        var (code, output, _) = RunWithConfig("Ada\nGrace\n", null, "--name", "@guests.txt", "--group", "each");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hello, Ada!\nHello, Grace!\n", output);
    }

    [Fact]
    public void Run_WithAnExcludeFile_LeavesThoseNamesOut()
    {
        var (code, output, _) = RunWithConfig("Grace\n", null, "--name", "Ada,Grace,Zed", "--exclude", "@blocked.txt", "--group", "each");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hello, Ada!\nHello, Zed!\n", output);
    }

    [Fact]
    public void Run_WithAMissingNamesFile_ReportsUsage()
    {
        var (code, output, error) = RunWithConfig(null, null, "--name", "@nope.txt");

        Assert.Equal(ConsoleEntryPoint.UsageError, code);
        Assert.Equal("", output);
        Assert.StartsWith("halcyon: cannot read the names file 'nope.txt': no nope.txt", error);
    }

    [Fact]
    public void Run_WithAConfigFile_UsesItsSettings()
    {
        var (code, output, _) = RunWithConfig("name = Ada\nstyle = excited\n# comment", null, "--config", "my.cfg");

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hello, Ada!!!\n", output);
    }

    [Fact]
    public void Run_WithAConfigFile_ArgumentsBeatTheFileAndTheFileBeatsTheEnvironment()
    {
        var (_, output, _) = RunWithConfig("name=Ada\nlanguage=spanish", name => name is "HALCYON_LANGUAGE" ? "french" : name is "HALCYON_STYLE" ? "formal" : null, "--config", "c", "--name", "Grace");

        Assert.Equal("Hola, Grace.\n", output);
    }

    [Fact]
    public void Run_WithAConfigFileThatCannotBeRead_ReportsUsage()
    {
        var (code, output, error) = RunWithConfig(null, null, "--config", "missing.cfg");

        Assert.Equal(ConsoleEntryPoint.UsageError, code);
        Assert.Equal("", output);
        Assert.StartsWith("halcyon: cannot read the config file 'missing.cfg': no missing.cfg\n", error);
    }

    [Fact]
    public void Run_WithABadLineInTheConfigFile_NamesTheLine()
    {
        var (code, _, error) = RunWithConfig("name=Ada\ncolour=red", null, "--config", "c");

        Assert.Equal(ConsoleEntryPoint.UsageError, code);
        Assert.StartsWith("halcyon: c line 2: 'colour' is not a setting a config file can give.", error);
    }

    [Fact]
    public void Run_WithABadValueInTheConfigFile_BlamesTheFile()
    {
        var (code, output, error) = RunWithConfig("style=loud", null, "--config", "my.cfg");

        Assert.Equal(ConsoleEntryPoint.UsageError, code);
        Assert.Equal("", output);
        Assert.Contains("Unknown style 'loud'.", error);
        Assert.Contains("(Check the config file: my.cfg.)", error);
    }

    [Fact]
    public void Run_WithABadArgumentAlongsideAConfigFile_DoesNotBlameTheFile()
    {
        var (_, _, error) = RunWithConfig("name=Ada", null, "--config", "my.cfg", "--bogus");

        Assert.StartsWith("halcyon: Unknown argument '--bogus'.", error);
        Assert.DoesNotContain("config file", error.Split('\n')[0]);
    }

    [Fact]
    public void Run_WithHelpAndAConfigFile_StillShowsHelp()
    {
        var (code, output, _) = RunWithConfig("style=loud", null, "--config", "c", "--help");

        Assert.Equal(ExitCode.Success, code);
        Assert.StartsWith("Usage: halcyon", output);
    }

    [Fact]
    public void Run_WithABadArgumentAndAnOutput_NeverOpensTheFile()
    {
        var (code, _, _, files) = RunWithFiles(null, "--output", "out.txt", "--bogus");

        Assert.Equal(ConsoleEntryPoint.UsageError, code);
        Assert.Empty(files);
    }

    [Theory]
    [InlineData("replace", false)]
    [InlineData("append", true)]
    public void Run_WithAnOutputMode_TellsTheOpenerWhetherToAppend(string mode, bool expected)
    {
        bool? appended = null;
        RunWithFiles((_, append) => { appended = append; return new StringWriter(); }, "--output", "out.txt", "--output-mode", mode);

        Assert.Equal(expected, appended);
    }

    [Fact]
    public void Run_WithNoOutputMode_Replaces()
    {
        bool? appended = null;
        RunWithFiles((_, append) => { appended = append; return new StringWriter(); }, "--output", "out.txt");

        Assert.False(appended);
    }

    [Fact]
    public void Run_WithAnOutputModeButNoFile_ReportsUsage()
    {
        var (code, _, error, files) = RunWithFiles(null, "--output-mode", "append");

        Assert.Equal(ConsoleEntryPoint.UsageError, code);
        Assert.StartsWith("halcyon: --output-mode needs --output with a file, to say which file to append.", error);
        Assert.Empty(files);
    }

    [Fact]
    public void Run_WithANullContext_RejectsIt() =>
        Assert.Equal("context", Assert.Throws<ArgumentNullException>(() => ConsoleEntryPoint.Run([], (ProcessContext)null!)).ParamName);

    [Fact]
    public void Run_WithABadArgument_ReportsUsageOnErrorAndGreetsNoone()
    {
        var (code, output, error) = RunWithArgs("--bogus");

        Assert.Equal(ConsoleEntryPoint.UsageError, code);
        Assert.Equal("", output);
        Assert.Equal("halcyon: Unknown argument '--bogus'.\nUsage: halcyon [--name <name>] [--salutation <word>] [--style <style>] [--template <text>] [--repeat <times>] [--round-gap <n>] [--header <text>] [--round-header <text>] [--round-footer <text>] [--round-divider <text>] [--round-order <how>] [--footer <text>] [--case <case>] [--language <language>] [--language-for <pairs>] [--time-of-day <part>] [--at <hour>] [--group <how>] [--per-line <n>] [--order <order>] [--shuffle <seed>] [--limit <n>] [--tail <n>] [--exclude <names>] [--only <names>] [--rename <pairs>] [--min-length <n>] [--max-length <n>] [--contains <text>] [--starts-with <text>] [--ends-with <text>] [--skip <n>] [--every <n>] [--truncate <n>] [--title <text>] [--conjunction <word>] [--separator <text>] [--terminator <text>] [--align <where>] [--width <n>] [--fill <char>] [--indent <n>] [--output <file>] [--output-mode <mode>] [--stream <stream>] [--prefix <text>] [--suffix <text>] [--number <style>] [--number-from <n>] [--number-step <n>] [--number-width <n>] [--number-restart <n>] [--number-down] [--format <kind>] [--config <file>] [--timestamp <kind>] [--dry-run] [--unique] [--summary] [--oxford-comma] [--check] [--initials] [--first-names] [--last-names] [--list <topic>] [--help] [--examples] [--version]\n", error);
    }
}
