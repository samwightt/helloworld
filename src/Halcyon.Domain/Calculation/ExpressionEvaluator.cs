using System.Globalization;

namespace Halcyon.Domain.Calculation;

/// <summary>
/// Evaluates arithmetic expressions such as <c>2 * (3 + 4) ^ 2 / sqrt(16)</c> with a small recursive-descent parser.
/// Operators, loosest first: <c>+ -</c>, <c>* / %</c>, unary <c>- +</c>, then <c>^</c> (right-associative, so <c>2^3^2</c> is 512, and
/// binding tighter than unary minus, so <c>-2^2</c> is -4). Numbers may use a decimal point and an exponent (<c>1.5e3</c>).
/// Constants: <c>pi</c>, <c>e</c>. Functions: <c>sqrt abs sign floor ceil round exp ln log sin cos tan min max pow</c>
/// (<c>min</c> and <c>max</c> take two or more arguments; trigonometry is in radians; <c>log</c> is base 10).
/// </summary>
internal sealed class ExpressionEvaluator
{
    private const int MaxDepth = 100;

    private readonly string _text;
    private readonly IReadOnlyDictionary<string, double>? _variables;
    private int _position;
    private int _depth;

    private ExpressionEvaluator(string text, IReadOnlyDictionary<string, double>? variables)
    {
        _text = text;
        _variables = variables;
    }

    /// <summary>Evaluates <paramref name="expression" />.</summary>
    /// <param name="expression">The expression to evaluate.</param>
    /// <returns>Its value; always finite.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="expression" /> is <see langword="null" />.</exception>
    /// <exception cref="FormatException">The expression is empty or malformed, nests deeper than 100 levels, divides by zero, or has a result that is not a finite number; the message says where.</exception>
    public static double Evaluate(string expression) => Evaluate(expression, null);

    /// <summary>Evaluates <paramref name="expression" /> with some named variables (such as <c>x</c>) in scope.</summary>
    /// <param name="expression">The expression to evaluate.</param>
    /// <param name="variables">The variables' values, keyed by lower-case letter-only names; they take precedence over the constants <c>pi</c> and <c>e</c>. May be <see langword="null" />.</param>
    /// <returns>Its value; always finite.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="expression" /> is <see langword="null" />.</exception>
    /// <exception cref="FormatException">The expression is empty or malformed, nests deeper than 100 levels, divides by zero, or has a result that is not a finite number; the message says where.</exception>
    public static double Evaluate(string expression, IReadOnlyDictionary<string, double>? variables)
    {
        ArgumentNullException.ThrowIfNull(expression);
        var evaluator = new ExpressionEvaluator(expression, variables);
        var value = evaluator.Sum();
        evaluator.SkipSpaces();
        if (evaluator._position < expression.Length)
        {
            throw evaluator.Fail($"unexpected '{expression[evaluator._position]}'");
        }

        return Finite(value, "the result");
    }

    private double Sum()
    {
        var value = Product();
        while (true)
        {
            SkipSpaces();
            if (Accept('+'))
            {
                value += Product();
            }
            else if (Accept('-'))
            {
                value -= Product();
            }
            else
            {
                return value;
            }
        }
    }

    private double Product()
    {
        var value = Unary();
        while (true)
        {
            SkipSpaces();
            if (Accept('*'))
            {
                value *= Unary();
            }
            else if (Accept('/'))
            {
                var divisor = Unary();
                value = divisor == 0 ? throw Fail("division by zero") : value / divisor;
            }
            else if (Accept('%'))
            {
                var divisor = Unary();
                value = divisor == 0 ? throw Fail("division by zero") : value % divisor;
            }
            else
            {
                return value;
            }
        }
    }

    private double Unary()
    {
        Enter();
        SkipSpaces();
        double value;
        if (Accept('-'))
        {
            value = -Unary();
        }
        else if (Accept('+'))
        {
            value = Unary();
        }
        else
        {
            value = Power();
        }

        _depth--;
        return value;
    }

    private double Power()
    {
        var value = Primary();
        SkipSpaces();
        return Accept('^') ? Finite(Math.Pow(value, Unary()), "a power") : value;
    }

