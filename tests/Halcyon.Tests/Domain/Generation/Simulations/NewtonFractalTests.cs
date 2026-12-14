using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Tests.Domain.Generation.Simulations;

public class NewtonFractalTests
{
    [Fact]
    public void TheRootsAreTheRootsOfUnity()
    {
        var roots = NewtonFractal.Roots(4);

        Assert.Equal(4, roots.Count);
        Assert.Equal(1, roots[0].Real, 9);
        Assert.Equal(1, roots[1].Imaginary, 9);
        Assert.Equal(-1, roots[2].Real, 9);
        Assert.All(roots, root => Assert.Equal(0, (System.Numerics.Complex.Pow(root, 4) - 1).Magnitude, 9));
    }

    [Fact]
    public void ThePictureHasTheRequestedSize()
    {
        var lines = NewtonFractal.Compute(3, 40, 12, 1, 0, 0, 1).Render();

        Assert.Equal(12, lines.Count);
        Assert.All(lines, line => Assert.True(line.Length <= 40));
    }

    [Fact]
    public void ZoomedOnARootOnlyThatRootShows()
    {
        var fractal = NewtonFractal.Compute(5, 20, 8, 1, 1, 0, 200);

        Assert.Equal(1, fractal.BasinShares()[0], 6);
        Assert.All(fractal.Render(), line => Assert.Equal(new string('o', 20), line));
    }

    [Theory]
    [InlineData(3)]
    [InlineData(6)]
    public void EveryRootGetsAShareOfTheWholePicture(int degree)
    {
        var shares = NewtonFractal.Compute(degree, 60, 30, 1, 0, 0, 1).BasinShares();

        Assert.Equal(degree, shares.Length);
        Assert.All(shares, share => Assert.InRange(share, 0.05, 0.4));
        Assert.InRange(shares.Sum(), 0.95, 1.0);
    }

    [Fact]
    public void ADegreeThreePictureIsSymmetricAboutTheRealAxisInShares()
    {
        var shares = NewtonFractal.Compute(3, 80, 40, 1, 0, 0, 1).BasinShares();

        Assert.Equal(shares[1], shares[2], 2);
    }

    [Fact]
    public void ATinyRelaxationNeverSettlesInTime()
    {
        var fractal = NewtonFractal.Compute(3, 10, 6, 0.01, 0, 0, 1);

        Assert.Equal(0, fractal.BasinShares().Sum(), 9);
        Assert.All(fractal.Render(), line => Assert.Equal(string.Empty, line));
    }

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NewtonFractal.Compute(1, 10, 10, 1, 0, 0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => NewtonFractal.Compute(9, 10, 10, 1, 0, 0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => NewtonFractal.Compute(3, 3, 10, 1, 0, 0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => NewtonFractal.Compute(3, 10, 301, 1, 0, 0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => NewtonFractal.Compute(3, 10, 10, 0, 0, 0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => NewtonFractal.Compute(3, 10, 10, 1, 0, 0, 0));
    }
}
