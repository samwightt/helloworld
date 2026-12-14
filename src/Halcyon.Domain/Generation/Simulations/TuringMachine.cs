using System.Text;

namespace Halcyon.Domain.Generation.Simulations;

/// <summary>A Turing machine read from a table of rules (<c>state symbol -&gt; write move next</c>) and run on an unbounded tape.</summary>
internal sealed class TuringMachine
{
    /// <summary>The state that stops the machine.</summary>
    public const string HaltState = "halt";

    /// <summary>The symbol of an untouched tape cell.</summary>
    public const char Blank = '_';

    private readonly Dictionary<(string State, char Symbol), (char Write, int Move, string Next)> rules;

    private TuringMachine(Dictionary<(string State, char Symbol), (char Write, int Move, string Next)> rules, string start)
    {
        this.rules = rules;
        StartState = start;
    }

    /// <summary>How a run ended.</summary>
    public enum Outcome
    {
        /// <summary>The machine reached <see cref="HaltState" />.</summary>
        Halted,

        /// <summary>No rule matched the current state and symbol.</summary>
        Stuck,

        /// <summary>The step limit was reached first.</summary>
        StepLimit,
    }

    /// <summary>Gets the state the machine starts in (the first rule's state).</summary>
    public string StartState { get; }

    /// <summary>Gets how many rules the machine has.</summary>
    public int RuleCount => rules.Count;

    /// <summary>One moment of a run.</summary>
    /// <param name="Step">How many steps have been taken.</param>
    /// <param name="State">The current state.</param>
    /// <param name="Tape">The tape from the leftmost visited cell, with the head's cell in brackets.</param>
    public readonly record struct Snapshot(int Step, string State, string Tape);

    /// <summary>The result of a run.</summary>
    /// <param name="Outcome">How it ended.</param>
    /// <param name="Steps">The steps taken.</param>
    /// <param name="State">The state it ended in.</param>
    /// <param name="Tape">The final tape without surrounding blanks.</param>
    /// <param name="Trace">The snapshots before every step and at the end, when requested; otherwise empty.</param>
    public sealed record Execution(Outcome Outcome, int Steps, string State, string Tape, IReadOnlyList<Snapshot> Trace);

    /// <summary>Reads a rule table.</summary>
    /// <param name="text">One rule per line, such as <c>q0 1 -&gt; 0 R q1</c>; the move is <c>L</c>, <c>R</c> or <c>S</c> (stay); <c>_</c> is blank; <c>#</c> starts a comment.</param>
    /// <param name="start">The starting state, or <see langword="null" /> for the first rule's.</param>
    /// <returns>The machine.</returns>
    /// <exception cref="FormatException">A line is malformed, a rule repeats, or there are no rules.</exception>
    public static TuringMachine Parse(string text, string? start = null)
    {
        ArgumentNullException.ThrowIfNull(text);
        var rules = new Dictionary<(string, char), (char, int, string)>();
        string? first = null;
        var number = 0;
        foreach (var raw in text.Split('\n'))
        {
            number++;
            var line = raw.Split('#')[0].Trim();
            if (line.Length == 0)
            {
                continue;
            }

            var words = line.Replace("->", " ").Split([' ', '\t', '\r'], StringSplitOptions.RemoveEmptyEntries);
            if (words.Length != 5 || words[1].Length != 1 || words[2].Length != 1 || words[3].Length != 1 || "LRS".IndexOf(char.ToUpperInvariant(words[3][0])) < 0)
            {
                throw new FormatException($"Line {number}: expected 'state symbol -> write move next' with move L, R or S.");
            }

            var move = char.ToUpperInvariant(words[3][0]) switch { 'L' => -1, 'R' => 1, _ => 0 };
            if (!rules.TryAdd((words[0], words[1][0]), (words[2][0], move, words[4])))
            {
                throw new FormatException($"Line {number}: there is already a rule for state '{words[0]}' on '{words[1]}'.");
            }

            first ??= words[0];
        }

        if (first is null)
        {
            throw new FormatException("There are no rules.");
        }

        return new TuringMachine(rules, start ?? first);
    }

    /// <summary>Runs the machine.</summary>
    /// <param name="tape">The initial tape (<c>_</c> or a space is blank); its first character is under the head.</param>
    /// <param name="maxSteps">The most steps to take (at least 0).</param>
    /// <param name="keepTrace">Whether to record a <see cref="Snapshot" /> before every step.</param>
    /// <returns>The execution.</returns>
    public Execution Run(string tape, int maxSteps, bool keepTrace = false)
    {
        ArgumentNullException.ThrowIfNull(tape);
        ArgumentOutOfRangeException.ThrowIfNegative(maxSteps);
        var cells = new Dictionary<int, char>();
        for (var i = 0; i < tape.Length; i++)
        {
            cells[i] = tape[i] == ' ' ? Blank : tape[i];
        }

        var (state, head, steps) = (StartState, 0, 0);
        var trace = new List<Snapshot>();
        while (true)
        {
            if (keepTrace)
            {
                trace.Add(new Snapshot(steps, state, Draw(cells, head, true)));
            }

            if (state == HaltState)
            {
                return new Execution(Outcome.Halted, steps, state, Draw(cells, head, false), trace);
            }

            var symbol = cells.GetValueOrDefault(head, Blank);
            if (!rules.TryGetValue((state, symbol), out var rule))
            {
                return new Execution(Outcome.Stuck, steps, state, Draw(cells, head, false), trace);
            }

            if (steps == maxSteps)
            {
                return new Execution(Outcome.StepLimit, steps, state, Draw(cells, head, false), trace);
            }

            cells[head] = rule.Write;
            head += rule.Move;
            state = rule.Next;
            steps++;
        }
    }

    private static string Draw(Dictionary<int, char> cells, int head, bool mark)
    {
        var used = cells.Where(cell => cell.Value != Blank).Select(cell => cell.Key).ToList();
        if (mark)
        {
            used.Add(head);
        }

        if (used.Count == 0)
        {
            return string.Empty;
        }

        var builder = new StringBuilder();
        for (var cell = used.Min(); cell <= used.Max(); cell++)
        {
            var symbol = cells.GetValueOrDefault(cell, Blank);
            builder.Append(mark && cell == head ? $"[{symbol}]" : symbol.ToString());
        }

        return builder.ToString();
    }
}