    private double Primary()
    {
        SkipSpaces();
        if (Accept('('))
        {
            Enter();
            var inner = Sum();
            _depth--;
            Expect(')');
            return inner;
        }

        if (_position < _text.Length && (char.IsAsciiDigit(_text[_position]) || _text[_position] == '.'))
        {
            return Number();
        }

        if (_position < _text.Length && char.IsAsciiLetter(_text[_position]))
        {
            return Name();
        }

        throw Fail(_position >= _text.Length ? "the expression ends too soon" : $"unexpected '{_text[_position]}'");
    }

    private double Number()
    {
        var start = _position;
        while (_position < _text.Length && (char.IsAsciiDigit(_text[_position]) || _text[_position] == '.'))
        {
            _position++;
        }

        if (_position < _text.Length && _text[_position] is 'e' or 'E' && ExponentFollows())
        {
            _position++;
            if (_position < _text.Length && _text[_position] is '+' or '-')
            {
                _position++;
            }

            while (_position < _text.Length && char.IsAsciiDigit(_text[_position]))
            {
                _position++;
            }
        }

        var token = _text[start.._position];
        return double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) && double.IsFinite(number)
            ? number
            : throw Fail($"'{token}' is not a number");
    }

    private bool ExponentFollows()
    {
        var next = _position + 1;
        if (next < _text.Length && _text[next] is '+' or '-')
        {
            next++;
        }

        return next < _text.Length && char.IsAsciiDigit(_text[next]);
    }

    private double Name()
    {
        var start = _position;
        while (_position < _text.Length && char.IsAsciiLetter(_text[_position]))
        {
            _position++;
        }

        var name = _text[start.._position].ToLowerInvariant();
        SkipSpaces();
        if (!Accept('('))
        {
            if (_variables is not null && _variables.TryGetValue(name, out var variable))
            {
                return variable;
            }

            return name switch
            {
                "pi" => Math.PI,
                "e" => Math.E,
                _ => throw Fail($"unknown name '{name}'"),
            };
        }

        Enter();
        var arguments = new List<double> { Sum() };
        SkipSpaces();
        while (Accept(','))
        {
            arguments.Add(Sum());
            SkipSpaces();
        }

        _depth--;
        Expect(')');
        return Finite(Call(name, arguments), $"{name}()");
    }

    private double Call(string name, List<double> arguments)
    {
        var (least, most) = name switch
        {
            "min" or "max" => (2, int.MaxValue),
            "pow" => (2, 2),
            "sqrt" or "abs" or "sign" or "floor" or "ceil" or "round" or "exp" or "ln" or "log" or "sin" or "cos" or "tan" => (1, 1),
            _ => throw Fail($"unknown function '{name}'"),
        };
        if (arguments.Count < least || arguments.Count > most)
        {
            throw Fail($"{name}() takes {(most == int.MaxValue ? $"{least} or more" : least.ToString(CultureInfo.InvariantCulture))} argument(s), not {arguments.Count}");
        }

        var x = arguments[0];
        return name switch
        {
            "sqrt" => x < 0 ? throw Fail("sqrt() of a negative number") : Math.Sqrt(x),
            "abs" => Math.Abs(x),
            "sign" => Math.Sign(x),
            "floor" => Math.Floor(x),
            "ceil" => Math.Ceiling(x),
            "round" => Math.Round(x, MidpointRounding.AwayFromZero),
            "exp" => Math.Exp(x),
            "ln" => x <= 0 ? throw Fail("ln() needs a positive number") : Math.Log(x),
            "log" => x <= 0 ? throw Fail("log() needs a positive number") : Math.Log10(x),
            "sin" => Math.Sin(x),
            "cos" => Math.Cos(x),
            "tan" => Math.Tan(x),
            "pow" => Math.Pow(x, arguments[1]),
            "min" => arguments.Min(),
            _ => arguments.Max(),
        };
    }

    private static double Finite(double value, string what) =>
        double.IsFinite(value) ? value : throw new FormatException($"{what} is not a finite number.");

    private void Enter()
    {
        if (++_depth > MaxDepth)
        {
            throw Fail("it is nested too deeply");
        }
    }

    private void Expect(char character)
    {
        SkipSpaces();
        if (!Accept(character))
        {
            throw Fail($"expected '{character}'");
        }
    }

    private bool Accept(char character)
    {
        if (_position < _text.Length && _text[_position] == character)
        {
            _position++;
            return true;
        }

        return false;
    }

    private void SkipSpaces()
    {
        while (_position < _text.Length && char.IsWhiteSpace(_text[_position]))
        {
            _position++;
        }
    }

    private FormatException Fail(string problem) => new($"{problem} (at position {_position + 1}).");
}
