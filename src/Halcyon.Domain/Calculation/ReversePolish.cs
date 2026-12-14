using System.Globalization;
using System.Text.RegularExpressions;

namespace Halcyon.Domain.Calculation;

/// <summary>One step of evaluating a reverse Polish expression.</summary>
/// <param name="Token">The token just processed.</param>
/// <param name="Stack">The stack after it, bottom first.</param>
internal sealed record RpnStep(string Token, IReadOnlyList<double> Stack);

/// <summary>Reverse Polish (postfix) notation: converting ordinary expressions to it by the shunting-yard algorithm, and evaluating it step by step. Operators are <c>+ - * / % ^</c> and the unary <c>neg</c>.</summary>
internal static class ReversePolish
{
    private static readonly Regex Tokens = new(@"\s*(?:(?<number>\d+(?:\.\d+)?)|(?<op>[-+*/%^()]))", RegexOptions.Compiled);

    /// <summary>Converts an expression such as <c>3 + 4 * 2</c> to postfix.</summary>
    /// <param name="expression">Numbers, <c>+ - * / % ^</c> (with <c>^</c> right-associative and binding tighter than a unary minus), a unary minus and parentheses.</param>
    /// <returns>The postfix tokens: <c>3 4 2 * +</c> as a list; a unary minus is written <c>neg</c>.</returns>
    /// <exception cref="FormatException">The expression is empty, has an unexpected character, or has unbalanced parentheses or a missing operand.</exception>
    public static IReadOnlyList<string> ToPostfix(string expression)
    {
        var output = new List<string>();
        var operators = new Stack<string>();
        var position = 0;
        var expectOperand = true;
        while (position < expression.Length && !string.IsNullOrWhiteSpace(expression[position..]))
        {
            var match = Tokens.Match(expression, position);
            if (!match.Success || match.Index != position)
            {
                throw new FormatException($"Unexpected '{expression[position..].TrimStart()[0]}' in the expression.");
            }

            position += match.Length;
            if (match.Groups["number"].Success)
            {
                ExpectOperand(expectOperand, match.Groups["number"].Value);
                output.Add(match.Groups["number"].Value);
                expectOperand = false;
                continue;
            }

            var symbol = match.Groups["op"].Value;
            if (symbol == "(")
            {
                ExpectOperand(expectOperand, symbol);
                operators.Push(symbol);
            }
            else if (symbol == ")")
            {
                if (expectOperand)
                {
                    throw new FormatException("A closing parenthesis needs an expression before it.");
                }

                PopUntilOpening(operators, output);
            }
            else if (expectOperand)
            {
                if (symbol is not ("-" or "+"))
                {
                    throw new FormatException($"'{symbol}' needs a number before it.");
                }

                if (symbol == "-")
                {
                    operators.Push("neg");
                }
            }
            else
            {
                while (operators.Count > 0 && operators.Peek() != "(" && (Precedence(operators.Peek()) > Precedence(symbol) || (Precedence(operators.Peek()) == Precedence(symbol) && symbol != "^")))
                {
                    output.Add(operators.Pop());
                }

                operators.Push(symbol);
                expectOperand = true;
            }
        }

        if (expectOperand)
        {
            throw new FormatException(output.Count == 0 && operators.Count == 0 ? "The expression is empty." : "The expression ends where an operand is needed.");
        }

        while (operators.Count > 0)
        {
            output.Add(operators.Peek() == "(" ? throw new FormatException("A parenthesis is never closed.") : operators.Pop());
        }

        return output;
    }

    /// <summary>Evaluates postfix tokens, recording the stack after each.</summary>
    /// <param name="tokens">Numbers and the operators <c>+ - * / % ^ neg</c>.</param>
    /// <returns>The steps, whose last stack holds the single result.</returns>
    /// <exception cref="FormatException">A token is not understood, an operator lacks operands, the expression leaves other than one value, or a division by zero happens.</exception>
    public static IReadOnlyList<RpnStep> Evaluate(IReadOnlyList<string> tokens)
    {
        var stack = new List<double>();
        var steps = new List<RpnStep>();
        foreach (var token in tokens)
        {
            if (double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) && !token.StartsWith('+'))
            {
                stack.Add(number);
            }
            else if (token == "neg")
            {
                Need(stack, 1, token);
                stack[^1] = -stack[^1];
            }
            else if (token is "+" or "-" or "*" or "/" or "%" or "^")
            {
                Need(stack, 2, token);
                var (left, right) = (stack[^2], stack[^1]);
                stack.RemoveRange(stack.Count - 2, 2);
                stack.Add(Apply(token, left, right));
            }
            else
            {
                throw new FormatException($"'{token}' is not a number or an operator.");
            }

            steps.Add(new RpnStep(token, stack.ToArray()));
        }

        return stack.Count == 1 ? steps : throw new FormatException(stack.Count == 0 ? "There is nothing to evaluate." : $"{stack.Count} values are left on the stack; an operator is missing.");
    }

    private static int Precedence(string symbol) => symbol switch { "+" or "-" => 1, "*" or "/" or "%" => 2, "neg" => 3, _ => 4 };

    private static void ExpectOperand(bool expected, string found)
    {
        if (!expected)
        {
            throw new FormatException($"'{found}' follows an operand where an operator is needed.");
        }
    }

    private static void PopUntilOpening(Stack<string> operators, List<string> output)
    {
        while (operators.Count > 0 && operators.Peek() != "(")
        {
            output.Add(operators.Pop());
        }

        if (operators.Count == 0)
        {
            throw new FormatException("A closing parenthesis has no opening one.");
        }

        operators.Pop();
    }

    private static void Need(List<double> stack, int count, string token)
    {
        if (stack.Count < count)
        {
            throw new FormatException($"'{token}' needs {count} value{(count == 1 ? string.Empty : "s")} but the stack has {stack.Count}.");
        }
    }

    private static double Apply(string token, double left, double right)
    {
        var result = token switch
        {
            "+" => left + right,
            "-" => left - right,
            "*" => left * right,
            "/" => right == 0 ? throw new FormatException("Division by zero.") : left / right,
            "%" => right == 0 ? throw new FormatException("Division by zero.") : left % right,
            _ => Math.Pow(left, right),
        };
        return double.IsFinite(result) ? result : throw new FormatException("The result is not a finite number.");
    }
}
