using System.Globalization;

namespace Halcyon.Domain.Calculation;

/// <summary>One principal component: a direction in the data and how much of its variance lies along it.</summary>
/// <param name="Variance">The variance along the direction (an eigenvalue of the covariance or correlation matrix).</param>
/// <param name="Share">The fraction of the total variance, from 0 to 1.</param>
/// <param name="Loadings">The weight of each column in the direction; a unit vector whose largest weight is positive.</param>
internal sealed record PrincipalComponent(double Variance, double Share, IReadOnlyList<double> Loadings);

/// <summary>Principal component analysis of a table of numbers: the directions along which the rows vary most, found by diagonalising the covariance (or correlation) matrix with the Jacobi eigenvalue method.</summary>
internal sealed class PrincipalComponents
{
    /// <summary>The most columns.</summary>
    public const int MostColumns = 20;

    /// <summary>The most rows.</summary>
    public const int MostRows = 20_000;

    private readonly double[][] centred;

    private PrincipalComponents(IReadOnlyList<string> columns, IReadOnlyList<PrincipalComponent> components, double[][] centred)
    {
        Columns = columns;
        Components = components;
        this.centred = centred;
    }

    /// <summary>Gets the column names (the header, or <c>c1</c>, <c>c2</c>, ... when there is none).</summary>
    public IReadOnlyList<string> Columns { get; }

    /// <summary>Gets the components, the one with the most variance first.</summary>
    public IReadOnlyList<PrincipalComponent> Components { get; }

    /// <summary>Reads and analyses a table.</summary>
    /// <param name="text">One row per line, numbers separated by spaces, tabs, commas or semicolons; an optional first line of names; blank lines and <c>#</c> comments are skipped.</param>
    /// <param name="standardise"><see langword="true" /> to scale every column to unit variance first (analysing the correlation matrix), so units do not matter.</param>
    /// <returns>The analysis.</returns>
    /// <exception cref="FormatException">The table is ragged or non-numeric, has fewer than two rows or columns, or is too large.</exception>
    public static PrincipalComponents Analyse(string text, bool standardise)
    {
        ArgumentNullException.ThrowIfNull(text);
        var (names, rows) = Read(text);
        var n = rows.Count;
        var d = rows[0].Length;
        var means = Enumerable.Range(0, d).Select(j => rows.Average(row => row[j])).ToArray();
        var scales = Enumerable.Range(0, d).Select(j => standardise ? Math.Sqrt(rows.Sum(row => Math.Pow(row[j] - means[j], 2)) / (n - 1)) : 1.0).ToArray();
        var centred = rows.Select(row => row.Select((value, j) => scales[j] == 0 ? 0 : (value - means[j]) / scales[j]).ToArray()).ToArray();
        var covariance = new double[d, d];
        for (var a = 0; a < d; a++)
        {
            for (var b = a; b < d; b++)
            {
                var sum = centred.Sum(row => row[a] * row[b]) / (n - 1);
                covariance[a, b] = covariance[b, a] = sum;
            }
        }

        var (values, vectors) = Jacobi(covariance, d);
        var total = values.Sum();
        var order = Enumerable.Range(0, d).OrderByDescending(i => values[i]).ToList();
        var components = order.Select(i =>
        {
            var loadings = Enumerable.Range(0, d).Select(j => vectors[j, i]).ToArray();
            var sign = loadings[Array.IndexOf(loadings.Select(Math.Abs).ToArray(), loadings.Select(Math.Abs).Max())] < 0 ? -1 : 1;
            return new PrincipalComponent(Math.Max(0, values[i]), total <= 0 ? 0 : Math.Max(0, values[i]) / total, [.. loadings.Select(value => (value * sign) + 0.0)]);
        }).ToList();
        return new PrincipalComponents(names, components, centred);
    }

    /// <summary>Projects every row onto the first components.</summary>
    /// <param name="count">How many components to project onto, from 1 to the number of columns.</param>
    /// <returns>One array of scores per row.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count" /> is out of range.</exception>
    public IReadOnlyList<double[]> Scores(int count)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(count, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(count, Components.Count);
        return [.. centred.Select(row => Enumerable.Range(0, count).Select(k => row.Select((value, j) => value * Components[k].Loadings[j]).Sum()).ToArray())];
    }

    private static (IReadOnlyList<string> Names, List<double[]> Rows) Read(string text)
    {
        var rows = new List<double[]>();
        string[]? names = null;
        var number = 0;
        foreach (var raw in text.Split('\n'))
        {
            number++;
            var words = raw.Split('#')[0].Split([' ', '\t', ',', ';', '\r'], StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
            {
                continue;
            }

            var numbers = words.Select(word => double.TryParse(word, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) && double.IsFinite(value) ? value : (double?)null).ToArray();
            if (numbers.All(value => value is not null))
            {
                rows.Add([.. numbers.Select(value => value!.Value)]);
            }
            else if (rows.Count == 0 && names is null)
            {
                names = words;
            }
            else
            {
                throw new FormatException($"Line {number}: expected only numbers.");
            }

            if (rows.Count > MostRows)
            {
                throw new FormatException($"At most {MostRows} rows are accepted.");
            }
        }

        if (rows.Count < 2)
        {
            throw new FormatException("Give at least two rows of numbers.");
        }

        var width = rows[0].Length;
        if (width < 2 || width > MostColumns)
        {
            throw new FormatException($"Rows need 2 to {MostColumns} columns.");
        }

        if (rows.Any(row => row.Length != width) || (names is not null && names.Length != width))
        {
            throw new FormatException("Every row (and the header) must have the same number of columns.");
        }

        return (names ?? [.. Enumerable.Range(1, width).Select(i => $"c{i}")], rows);
    }

    private static (double[] Values, double[,] Vectors) Jacobi(double[,] input, int n)
    {
        var a = (double[,])input.Clone();
        var v = new double[n, n];
        for (var i = 0; i < n; i++)
        {
            v[i, i] = 1;
        }

        for (var sweep = 0; sweep < 100; sweep++)
        {
            var off = 0.0;
            for (var p = 0; p < n; p++)
            {
                for (var q = p + 1; q < n; q++)
                {
                    off += a[p, q] * a[p, q];
                }
            }

            if (off < 1e-24)
            {
                break;
            }

            for (var p = 0; p < n; p++)
            {
                for (var q = p + 1; q < n; q++)
                {
                    if (Math.Abs(a[p, q]) < 1e-300)
                    {
                        continue;
                    }

                    var theta = (a[q, q] - a[p, p]) / (2 * a[p, q]);
                    var t = Math.Sign(theta == 0 ? 1 : theta) / (Math.Abs(theta) + Math.Sqrt((theta * theta) + 1));
                    var c = 1 / Math.Sqrt((t * t) + 1);
                    var s = t * c;
                    for (var k = 0; k < n; k++)
                    {
                        var (akp, akq) = (a[k, p], a[k, q]);
                        a[k, p] = (c * akp) - (s * akq);
                        a[k, q] = (s * akp) + (c * akq);
                    }

                    for (var k = 0; k < n; k++)
                    {
                        var (apk, aqk) = (a[p, k], a[q, k]);
                        a[p, k] = (c * apk) - (s * aqk);
                        a[q, k] = (s * apk) + (c * aqk);
                    }

                    for (var k = 0; k < n; k++)
                    {
                        var (vkp, vkq) = (v[k, p], v[k, q]);
                        v[k, p] = (c * vkp) - (s * vkq);
                        v[k, q] = (s * vkp) + (c * vkq);
                    }
                }
            }
        }

        return ([.. Enumerable.Range(0, n).Select(i => a[i, i])], v);
    }
}
