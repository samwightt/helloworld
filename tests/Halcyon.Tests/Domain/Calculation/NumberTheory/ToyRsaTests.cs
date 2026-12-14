using System.Numerics;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Tests.Domain.Calculation.NumberTheory;

public class ToyRsaTests
{
    [Fact]
    public void TheTextbookKeysAreBuilt()
    {
        var keys = ToyRsa.CreateKeys(61, 53, 17);

        Assert.Equal(3233, (int)keys.Modulus);
        Assert.Equal(3120, (int)keys.Totient);
        Assert.Equal(2753, (int)keys.PrivateExponent);
        Assert.Equal(2790, (int)ToyRsa.Encrypt(keys, 65));
        Assert.Equal(65, (int)ToyRsa.Decrypt(keys, 2790));
    }

    [Fact]
    public void ADefaultExponentIsChosenAndInvertsCorrectly()
    {
        var small = ToyRsa.CreateKeys(61, 53);
        var large = ToyRsa.CreateKeys(1_000_003, 998_244_353);

        Assert.Equal(7, (int)small.PublicExponent);
        Assert.Equal(ToyRsa.CommonExponent, (int)large.PublicExponent);
        Assert.True(((small.PublicExponent * small.PrivateExponent) % small.Totient).IsOne);
        Assert.True(((large.PublicExponent * large.PrivateExponent) % large.Totient).IsOne);
    }

    [Fact]
    public void EveryMessageRoundTrips()
    {
        var keys = ToyRsa.CreateKeys(11, 13);

        for (var message = 0; message < (int)keys.Modulus; message++)
        {
            Assert.Equal(message, (int)ToyRsa.Decrypt(keys, ToyRsa.Encrypt(keys, message)));
        }
    }

    [Fact]
    public void LargePrimesRoundTrip()
    {
        var keys = ToyRsa.CreateKeys(999_999_937, 999_999_929);
        BigInteger message = 1234567890123456;

        Assert.Equal(message, ToyRsa.Decrypt(keys, ToyRsa.Encrypt(keys, message)));
    }

    [Theory]
    [InlineData(4, 7, null)]
    [InlineData(2, 7, null)]
    [InlineData(7, 7, null)]
    [InlineData(61, 53, 4L)]
    [InlineData(61, 53, 1L)]
    [InlineData(61, 53, 3120L)]
    [InlineData(1_000_000_000_039, 7, null)]
    public void BadKeyMaterialIsRefused(long p, long q, long? exponent) => Assert.Throws<ArgumentException>(() => ToyRsa.CreateKeys(p, q, exponent));

    [Fact]
    public void MessagesOutsideTheModulusAreRefused()
    {
        var keys = ToyRsa.CreateKeys(61, 53, 17);

        Assert.Throws<ArgumentOutOfRangeException>(() => ToyRsa.Encrypt(keys, keys.Modulus));
        Assert.Throws<ArgumentOutOfRangeException>(() => ToyRsa.Decrypt(keys, -1));
    }
}
