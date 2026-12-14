using Halcyon.Domain.Calculation;

namespace Halcyon.Tests.Domain.Calculation;

public class ReversePolishTests
{
    [Theory]
    [InlineData("3 + 4", "3 4 +")]
    [InlineData("3 + 4 * 2", "3 4 2 * +")]
    [InlineData("(3 + 4) * 2", "3 4 + 2 *")]
    [InlineData("8 - 3 - 2", "8 3 - 2 -")]
    [InlineData("2 ^ 3 ^ 2", "2 3 2 ^ ^")]
    [InlineData("-2 ^ 2", "2 2 ^ neg")]
    [InlineData("2 * -3", "2 3 neg *")]
    [InlineData("2 ^ -3", "2 3 neg ^")]
    [InlineData("--4", "4 neg neg")]
    [InlineData("1.5 * (2 + 3.25) % 4", "1.5 2 3.25 + * 4 %")]
    [InlineData("+7", "7")]
    [InlineData("((5))", "5")]
    public void ExpressionsBecomePostfix(string expression, string expected) =>
        Assert.Equal(expected, string.Join(' ', ReversePolish.ToPostfix(expression)));

    [Theory]
    [InlineData("3 + 4 * 2", 11)]
    [InlineData("(3 + 4) * 2", 14)]
    [InlineData("8 - 3 - 2", 3)]
    [InlineData("2 ^ 3 ^ 2", 512)]
    [InlineData("-2 ^ 2", -4)]
    [InlineData("2 * -3", -6)]
    [InlineData("10 / 4", 2.5)]
    [InlineData("10 % 4", 2)]
    [InlineData("2 ^ -1", 0.5)]
    public void PostfixAgreesWithTheOrdinaryEvaluator(string expression, double expected)
    {
        var steps = ReversePolish.Evaluate(ReversePolish.ToPostfix(expression));

        Assert.Equal(expected, steps[^1].Stack[0], 9);
        Assert.Equal(ExpressionEvaluator.Evaluate(expression), steps[^1].Stack[0], 9);
    }

    [Fact]
    public void EachStepRecordsTheStack()
    {
        var steps = ReversePolish.Evaluate(["3", "4", "+", "2", "*"]);

        Assert.Equal(["3", "4", "+", "2", "*"], steps.Select(step => step.Token));
        Assert.Equal([[3.0], [3.0, 4.0], [7.0], [7.0, 2.0], [14.0]], steps.Select(step => step.Stack.ToArray()));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("3 +")]
    [InlineData("* 3")]
    [InlineData("3 4")]
    [InlineData("(3 + 4")]
    [InlineData("3 + 4)")]
    [InlineData("()")]
    [InlineData("3 $ 4")]
    [InlineData("3 (4)")]
    public void BadExpressionsAreRejected(string expression) => Assert.Throws<FormatException>(() => ReversePolish.ToPostfix(expression));

    [Theory]
    [InlineData("+")]
    [InlineData("3 +")]
    [InlineData("3 4")]
    [InlineData("3 x +")]
    [InlineData("1 0 /")]
    [InlineData("1 0 %")]
    [InlineData("neg")]
    public void BadPostfixIsRejected(string postfix) =>
        Assert.Throws<FormatException>(() => ReversePolish.Evaluate(postfix.Split(' ')));

    [Fact]
    public void NothingToEvaluateIsRejected() => Assert.Throws<FormatException>(() => ReversePolish.Evaluate([]));
}
