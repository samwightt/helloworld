using System.Numerics;
using System.Text;

namespace Halcyon.Domain.Calculation.NumberTheory;

/// <summary>Zeckendorf's representation: every positive whole number is a unique sum of non-consecutive Fibonacci numbers.</summary>
internal static class Zeckendorf
{
    /// <summary>The most decimal digits a number may have.</summary>
    public const int MostDigits = 300;

    /// <summary>Splits a number into non-consecutive Fibonacci numbers (1, 2, 3, 5, 8, …) by the greedy method.</summary>
    /// <param name="number">A positive whole number of at most <see cref="MostDigits" /> digits.</param>
    /// <returns>The Fibonacci numbers in decreasing order.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="number" /> is out of range.</exception>
    public static IReadOnlyList<BigInteger> Terms(BigInteger number)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(number, BigInteger.One);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(number, BigInteger.Pow(10, MostDigits));
        var fibonacci = Scale(number);
        var terms = new List<BigInteger>();
        var remaining = number;
        for (var index = fibonacci.Count - 1; index >= 0; index--)
        {
            if (fibonacci[index] <= remaining)
            {
                terms.Add(fibonacci[index]);
                remaining -= fibonacci[index];
            }
        }

        return terms;
    }

    /// <summary>Writes the representation as a string of 0s and 1s, one digit per Fibonacci number from the largest down to 1 (no two 1s are adjacent).</summary>
    /// <param name="number">As for <see cref="Terms" />.</param>
    /// <returns>The Fibonacci-base digits, for example <c>10010100</c> for 100.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="number" /> is out of range.</exception>
    public static string Digits(BigInteger number)
    {
        var terms = Terms(number);
        var used = terms.ToHashSet();
        var digits = new StringBuilder();
        foreach (var value in Scale(number).AsEnumerable().Reverse())
        {
            digits.Append(used.Contains(value) ? '1' : '0');
        }

        return digits.ToString().TrimStart('0');
    }

    private static List<BigInteger> Scale(BigInteger number)
    {
        List<BigInteger> fibonacci = [1, 2];
        while (fibonacci[^1] <= number)
        {
            fibonacci.Add(fibonacci[^1] + fibonacci[^2]);
        }

        return fibonacci;
    }
}
