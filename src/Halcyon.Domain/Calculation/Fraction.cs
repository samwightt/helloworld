using System.Globalization;
using System.Numerics;
using Halcyon.Domain.Calculation.NumberTheory;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Domain.Calculation;

/// <summary>An exact rational number: a whole-number numerator over a positive denominator, always in lowest terms.</summary>
internal readonly struct Fraction : IEquatable<Fraction>
{
    /// <summary>Creates a fraction.</summary>
    /// <param name="numerator">The numerator.</param>
    /// <param name="denominator">The denominator, not zero (a negative one flips the sign).</param>
    /// <exception cref="DivideByZeroException"><paramref name="denominator" /> is zero.</exception>
    public Fraction(BigInteger numerator, BigInteger denominator)
    {
        if (denominator.IsZero)
        {
            throw new DivideByZeroException("A fraction cannot have a zero denominator.");
        }

        var divisor = BigInteger.GreatestCommonDivisor(numerator, denominator);
        if (denominator.Sign < 0)
        {
            divisor = -divisor;
        }

        Numerator = numerator / divisor;
        Denominator = denominator / divisor;
        if (Numerator.IsZero)
        {
            Denominator = BigInteger.One;
        }
    }

    /// <summary>Gets zero.</summary>
    public static Fraction Zero => new(0, 1);

    /// <summary>Gets one.</summary>
    public static Fraction One => new(1, 1);

    /// <summary>Gets the numerator (carries the sign).</summary>
    public BigInteger Numerator { get; }

    /// <summary>Gets the positive denominator; zero's is 1.</summary>
    public BigInteger Denominator { get; }

    /// <summary>Gets whether this is zero.</summary>
    public bool IsZero => Numerator.IsZero;

    /// <summary>Reads a number written as a whole number (<c>3</c>), a decimal (<c>-0.25</c>) or a ratio (<c>2/3</c>).</summary>
    /// <param name="text">The text.</param>
    /// <returns>The exact value.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="FormatException">The text is not a number, or a ratio has a zero denominator.</exception>
    public static Fraction Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var trimmed = text.Trim();
        var slash = trimmed.IndexOf('/');
        if (slash >= 0)
        {
            var top = Parse(trimmed[..slash]);
            var bottom = Parse(trimmed[(slash + 1)..]);
            return bottom.IsZero ? throw new FormatException($"'{text}' divides by zero.") : top / bottom;
        }

        var point = trimmed.IndexOf('.');
        var digits = point < 0 ? trimmed : trimmed.Remove(point, 1);
        var scale = point < 0 ? 0 : trimmed.Length - point - 1;
        return digits.Length > 0 && digits.All(c => char.IsAsciiDigit(c) || c == '-' && digits[0] == c) && digits != "-" && BigInteger.TryParse(digits, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value)
            ? new Fraction(value, BigInteger.Pow(10, scale))
            : throw new FormatException($"'{text}' is not a number (use 3, -0.25 or 2/3).");
    }

    /// <summary>Adds two fractions.</summary>
    /// <param name="left">The first.</param>
    /// <param name="right">The second.</param>
    /// <returns>The sum.</returns>
    public static Fraction operator +(Fraction left, Fraction right) =>
        new(left.Numerator * right.Denominator + right.Numerator * left.Denominator, left.Denominator * right.Denominator);

    /// <summary>Subtracts a fraction.</summary>
    /// <param name="left">The first.</param>
    /// <param name="right">The one to take away.</param>
    /// <returns>The difference.</returns>
    public static Fraction operator -(Fraction left, Fraction right) => left + -right;

    /// <summary>Negates a fraction.</summary>
    /// <param name="value">The fraction.</param>
    /// <returns>The same size with the opposite sign.</returns>
    public static Fraction operator -(Fraction value) => new(-value.Numerator, value.Denominator);

    /// <summary>Multiplies two fractions.</summary>
    /// <param name="left">The first.</param>
    /// <param name="right">The second.</param>
    /// <returns>The product.</returns>
    public static Fraction operator *(Fraction left, Fraction right) => new(left.Numerator * right.Numerator, left.Denominator * right.Denominator);

    /// <summary>Divides a fraction.</summary>
    /// <param name="left">The dividend.</param>
    /// <param name="right">The divisor, not zero.</param>
    /// <returns>The quotient.</returns>
    /// <exception cref="DivideByZeroException"><paramref name="right" /> is zero.</exception>
    public static Fraction operator /(Fraction left, Fraction right) => new(left.Numerator * right.Denominator, left.Denominator * right.Numerator);

    /// <summary>Compares two fractions for equality.</summary>
    /// <param name="left">The first.</param>
    /// <param name="right">The second.</param>
    /// <returns><see langword="true" /> when they are the same number.</returns>
    public static bool operator ==(Fraction left, Fraction right) => left.Equals(right);

    /// <summary>Compares two fractions for inequality.</summary>
    /// <param name="left">The first.</param>
    /// <param name="right">The second.</param>
    /// <returns><see langword="true" /> when they differ.</returns>
    public static bool operator !=(Fraction left, Fraction right) => !left.Equals(right);

    /// <inheritdoc />
    public bool Equals(Fraction other) => Numerator == other.Numerator && Denominator == other.Denominator;

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is Fraction other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(Numerator, Denominator);

    /// <summary>Writes the fraction.</summary>
    /// <returns>The whole number, or <c>numerator/denominator</c>.</returns>
    public override string ToString() => Denominator.IsOne ? Numerator.ToString(CultureInfo.InvariantCulture) : $"{Numerator.ToString(CultureInfo.InvariantCulture)}/{Denominator.ToString(CultureInfo.InvariantCulture)}";
}
