using Halcyon.Domain.Calculation;

namespace Halcyon.Tests.Domain.Calculation;

public class MatrixTests
{
    [Theory]
    [InlineData("3", "3")]
    [InlineData("-0.25", "-1/4")]
    [InlineData("2/4", "1/2")]
    [InlineData("1.50", "3/2")]
    [InlineData("-3/-6", "1/2")]
    [InlineData("0/5", "0")]
    public void Fraction_ParsesExactlyAndReduces(string text, string expected) => Assert.Equal(expected, Fraction.Parse(text).ToString());

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("1/0")]
    [InlineData("-")]
    [InlineData("1.2.3")]
    public void Fraction_RejectsNonNumbers(string text) => Assert.Throws<FormatException>(() => Fraction.Parse(text));

    [Fact]
    public void Fraction_Arithmetic()
    {
        var half = Fraction.Parse("1/2");
        var third = Fraction.Parse("1/3");

        Assert.Equal("5/6", (half + third).ToString());
        Assert.Equal("1/6", (half - third).ToString());
        Assert.Equal("1/6", (half * third).ToString());
        Assert.Equal("3/2", (half / third).ToString());
        Assert.Equal("-1/2", (-half).ToString());
        Assert.True(half == Fraction.Parse("2/4"));
        Assert.True(half != third);
        Assert.Equal(half.GetHashCode(), Fraction.Parse("2/4").GetHashCode());
        Assert.False(half.Equals((object)"x"));
        Assert.Throws<DivideByZeroException>(() => half / Fraction.Zero);
    }

    [Fact]
    public void Parse_ReadsRowsOfSpacesAndCommas()
    {
        var matrix = Matrix.Parse("1 2\n3, 4\n\n");

        Assert.Equal(2, matrix.Rows);
        Assert.Equal(2, matrix.Columns);
        Assert.Equal("3", matrix[1, 0].ToString());
    }

    [Theory]
    [InlineData("")]
    [InlineData("1 2\n3")]
    [InlineData("1 x")]
    public void Parse_RejectsBadMatrices(string text) => Assert.Throws<FormatException>(() => Matrix.Parse(text));

    [Fact]
    public void Parse_RejectsHugeMatrices() => Assert.Throws<FormatException>(() => Matrix.Parse(string.Join('\n', Enumerable.Repeat("1", 13))));

    [Fact]
    public void Parse_RejectsMissingText() => Assert.Throws<ArgumentNullException>(() => Matrix.Parse(null!));

    [Fact]
    public void Determinant_IsExact() => Assert.Equal("-2", Matrix.Parse("1 2\n3 4").Determinant().ToString());

    [Fact]
    public void Determinant_NeedsRowSwapsAndHandlesSingular()
    {
        Assert.Equal("-1", Matrix.Parse("0 1\n1 0").Determinant().ToString());
        Assert.Equal("0", Matrix.Parse("1 2\n2 4").Determinant().ToString());
        Assert.Equal("-306", Matrix.Parse("6 1 1\n4 -2 5\n2 8 7").Determinant().ToString());
    }

    [Fact]
    public void Inverse_IsExactAndMultipliesToTheIdentity()
    {
        var matrix = Matrix.Parse("1 2\n3 4");

        var inverse = matrix.Inverse();

        Assert.Equal([" -2     1", "3/2  -1/2"], inverse.Render());
        Assert.Equal(["1  0", "0  1"], matrix.Multiply(inverse).Render());
    }

    [Fact]
    public void Inverse_RejectsSingularAndNonSquare()
    {
        Assert.Throws<InvalidOperationException>(() => Matrix.Parse("1 2\n2 4").Inverse());
        Assert.Throws<InvalidOperationException>(() => Matrix.Parse("1 2 3").Inverse());
    }

    [Fact]
    public void Transpose_FlipsRowsAndColumns() => Assert.Equal(["1  4", "2  5", "3  6"], Matrix.Parse("1 2 3\n4 5 6").Transpose().Render());

    [Fact]
    public void Rank_CountsIndependentRows()
    {
        Assert.Equal(1, Matrix.Parse("1 2\n2 4").ReducedRowEchelon().Rank);
        Assert.Equal(3, Matrix.Parse("1 0 0\n0 1 0\n0 0 1").ReducedRowEchelon().Rank);
        Assert.Equal(2, Matrix.Parse("1 2 3\n4 5 6\n7 8 9").ReducedRowEchelon().Rank);
    }

    [Fact]
    public void Rref_ReducesToLeadingOnes() => Assert.Equal(["1  0  -1", "0  1   2", "0  0   0"], Matrix.Parse("1 2 3\n4 5 6\n7 8 9").ReducedRowEchelon().Reduced.Render());

    [Fact]
    public void Power_UsesRepeatedSquaring()
    {
        var fibonacci = Matrix.Parse("1 1\n1 0");

        Assert.Equal("55", fibonacci.Power(10)[0, 1].ToString());
        Assert.Equal(["1  0", "0  1"], fibonacci.Power(0).Render());
    }

    [Fact]
    public void Power_RejectsBadArguments()
    {
        Assert.Throws<InvalidOperationException>(() => Matrix.Parse("1 2 3").Power(2));
        Assert.Throws<ArgumentOutOfRangeException>(() => Matrix.Parse("1").Power(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Matrix.Parse("1").Power(65));
    }

    [Fact]
    public void Multiply_RejectsMismatchedShapes()
    {
        Assert.Throws<ArgumentException>(() => Matrix.Parse("1 2").Multiply(Matrix.Parse("1 2")));
        Assert.Throws<ArgumentNullException>(() => Matrix.Parse("1").Multiply(null!));
    }
}
