using System.Numerics;

namespace Halcyon.Domain.Calculation.Combinatorics;

/// <summary>A propositional formula in conjunctive normal form (an AND of clauses, each an OR of literals), solved by DPLL search with unit propagation.</summary>
internal sealed class CnfFormula
{
    /// <summary>The most distinct variables a formula may have.</summary>
    public const int MostVariables = 200;

    private readonly int[][] clauses;

    private CnfFormula(IReadOnlyList<string> variables, int[][] clauses)
    {
        Variables = variables;
        this.clauses = clauses;
    }

    /// <summary>Gets the variable names, in order of first appearance.</summary>
    public IReadOnlyList<string> Variables { get; }

    /// <summary>Gets how many clauses the formula has.</summary>
    public int ClauseCount => clauses.Length;

    /// <summary>Reads a formula.</summary>
    /// <param name="text">One clause per line: literals separated by spaces, commas or <c>|</c>, a leading <c>-</c>, <c>!</c> or <c>~</c> negating one; <c>#</c> starts a comment.</param>
    /// <returns>The formula.</returns>
    /// <exception cref="FormatException">There are no clauses, a literal has no name, or there are too many variables.</exception>
    public static CnfFormula Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var names = new List<string>();
        var parsed = new List<int[]>();
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.Split('#')[0];
            var words = line.Split([' ', '\t', '\r', ',', '|'], StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
            {
                continue;
            }

            parsed.Add([.. words.Select(word =>
            {
                var negative = word[0] is '-' or '!' or '~';
                var name = negative ? word[1..] : word;
                if (name.Length == 0 || name[0] is '-' or '!' or '~')
                {
                    throw new FormatException($"'{word}' is not a literal.");
                }

                var index = names.IndexOf(name) + 1;
                if (index == 0)
                {
                    names.Add(name);
                    index = names.Count;
                    if (index > MostVariables)
                    {
                        throw new FormatException($"A formula may have at most {MostVariables} variables.");
                    }
                }

                return negative ? -index : index;
            })]);
        }

        if (parsed.Count == 0)
        {
            throw new FormatException("There are no clauses.");
        }

        return new CnfFormula(names, [.. parsed]);
    }

    /// <summary>Finds one satisfying assignment.</summary>
    /// <returns>The value of each variable (unconstrained ones are <see langword="false" />), or <see langword="null" /> when the formula is unsatisfiable.</returns>
    public bool[]? Solve() => Cubes().Select(cube => Complete(cube, 0)).FirstOrDefault();

    /// <summary>Lists satisfying assignments.</summary>
    /// <param name="limit">The most to list.</param>
    /// <returns>Distinct complete assignments.</returns>
    public IReadOnlyList<bool[]> Enumerate(int limit)
    {
        var models = new List<bool[]>();
        foreach (var cube in Cubes())
        {
            var free = Enumerable.Range(1, Variables.Count).Where(variable => cube[variable] == 0).ToList();
            for (var mask = 0L; mask < 1L << Math.Min(free.Count, 40) && models.Count < limit; mask++)
            {
                models.Add(Complete(cube, mask));
            }

            if (models.Count >= limit)
            {
                break;
            }
        }

        return models;
    }

    /// <summary>Counts every satisfying assignment.</summary>
    /// <returns>The number of models.</returns>
    public BigInteger CountModels() =>
        Cubes().Aggregate(BigInteger.Zero, (total, cube) => total + (BigInteger.One << Enumerable.Range(1, Variables.Count).Count(variable => cube[variable] == 0)));

    /// <summary>Writes an assignment in the input's notation.</summary>
    /// <param name="model">The values.</param>
    /// <returns>The variables, those that are false prefixed with <c>-</c>.</returns>
    public string Format(bool[] model) => string.Join(' ', Variables.Select((name, index) => model[index] ? name : "-" + name));

    private IEnumerable<int[]> Cubes()
    {
        var assignment = new int[Variables.Count + 1];
        var remaining = clauses.ToList();
        return Search(remaining, assignment);
    }

    private IEnumerable<int[]> Search(List<int[]> pending, int[] assignment)
    {
        if (!Propagate(ref pending, assignment, null))
        {
            yield break;
        }

        if (pending.Count == 0)
        {
            yield return assignment;
            yield break;
        }

        var literal = pending.MinBy(clause => clause.Length)![0];
        foreach (var choice in new[] { literal, -literal })
        {
            var copy = (int[])assignment.Clone();
            var next = pending.ToList();
            if (Propagate(ref next, copy, choice))
            {
                foreach (var cube in Search(next, copy))
                {
                    yield return cube;
                }
            }
        }
    }

    private static bool Propagate(ref List<int[]> pending, int[] assignment, int? first)
    {
        var queue = new Queue<int>();
        if (first is { } start)
        {
            queue.Enqueue(start);
        }

        foreach (var unit in pending.Where(clause => clause.Length == 1))
        {
            queue.Enqueue(unit[0]);
        }

        while (queue.Count > 0)
        {
            var literal = queue.Dequeue();
            var variable = Math.Abs(literal);
            var value = literal > 0 ? 1 : -1;
            if (assignment[variable] == value)
            {
                continue;
            }

            if (assignment[variable] == -value)
            {
                return false;
            }

            assignment[variable] = value;
            var next = new List<int[]>();
            foreach (var clause in pending)
            {
                if (clause.Contains(literal))
                {
                    continue;
                }

                var reduced = clause.Where(other => other != -literal).ToArray();
                if (reduced.Length == 0)
                {
                    return false;
                }

                if (reduced.Length == 1)
                {
                    queue.Enqueue(reduced[0]);
                }

                next.Add(reduced);
            }

            pending = next;
        }

        return true;
    }

    private bool[] Complete(int[] cube, long freeBits)
    {
        var model = new bool[Variables.Count];
        var bit = 0;
        for (var variable = 1; variable <= Variables.Count; variable++)
        {
            model[variable - 1] = cube[variable] switch
            {
                1 => true,
                -1 => false,
                _ => (freeBits >> bit++ & 1) == 1,
            };
        }

        return model;
    }
}
