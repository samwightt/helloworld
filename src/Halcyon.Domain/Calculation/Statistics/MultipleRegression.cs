namespace Halcyon.Domain.Calculation.Statistics;

/// <summary>One fitted coefficient of a regression.</summary>
/// <param name="Name">The term's name: <c>intercept</c> or <c>x1</c>, <c>x2</c>, ...</param>
/// <param name="Value">The estimated coefficient.</param>
/// <param name="StandardError">How much the estimate would vary between samples.</param>
/// <param name="T">The t statistic (the value over its standard error).</param>
/// <param name="PValue">The two-sided p-value for the coefficient being zero.</param>
internal sealed record RegressionTerm(string Name, double Value, double StandardError, double T, double PValue);

/// <summary>Ordinary least squares with any number of predictors: the plane (or hyperplane) that fits the response best, with the significance of each coefficient and of the fit as a whole.</summary>
internal sealed class MultipleRegression
{
    /// <summary>The most predictors.</summary>
    public const int MostPredictors = 20;

    /// <summary>The most observations.</summary>
    public const int MostObservations = 20_000;

    private readonly double[] coefficients;

    private MultipleRegression(IReadOnlyList<RegressionTerm> terms, double rSquared, double adjusted, double f, (int, int) degrees, double fp, double residualError)
    {
        Terms = terms;
        coefficients = [.. terms.Select(t => t.Value)];
        RSquared = rSquared;
        AdjustedRSquared = adjusted;
        F = f;
        FDegrees = degrees;
        FPValue = fp;
        ResidualStandardError = residualError;
    }

    /// <summary>Gets the intercept first, then one term per predictor.</summary>
    public IReadOnlyList<RegressionTerm> Terms { get; }

    /// <summary>Gets the share of the response's variance the predictors explain, from 0 to 1.</summary>
    public double RSquared { get; }

    /// <summary>Gets R² penalised for the number of predictors.</summary>
    public double AdjustedRSquared { get; }

    /// <summary>Gets the F statistic of the whole fit against the intercept-only model.</summary>
    public double F { get; }

    /// <summary>Gets the numerator and denominator degrees of freedom of <see cref="F" />.</summary>
    public (int Model, int Residual) FDegrees { get; }

    /// <summary>Gets the p-value of <see cref="F" />.</summary>
    public double FPValue { get; }

    /// <summary>Gets the typical size of a residual: the square root of the residual variance (0 for a perfect fit).</summary>
    public double ResidualStandardError { get; }

    /// <summary>Reads observations, one per line: the response first, then the predictors. Spaces, tabs and commas separate values; blank lines and <c>#</c> comments are skipped.</summary>
    /// <param name="text">The text to read.</param>
    /// <returns>The rows.</returns>
    /// <exception cref="FormatException">The table is malformed.</exception>
    public static IReadOnlyList<IReadOnlyList<double>> Parse(string text) => NumberTable.Parse(text, MostObservations);

