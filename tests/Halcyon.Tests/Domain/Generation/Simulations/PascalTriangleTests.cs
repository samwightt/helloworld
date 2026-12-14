using System.Numerics;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class PascalTriangleTests
{
    [Fact]
    public void ItDrawsTheNumbersCentred() =>
        Assert.Equal(
            "           1\n         1   1\n       1   2   1\n     1   3   3   1\n   1   4   6   4   1\n 1   5  10  10   5   1",
            PascalTriangle.Render(6, null));

    [Fact]
    public void ASingleRowIsJustOne() => Assert.Equal("1", PascalTriangle.Render(1, null));

    [Fact]
    public void ModulusTwoDrawsTheSierpinskiTriangle() =>
        Assert.Equal(
            "       *\n      * *\n     *   *\n    * * * *\n   *       *\n  * *     * *\n *   *   *   *\n* * * * * * * *",
            PascalTriangle.Render(8, 2));

    [Fact]
    public void TheLargestNumberTriangleIsExact()
    {
        // Row 59 (the 60th) has the middle entry C(59, 29) = 59132290782430712 (fits in 64 bits).
        var middle = (BigInteger)59132290782430712;

        Assert.Contains(middle.ToString(), PascalTriangle.Render(60, null));
    }

    [Fact]
    public void ModulusThreeMarksTheNonMultiplesOfThree()
    {
        var lines = PascalTriangle.Render(4, 3).Split('\n');

        Assert.Equal("   *", lines[0]);
        Assert.Equal("  * *", lines[1]);
        Assert.Equal(" * * *", lines[2]);
        // Row 3 is 1 3 3 1: the 3s are divisible by 3, so they are left blank.
        Assert.Equal("*     *", lines[3]);
    }

    [Fact]
    public void ALargePatternWorksWithoutOverflow() =>
        Assert.Equal(128, PascalTriangle.Render(128, 2).Split('\n').Length);

    [Fact]
    public void NoLineEndsInASpace() =>
        Assert.All(PascalTriangle.Render(20, 2).Split('\n').Concat(PascalTriangle.Render(20, null).Split('\n')), line => Assert.Equal(line.TrimEnd(), line));

    [Theory]
    [InlineData(0, null)]
    [InlineData(61, null)]
    [InlineData(129, 2)]
    [InlineData(5, 1)]
    [InlineData(5, 1001)]
    public void BadArgumentsAreRefused(int rows, int? modulus) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => PascalTriangle.Render(rows, modulus));
}
