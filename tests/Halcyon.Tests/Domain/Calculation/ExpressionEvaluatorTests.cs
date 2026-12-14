using Halcyon.Domain.Calculation;

namespace Halcyon.Tests.Domain.Calculation;

public class ExpressionEvaluatorTests
{
    [Theory]
    [InlineData("1 + 2", 3)]
    [InlineData("2 + 3 * 4", 14)]
    [InlineData("(2 + 3) * 4", 20)]
    [InlineData("10 - 4 - 3", 3)]
    [InlineData("100 / 10 / 5", 2)]
    [InlineData("7 % 4", 3)]
    [InlineData("2 ^ 10", 1024)]
    [InlineData("2 ^ 3 ^ 2", 512)]
    [InlineData("-2 ^ 2", -4)]
    [InlineData("(-2) ^ 2", 4)]
    [InlineData("2 ^ -1", 0.5)]
    [InlineData("--3", 3)]
    [InlineData("+3", 3)]
    [InlineData("3 - -3", 6)]
    [InlineData("1.5e3", 1500)]
    [InlineData("2e-2", 0.02)]
    [InlineData(".5 + .5", 1)]
    [InlineData("  4   *   5  ", 20)]
    public void ItEvaluatesArithmetic(string expression, double expected) => Assert.Equal(expected, ExpressionEvaluator.Evaluate(expression), 10);

    [Theory]
    [InlineData("sqrt(16)", 4)]
    [InlineData("abs(-3)", 3)]
    [InlineData("sign(-9)", -1)]
    [InlineData("floor(2.7)", 2)]
    [InlineData("ceil(2.1)", 3)]
    [InlineData("round(2.5)", 3)]
    [InlineData("round(-2.5)", -3)]
    [InlineData("min(3, 1, 2)", 1)]
    [InlineData("max(3, 1, 2)", 3)]
    [InlineData("pow(2, 8)", 256)]
    [InlineData("log(1000)", 3)]
    [InlineData("ln(e)", 1)]
    [InlineData("exp(0)", 1)]
    [InlineData("sin(0)", 0)]
    [InlineData("cos(0)", 1)]
    [InlineData("SQRT(9) + Max(1,2)", 5)]
    [InlineData("2 * pi", 6.283185307179586)]
    [InlineData("sqrt(3^2 + 4^2)", 5)]
    public void ItEvaluatesFunctionsAndConstants(string expression, double expected) => Assert.Equal(expected, ExpressionEvaluator.Evaluate(expression), 10);

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("1 +")]
    [InlineData("(1 + 2")]
    [InlineData("1 + 2)")]
    [InlineData("1 2")]
    [InlineData("abc")]
    [InlineData("foo(1)")]
    [InlineData("sqrt()")]
    [InlineData("sqrt(1, 2)")]
    [InlineData("min(1)")]
    [InlineData("pow(2)")]
    [InlineData("1 / 0")]
    [InlineData("5 % 0")]
    [InlineData("sqrt(-1)")]
    [InlineData("ln(0)")]
    [InlineData("log(-5)")]
    [InlineData("10 ^ 1000")]
    [InlineData("1..2")]
    [InlineData("2 $ 3")]
    public void BadExpressionsAreRejected(string expression) => Assert.Throws<FormatException>(() => ExpressionEvaluator.Evaluate(expression));

    [Fact]
    public void DeepNestingIsRejectedRatherThanOverflowingTheStack() =>
        Assert.Throws<FormatException>(() => ExpressionEvaluator.Evaluate(new string('(', 5000) + "1" + new string(')', 5000)));

    [Fact]
    public void LongChainsAreFine() => Assert.Equal(1000, ExpressionEvaluator.Evaluate(string.Join('+', Enumerable.Repeat("1", 1000))));

    [Fact]
    public void ErrorsSayWhere() => Assert.Contains("position 5", Assert.Throws<FormatException>(() => ExpressionEvaluator.Evaluate("1 + $")).Message);

    [Fact]
    public void NullIsRejected() => Assert.Throws<ArgumentNullException>(() => ExpressionEvaluator.Evaluate(null!));

    [Fact]
    public void VariablesAreSubstitutedAndTakePrecedenceOverConstants()
    {
        var variables = new Dictionary<string, double> { ["x"] = 3, ["e"] = 10 };

        Assert.Equal(11, ExpressionEvaluator.Evaluate("x^2 + 2", variables));
        Assert.Equal(10, ExpressionEvaluator.Evaluate("e", variables));
        Assert.Equal(Math.PI, ExpressionEvaluator.Evaluate("pi", variables));
    }

    [Fact]
    public void AnUnsuppliedVariableIsStillAnUnknownName() =>
        Assert.Throws<FormatException>(() => ExpressionEvaluator.Evaluate("x + 1", new Dictionary<string, double> { ["y"] = 1 }));
}
