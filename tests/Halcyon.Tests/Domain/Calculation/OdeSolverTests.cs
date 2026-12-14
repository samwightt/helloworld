using Halcyon.Domain.Calculation;

namespace Halcyon.Tests.Domain.Calculation;

public class OdeSolverTests
{
    private static IReadOnlyList<(double X, double Y)> Solve(string f, double y0, double x1, int steps, OdeMethod method, double x0 = 0) =>
        OdeSolver.Solve(OdeSolver.FunctionOf(f), x0, y0, x1, steps, method);

    [Fact]
    public void TheResultHasOnePointPerStepPlusTheStart()
    {
        var points = Solve("y", 1, 1, 10, OdeMethod.Euler);

        Assert.Equal(11, points.Count);
        Assert.Equal((0.0, 1.0), points[0]);
        Assert.Equal(1.0, points[^1].X, 12);
    }

    [Fact]
    public void EulerGivesTheKnownTenStepEstimateOfE() => Assert.Equal(Math.Pow(1.1, 10), Solve("y", 1, 1, 10, OdeMethod.Euler)[^1].Y, 10);

    [Theory]
    [InlineData((int)OdeMethod.Euler, 0.07)]
    [InlineData((int)OdeMethod.Heun, 0.005)]
    [InlineData((int)OdeMethod.Rk4, 1e-6)]
    public void EachMethodApproachesTheExponentialWithItsOrder(int method, double tolerance) =>
        Assert.InRange(Math.Abs(Solve("y", 1, 1, 20, (OdeMethod)method)[^1].Y - Math.E), 0, tolerance);

    [Fact]
    public void HigherOrderMethodsAreMoreAccurateForTheSameSteps()
    {
        double Error(OdeMethod method) => Math.Abs(Solve("y", 1, 1, 10, method)[^1].Y - Math.E);

        Assert.True(Error(OdeMethod.Rk4) < Error(OdeMethod.Heun));
        Assert.True(Error(OdeMethod.Heun) < Error(OdeMethod.Euler));
    }

    [Fact]
    public void ADependenceOnXIsHonouredAndRk4IsExactForALinearSlope() =>
        Assert.Equal(2, Solve("x", 0, 2, 4, OdeMethod.Rk4)[^1].Y, 12);

    [Fact]
    public void ALinearEquationHasTheKnownSolution() =>
        Assert.Equal(2 * Math.Exp(-1), Solve("x - y", 1, 1, 100, OdeMethod.Rk4)[^1].Y, 6);

    [Fact]
    public void IntegratingBackwardsIsAllowed()
    {
        var points = Solve("y", Math.E, 0, 50, OdeMethod.Rk4, 1);

        Assert.Equal(1, points[^1].Y, 6);
    }

    [Fact]
    public void ASolutionThatBlowsUpIsReported() =>
        Assert.Throws<InvalidOperationException>(() => Solve("y^2", 1, 2, 100, OdeMethod.Rk4));

    [Fact]
    public void FunctionOfRefusesBrokenExpressions() => Assert.Throws<FormatException>(() => OdeSolver.FunctionOf("y +"));

    [Theory]
    [InlineData(0, 0.0, 1.0)]
    [InlineData(10, 1.0, 1.0)]
    [InlineData(10, 0.0, double.PositiveInfinity)]
    public void BadRangesAreRefused(int steps, double x0, double x1)
    {
        if (steps == 0)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => OdeSolver.Solve((_, y) => y, x0, 1, x1, steps, OdeMethod.Rk4));
        }
        else
        {
            Assert.Throws<ArgumentException>(() => OdeSolver.Solve((_, y) => y, x0, 1, x1, steps, OdeMethod.Rk4));
        }
    }
}
