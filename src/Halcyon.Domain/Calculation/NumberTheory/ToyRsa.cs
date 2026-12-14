using System.Numerics;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Domain.Calculation.NumberTheory;

/// <summary>A teaching-sized RSA: key generation from two small primes, and encryption and decryption of whole numbers. Not secure; for learning only.</summary>
internal static class ToyRsa
{
    /// <summary>The usual public exponent, tried first when no exponent is asked for.</summary>
    public const int CommonExponent = 65537;

    /// <summary>An RSA key pair with the numbers it was built from.</summary>
    /// <param name="P">The first prime.</param>
    /// <param name="Q">The second prime.</param>
    /// <param name="Modulus">p × q.</param>
    /// <param name="Totient">(p - 1)(q - 1).</param>
    /// <param name="PublicExponent">The public exponent e, coprime to the totient.</param>
    /// <param name="PrivateExponent">The private exponent d, with e × d ≡ 1 (mod totient).</param>
    public sealed record KeyPair(BigInteger P, BigInteger Q, BigInteger Modulus, BigInteger Totient, BigInteger PublicExponent, BigInteger PrivateExponent);

    /// <summary>Builds a key pair.</summary>
    /// <param name="p">A prime from 3 to <see cref="Factorization.Most" />.</param>
    /// <param name="q">A different prime in the same range.</param>
    /// <param name="exponent">The public exponent, or <see langword="null" /> to use 65537 when it fits and otherwise the smallest odd number from 3 that is coprime to the totient.</param>
    /// <returns>The key pair.</returns>
    /// <exception cref="ArgumentException">A number is not a suitable prime, the primes are equal, or the exponent is not between 2 and the totient and coprime to it.</exception>
    public static KeyPair CreateKeys(long p, long q, long? exponent = null)
    {
        foreach (var prime in new[] { p, q })
        {
            if (prime < 3 || prime > Factorization.Most || Factorization.Factor(prime) is not [{ Exponent: 1 }])
            {
                throw new ArgumentException($"{prime} is not a prime from 3 to {Factorization.Most}.");
            }
        }

        if (p == q)
        {
            throw new ArgumentException("The two primes must be different.");
        }

        var totient = (BigInteger)(p - 1) * (q - 1);
        var e = exponent is { } given ? given : CommonExponent < totient && Euclid.Gcd(CommonExponent, totient).IsOne ? CommonExponent : Smallest(totient);
        if (e < 2 || e >= totient || !Euclid.Gcd(e, totient).IsOne)
        {
            throw new ArgumentException($"The public exponent must be between 2 and {totient - 1} and share no factor with {totient}.");
        }

        var inverse = Euclid.Bezout(e, totient).X % totient;
        return new KeyPair(p, q, (BigInteger)p * q, totient, e, inverse.Sign < 0 ? inverse + totient : inverse);
    }

    /// <summary>Encrypts a number with the public key.</summary>
    /// <param name="keys">The key pair.</param>
    /// <param name="message">A number from 0 up to but not including the modulus.</param>
    /// <returns>message^e mod n.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The message is outside 0 to modulus - 1.</exception>
    public static BigInteger Encrypt(KeyPair keys, BigInteger message) => Apply(keys, message, keys.PublicExponent);

    /// <summary>Decrypts a number with the private key.</summary>
    /// <param name="keys">The key pair.</param>
    /// <param name="cipher">A number from 0 up to but not including the modulus.</param>
    /// <returns>cipher^d mod n.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The number is outside 0 to modulus - 1.</exception>
    public static BigInteger Decrypt(KeyPair keys, BigInteger cipher) => Apply(keys, cipher, keys.PrivateExponent);

    private static BigInteger Apply(KeyPair keys, BigInteger value, BigInteger exponent)
    {
        ArgumentNullException.ThrowIfNull(keys);
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(value, keys.Modulus);
        return ModularPower.Compute(value, exponent, keys.Modulus).Result;
    }

    private static BigInteger Smallest(BigInteger totient)
    {
        for (BigInteger candidate = 3; candidate < totient; candidate += 2)
        {
            if (Euclid.Gcd(candidate, totient).IsOne)
            {
                return candidate;
            }
        }

        return 2;
    }
}
