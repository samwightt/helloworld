using System.Globalization;

namespace Halcyon.Domain.Calculation;

/// <summary>How a constraint compares its left side with its right.</summary>
internal enum ConstraintSense
{
    /// <summary>The left side is at most the right.</summary>
    AtMost,

    /// <summary>The left side is at least the right.</summary>
    AtLeast,

    /// <summary>The two sides are equal.</summary>
    Equal,
}

/// <summary>One linear constraint: a weighted sum of the variables compared with a number.</summary>
/// <param name="Coefficients">The weight of each variable.</param>
/// <param name="Sense">The comparison.</param>
/// <param name="Limit">The right-hand side.</param>
internal sealed record LinearConstraint(IReadOnlyList<double> Coefficients, ConstraintSense Sense, double Limit);

/// <summary>What solving a linear program found.</summary>
internal enum LinearOutcome
{
    /// <summary>A best answer exists.</summary>
    Optimal,

    /// <summary>No values satisfy every constraint.</summary>
    Infeasible,

    /// <summary>The objective can be improved without limit.</summary>
    Unbounded,
}

/// <summary>The result of solving a linear program.</summary>
/// <param name="Outcome">Whether it was solved.</param>
/// <param name="Objective">The best objective value (meaningful only when optimal).</param>
/// <param name="Values">The value of each variable at the optimum (empty unless optimal).</param>
internal sealed record LinearSolution(LinearOutcome Outcome, double Objective, IReadOnlyList<double> Values);

/// <summary>A linear program: maximise or minimise a weighted sum of non-negative variables subject to linear constraints, solved by the two-phase simplex method with Bland's rule (which cannot cycle).</summary>
internal sealed class LinearProgram
{
    /// <summary>The most variables.</summary>
    public const int MostVariables = 60;

    /// <summary>The most constraints.</summary>
    public const int MostConstraints = 200;

    private const double Tolerance = 1e-9;

    /// <summary>Initialises a program.</summary>
    /// <param name="maximize">Whether to maximise the objective rather than minimise it.</param>
    /// <param name="objective">The objective's weight on each variable.</param>
    /// <param name="constraints">The constraints; every variable is also required to be at least zero.</param>
    /// <exception cref="ArgumentException">The sizes are out of range or a constraint has the wrong number of coefficients.</exception>
    public LinearProgram(bool maximize, IReadOnlyList<double> objective, IReadOnlyList<LinearConstraint> constraints)
    {
        if (objective.Count is 0 or > MostVariables || constraints.Count > MostConstraints)
        {
            throw new ArgumentException($"Use 1 to {MostVariables} variables and at most {MostConstraints} constraints.");
        }

        if (constraints.Any(c => c.Coefficients.Count != objective.Count))
        {
            throw new ArgumentException($"Every constraint needs {objective.Count} coefficients, one per variable.");
        }

        Maximize = maximize;
        Objective = objective;
        Constraints = constraints;
    }

    /// <summary>Gets whether the objective is maximised.</summary>
    public bool Maximize { get; }

    /// <summary>Gets the objective's weights.</summary>
    public IReadOnlyList<double> Objective { get; }

    /// <summary>Gets the constraints.</summary>
    public IReadOnlyList<LinearConstraint> Constraints { get; }

    /// <summary>Reads a program: the first line is <c>max</c> or <c>min</c> followed by the objective's weights; every later line is the weights of a constraint, then <c>&lt;=</c>, <c>&gt;=</c> or <c>=</c>, then its limit. Blank lines and <c>#</c> comments are skipped.</summary>
    /// <param name="text">The text to read.</param>
    /// <returns>The program.</returns>
    /// <exception cref="FormatException">A line is malformed.</exception>
    /// <exception cref="ArgumentException">The program's size is out of range.</exception>
    public static LinearProgram Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var lines = text.Split('\n').Select((raw, i) => (Number: i + 1, Words: raw.Split('#')[0].Split([' ', '\t', ',', '\r'], StringSplitOptions.RemoveEmptyEntries))).Where(l => l.Words.Length > 0).ToList();
        if (lines.Count == 0 || lines[0].Words[0] is not ("max" or "min"))
        {
            throw new FormatException("The first line must be 'max' or 'min' followed by the objective's weights.");
        }

        var objective = lines[0].Words.Skip(1).Select(w => Number(w, lines[0].Number)).ToList();
        var constraints = new List<LinearConstraint>();
        foreach (var (number, words) in lines.Skip(1))
        {
            var at = Array.FindIndex(words, w => w is "<=" or ">=" or "=");
            if (at < 0 || at != words.Length - 2)
            {
                throw new FormatException($"Line {number}: expected weights, then <=, >= or =, then a limit.");
            }

            var sense = words[at] switch
            {
                "<=" => ConstraintSense.AtMost,
                ">=" => ConstraintSense.AtLeast,
                _ => ConstraintSense.Equal,
            };
            constraints.Add(new LinearConstraint([.. words.Take(at).Select(w => Number(w, number))], sense, Number(words[^1], number)));
        }