    /// <summary>Fits a model.</summary>
    /// <param name="rows">Each row is the response followed by the predictors (1 to <see cref="MostPredictors" />); there must be more rows than coefficients.</param>
    /// <returns>The fitted model.</returns>
    /// <exception cref="ArgumentException">The data is too small or ragged, or the predictors are perfectly collinear.</exception>
    public static MultipleRegression Fit(IReadOnlyList<IReadOnlyList<double>> rows)
    {
        if (rows.Count == 0 || rows.Any(r => r.Count != rows[0].Count) || rows[0].Count < 2 || rows[0].Count - 1 > MostPredictors)
        {
            throw new ArgumentException($"Give rows of a response and 1 to {MostPredictors} predictors.");
        }

        var predictors = rows[0].Count - 1;
        var width = predictors + 1;
        var n = rows.Count;
        var residualDf = n - width;
        if (residualDf < 1)
        {
            throw new ArgumentException($"Give more than {width} rows to fit {width} coefficients.");
        }

        var xtx = new double[width, width];
        var xty = new double[width];
        foreach (var row in rows)
        {
            for (var i = 0; i < width; i++)
            {
                var xi = i == 0 ? 1 : row[i];
                xty[i] += xi * row[0];
                for (var j = 0; j < width; j++)
                {
                    xtx[i, j] += xi * (j == 0 ? 1 : row[j]);
                }
            }
        }

        var inverse = Invert(xtx, width);
        var beta = new double[width];
        for (var i = 0; i < width; i++)
        {
            for (var j = 0; j < width; j++)
            {
                beta[i] += inverse[i, j] * xty[j];
            }
        }

        var mean = rows.Average(r => r[0]);
        double sse = 0, sst = 0;
        foreach (var row in rows)
        {
            var fitted = beta[0] + Enumerable.Range(1, predictors).Sum(k => beta[k] * row[k]);
            sse += (row[0] - fitted) * (row[0] - fitted);
            sst += (row[0] - mean) * (row[0] - mean);
        }

        var variance = sse / residualDf;
        var terms = Enumerable.Range(0, width).Select(i =>
        {
            var se = Math.Sqrt(Math.Max(0, variance * inverse[i, i]));
            var t = se == 0 ? (beta[i] == 0 ? 0 : Math.Sign(beta[i]) * double.PositiveInfinity) : beta[i] / se;
            var p = double.IsInfinity(t) ? 0 : TestDistributions.StudentTwoSided(t, residualDf);
            return new RegressionTerm(i == 0 ? "intercept" : $"x{i}", beta[i], se, t, p);
        }).ToList();
        var r2 = sst == 0 ? 0 : 1 - (sse / sst);
        var adjusted = sst == 0 ? 0 : 1 - ((1 - r2) * (n - 1) / residualDf);
        var f = sse <= 1e-12 * Math.Max(sst, 1) ? double.PositiveInfinity : (r2 / predictors) / ((1 - r2) / residualDf);
        var fp = double.IsInfinity(f) ? 0 : TestDistributions.FUpperTail(Math.Max(f, 0), predictors, residualDf);
        return new MultipleRegression(terms, r2, adjusted, f, (predictors, residualDf), fp, Math.Sqrt(variance));
    }

    /// <summary>Predicts the response for new predictor values.</summary>
    /// <param name="predictors">One value per predictor.</param>
    /// <returns>The fitted response.</returns>
    /// <exception cref="ArgumentException">The wrong number of values was given.</exception>
    public double Predict(IReadOnlyList<double> predictors)
    {
        if (predictors.Count != coefficients.Length - 1)
        {
            throw new ArgumentException($"Give {coefficients.Length - 1} predictor values, not {predictors.Count}.");
        }

        return coefficients[0] + predictors.Select((x, i) => x * coefficients[i + 1]).Sum();
    }

    private static double[,] Invert(double[,] matrix, int size)
    {
        var work = new double[size, 2 * size];
        for (var i = 0; i < size; i++)
        {
            for (var j = 0; j < size; j++)
            {
                work[i, j] = matrix[i, j];
            }

            work[i, size + i] = 1;
        }

        for (var column = 0; column < size; column++)
        {
            var pivot = column;
            for (var row = column + 1; row < size; row++)
            {
                if (Math.Abs(work[row, column]) > Math.Abs(work[pivot, column]))
                {
                    pivot = row;
                }
            }

            var scale = Math.Max(1, Math.Abs(matrix[column, column]));
            if (Math.Abs(work[pivot, column]) < 1e-10 * scale)
            {
                throw new ArgumentException("The predictors are collinear (one is a combination of the others), so no unique fit exists.");
            }

            for (var j = 0; j < 2 * size; j++)
            {
                (work[column, j], work[pivot, j]) = (work[pivot, j], work[column, j]);
            }

            var divisor = work[column, column];
            for (var j = 0; j < 2 * size; j++)
            {
                work[column, j] /= divisor;
            }

            for (var row = 0; row < size; row++)
            {
                if (row == column)
                {
                    continue;
                }

                var factor = work[row, column];
                for (var j = 0; j < 2 * size; j++)
                {
                    work[row, j] -= factor * work[column, j];
                }
            }
        }

        var inverse = new double[size, size];
        for (var i = 0; i < size; i++)
        {
            for (var j = 0; j < size; j++)
            {
                inverse[i, j] = work[i, size + j];
            }
        }

        return inverse;
    }
}
