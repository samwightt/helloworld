using System.Numerics;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Domain.Calculation.NumberTheory;

/// <summary>Modular exponentiation by left-to-right square-and-multiply, with the working shown bit by bit.</summary>
internal static class ModularPower
{
    /// <summary>The most bits an exponent may have, which keeps traces readable and work small.</summary>
    public const int MostExponentBits = 4096;

    /// <summary>One bit of the exponent.</summary>
    /// <param name="Bit">The exponent bit, 0 or 1.</param>
    /// <param name="Squared">The running result after squaring it.</param>
    /// <param name="Result">The running result after the bit has been handled (multiplied by the base when the bit is 1).</param>
    public readonly record struct Step(int Bit, BigInteger Squared, BigInteger Result);

    /// <summary>Computes <c>base^exponent mod modulus</c>, recording every step.</summary>
    /// <param name="value">The base, 0 or more.</param>
    /// <param name="exponent">The exponent, 0 or more, up to <see cref="MostExponentBits" /> bits.</param>
    /// <param name="modulus">The modulus, 1 or more.</param>
    /// <returns>The result and one step for each bit of the exponent from the most significant down (none when the exponent is zero).</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static (BigInteger Result, IReadOnlyList<Step> Steps) Compute(BigInteger value, BigInteger exponent, BigInteger modulus)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        ArgumentOutOfRangeException.ThrowIfNegative(exponent);
        ArgumentOutOfRangeException.ThrowIfLessThan(modulus, BigInteger.One);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(exponent.GetBitLength(), MostExponentBits);
        var reduced = value % modulus;
        var result = BigInteger.One % modulus;
        var steps = new List<Step>();
        for (var bit = (int)exponent.GetBitLength() - 1; bit >= 0; bit--)
        {
            var squared = result * result % modulus;
            var set = !((exponent >> bit) & 1).IsZero;
            result = set ? squared * reduced % modulus : squared;
            steps.Add(new Step(set ? 1 : 0, squared, result));
        }

        return (result, steps);
    }
}