        return new LinearProgram(lines[0].Words[0] == "max", objective, constraints);
    }

    /// <summary>Solves the program.</summary>
    /// <returns>The solution, or why there is none.</returns>
    public LinearSolution Solve()
    {
        var n = Objective.Count;
        var m = Constraints.Count;
        var rows = Constraints.Select(c => c.Limit < 0 ? Flip(c) : c).ToList();
        var slackCount = rows.Count(c => c.Sense != ConstraintSense.Equal);
        var artificialCount = rows.Count(c => c.Sense != ConstraintSense.AtMost);
        var columns = n + slackCount + artificialCount;
        var tableau = new double[m + 1, columns + 1];
        var basis = new int[m];
        var slack = n;
        var artificial = n + slackCount;
        for (var i = 0; i < m; i++)
        {
            for (var j = 0; j < n; j++)
            {
                tableau[i, j] = rows[i].Coefficients[j];
            }

            tableau[i, columns] = rows[i].Limit;
            if (rows[i].Sense == ConstraintSense.AtMost)
            {
                tableau[i, slack] = 1;
                basis[i] = slack++;
            }
            else
            {
                if (rows[i].Sense == ConstraintSense.AtLeast)
                {
                    tableau[i, slack++] = -1;
                }

                tableau[i, artificial] = 1;
                basis[i] = artificial++;
            }
        }

        var firstArtificial = n + slackCount;
        if (artificialCount > 0)
        {
            var phaseOne = Enumerable.Range(0, columns).Select(j => j >= firstArtificial ? 1.0 : 0.0).ToArray();
            Price(tableau, basis, phaseOne);
            Iterate(tableau, basis, columns, columns);
            if (-tableau[m, columns] > 1e-7)
            {
                return new LinearSolution(LinearOutcome.Infeasible, 0, []);
            }

            DriveOutArtificials(tableau, basis, firstArtificial);
        }

        var cost = new double[columns];
        for (var j = 0; j < n; j++)
        {
            cost[j] = Maximize ? -Objective[j] : Objective[j];
        }

        Price(tableau, basis, cost);
        if (!Iterate(tableau, basis, columns, firstArtificial))
        {
            return new LinearSolution(LinearOutcome.Unbounded, 0, []);
        }

        var values = new double[n];
        for (var i = 0; i < m; i++)
        {
            if (basis[i] < n)
            {
                values[basis[i]] = tableau[i, columns];
            }
        }

        var objective = values.Select((v, j) => v * Objective[j]).Sum();
        return new LinearSolution(LinearOutcome.Optimal, objective, values);
    }

    private static LinearConstraint Flip(LinearConstraint c) => new(
        [.. c.Coefficients.Select(x => -x)],
        c.Sense switch
        {
            ConstraintSense.AtMost => ConstraintSense.AtLeast,
            ConstraintSense.AtLeast => ConstraintSense.AtMost,
            _ => ConstraintSense.Equal,
        },
        -c.Limit);

    private static double Number(string word, int line) =>
        double.TryParse(word, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) && double.IsFinite(value)
            ? value
            : throw new FormatException($"Line {line}: '{word}' is not a number.");

    /// <summary>Fills the bottom row with the reduced costs of <paramref name="cost" /> for the current basis.</summary>
    private static void Price(double[,] t, int[] basis, double[] cost)
    {
        var m = basis.Length;
        var columns = t.GetLength(1) - 1;
        for (var j = 0; j <= columns; j++)
        {
            t[m, j] = j < columns ? cost[j] : 0;
        }

        for (var i = 0; i < m; i++)
        {
            var weight = cost[basis[i]];
            if (weight == 0)
            {
                continue;
            }

            for (var j = 0; j <= columns; j++)
            {
                t[m, j] -= weight * t[i, j];
            }
        }
    }

    /// <summary>Pivots until no column below <paramref name="allowed" /> can improve the objective; returns false if the objective is unbounded.</summary>
    private static bool Iterate(double[,] t, int[] basis, int columns, int allowed)
    {
        var m = basis.Length;
        while (true)
        {
            var enter = -1;
            for (var j = 0; j < allowed; j++)
            {
                if (t[m, j] < -Tolerance)
                {
                    enter = j;
                    break;
                }
            }

            if (enter < 0)
            {
                return true;
            }

            var leave = -1;
            var best = double.PositiveInfinity;
            for (var i = 0; i < m; i++)
            {
                if (t[i, enter] > Tolerance)
                {
                    var ratio = t[i, columns] / t[i, enter];
                    if (ratio < best - Tolerance || (Math.Abs(ratio - best) <= Tolerance && leave >= 0 && basis[i] < basis[leave]))
                    {
                        best = ratio;
                        leave = i;
                    }
                }
            }

            if (leave < 0)
            {
                return false;
            }

            Pivot(t, basis, leave, enter);
        }
    }

    private static void Pivot(double[,] t, int[] basis, int row, int column)
    {
        var columns = t.GetLength(1);
        var pivot = t[row, column];
        for (var j = 0; j < columns; j++)
        {
            t[row, j] /= pivot;
        }

        for (var i = 0; i < t.GetLength(0); i++)
        {
            if (i == row || t[i, column] == 0)
            {
                continue;
            }

            var factor = t[i, column];
            for (var j = 0; j < columns; j++)
            {
                t[i, j] -= factor * t[row, j];
            }
        }

        basis[row] = column;
    }

    private static void DriveOutArtificials(double[,] t, int[] basis, int firstArtificial)
    {
        for (var i = 0; i < basis.Length; i++)
        {
            if (basis[i] < firstArtificial)
            {
                continue;
            }

            for (var j = 0; j < firstArtificial; j++)
            {
                if (Math.Abs(t[i, j]) > Tolerance)
                {
                    Pivot(t, basis, i, j);
                    break;
                }
            }
        }
    }
}
