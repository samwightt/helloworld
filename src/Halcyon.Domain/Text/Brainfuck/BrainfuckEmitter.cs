using System.Text;

namespace Halcyon.Domain.Text.Brainfuck;

/// <summary>Writes Brainfuck programs that print a given text.</summary>
internal static class BrainfuckEmitter
{
    /// <summary>Writes a program that prints <paramref name="text" />.</summary>
    /// <param name="text">The text to print, written as UTF-8 bytes.</param>
    /// <returns>A program using two cells: it moves the first cell to each byte in turn (with a multiplication loop in the second for big jumps) and prints it.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    public static string Emit(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var program = new StringBuilder();
        var current = 0;
        foreach (var value in Encoding.UTF8.GetBytes(text))
        {
            var delta = value - current;
            var step = delta < 0 ? '-' : '+';
            var size = Math.Abs(delta);
            if (size > 12)
            {
                var factor = (int)Math.Sqrt(size);
                program.Append('>').Append('+', factor).Append("[<").Append(step, size / factor).Append(">-]<").Append(step, size % factor);
            }
            else
            {
                program.Append(step, size);
            }

            program.Append('.');
            current = value;
        }

        return program.ToString();
    }
}
