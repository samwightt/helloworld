using System.Text;

namespace Halcyon.Domain.Text.Brainfuck;

/// <summary>Runs programs written in Brainfuck: a tape of 30,000 byte cells and the eight commands <c>+ - &lt; &gt; [ ] . ,</c>; every other character is a comment.</summary>
internal static class BrainfuckInterpreter
{
    /// <summary>The number of cells on the tape.</summary>
    public const int TapeLength = 30_000;

    /// <summary>Runs a program.</summary>
    /// <param name="program">The program text.</param>
    /// <param name="input">The text the program reads with <c>,</c> (as UTF-8 bytes); reading past its end gives 0.</param>
    /// <param name="maxSteps">The most commands to execute before giving up, at least 1.</param>
    /// <returns>What the program wrote with <c>.</c>, bytes decoded as UTF-8.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="program" /> or <paramref name="input" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxSteps" /> is less than 1.</exception>
    /// <exception cref="FormatException">The brackets do not match.</exception>
    /// <exception cref="InvalidOperationException">The program moves off the tape or runs more than <paramref name="maxSteps" /> commands.</exception>
    public static string Run(string program, string input, long maxSteps)
    {
        ArgumentNullException.ThrowIfNull(program);
        ArgumentNullException.ThrowIfNull(input);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxSteps, 1);
        var code = program.Where(c => "+-<>[].,".Contains(c)).ToArray();
        var jumps = MatchBrackets(code);
        var bytes = Encoding.UTF8.GetBytes(input);
        var tape = new byte[TapeLength];
        var output = new List<byte>();
        int pointer = 0, read = 0;
        long steps = 0;
        for (var counter = 0; counter < code.Length; counter++)
        {
            if (++steps > maxSteps)
            {
                throw new InvalidOperationException($"The program ran more than {maxSteps} steps (it may loop forever); raise the step limit to allow more.");
            }

            switch (code[counter])
            {
                case '+': tape[pointer]++; break;
                case '-': tape[pointer]--; break;
                case '>':
                    pointer++;
                    break;
                case '<':
                    pointer--;
                    break;
                case '.': output.Add(tape[pointer]); break;
                case ',': tape[pointer] = read < bytes.Length ? bytes[read++] : (byte)0; break;
                case '[' when tape[pointer] == 0: counter = jumps[counter]; break;
                case ']' when tape[pointer] != 0: counter = jumps[counter]; break;
            }

            if (pointer is < 0 or >= TapeLength)
            {
                throw new InvalidOperationException($"The program moved off the tape (cells 0 to {TapeLength - 1}).");
            }
        }

        return Encoding.UTF8.GetString(output.ToArray());
    }

    private static Dictionary<int, int> MatchBrackets(char[] code)
    {
        var jumps = new Dictionary<int, int>();
        var open = new Stack<int>();
        for (var index = 0; index < code.Length; index++)
        {
            if (code[index] == '[')
            {
                open.Push(index);
            }
            else if (code[index] == ']')
            {
                if (open.Count == 0)
                {
                    throw new FormatException($"Unmatched ']' at command {index + 1}.");
                }

                var start = open.Pop();
                jumps[start] = index;
                jumps[index] = start;
            }
        }

        return open.Count == 0 ? jumps : throw new FormatException($"Unmatched '[' at command {open.Peek() + 1}.");
    }
}
