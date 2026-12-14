using System.Numerics;
using Halcyon.Domain.Calculation.NumberTheory;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Tests.Domain.Calculation.NumberTheory;

public class ModularPowerTests
{
    [Fact]
    public void TheClassicExampleIs445() => Assert.Equal(445, (int)ModularPower.Compute(4, 13, 497).Result);

    [Fact]
    public void StepsFollowTheExponentBitsFromTheTop()
    {
        var (_, steps) = ModularPower.Compute(4, 13, 497);

        Assert.Equal([1, 1, 0, 1], steps.Select(step => step.Bit));
        Assert.Equal([4, 64, 120, 445], steps.Select(step => (int)step.Result));
        Assert.Equal([1, 16, 120, 484], steps.Select(step => (int)step.Squared));
    }

    [Fact]
    public void AgreesWithBigIntegerModPowOnManyInputs()
    {
        var random = new Random(11);
        for (var round = 0; round < 300; round++)
        {
            BigInteger value = random.Next(0, 100000), exponent = random.Next(0, 100000), modulus = random.Next(1, 100000);

            Assert.Equal(BigInteger.ModPow(value, exponent, modulus), ModularPower.Compute(value, exponent, modulus).Result);
        }
    }

    [Fact]
    public void HugeNumbersWork()
    {
        var value = BigInteger.Pow(10, 40) + 7;
        var exponent = BigInteger.Pow(3, 100);
        var modulus = BigInteger.Pow(2, 127) - 1;

        Assert.Equal(BigInteger.ModPow(value, exponent, modulus), ModularPower.Compute(value, exponent, modulus).Result);
    }

    [Fact]
    public void ZeroExponentGivesOneUnlessTheModulusIsOne()
    {
        Assert.Equal(1, (int)ModularPower.Compute(5, 0, 7).Result);
        Assert.Empty(ModularPower.Compute(5, 0, 7).Steps);
        Assert.Equal(0, (int)ModularPower.Compute(5, 0, 1).Result);
    }

    [Fact]
    public void OutOfRangeArgumentsAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ModularPower.Compute(-1, 2, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => ModularPower.Compute(1, -2, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => ModularPower.Compute(1, 2, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => ModularPower.Compute(1, BigInteger.One << ModularPower.MostExponentBits, 5));
    }
}
