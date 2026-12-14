using System.Globalization;

namespace Halcyon.Domain.Analysis.Learning;

/// <summary>The best explanation of a sequence of observations.</summary>
/// <param name="States">The most likely hidden state behind each observation.</param>
/// <param name="LogProbability">The natural log of the probability of that state path together with the observations; negative infinity when impossible.</param>
/// <param name="LogLikelihood">The natural log of the probability of the observations summed over every possible state path; negative infinity when impossible.</param>
internal sealed record HiddenMarkovDecoding(IReadOnlyList<string> States, double LogProbability, double LogLikelihood);

/// <summary>A hidden Markov model written as text: hidden states that change with given chances and emit visible observations with given chances. The Viterbi algorithm finds the most likely hidden path behind observations, and the forward algorithm their total likelihood.</summary>
internal sealed class HiddenMarkovModel
{
    /// <summary>The most states in a model.</summary>
    public const int MostStates = 50;

    /// <summary>The most observations in one sequence.</summary>
    public const int MostObservations = 10_000;

    private readonly List<string> states;
    private readonly double[] start;
    private readonly double[,] transition;
    private readonly Dictionary<string, double>[] emission;

    private HiddenMarkovModel(List<string> states, double[] start, double[,] transition, Dictionary<string, double>[] emission)
    {
        this.states = states;
        this.start = start;
        this.transition = transition;
        this.emission = emission;
    }

    /// <summary>Gets the hidden states in the order they first appear.</summary>
    public IReadOnlyList<string> States => states;

    /// <summary>Reads a model and the observation sequences to decode.</summary>
    /// <param name="text">Lines of <c>start S : p</c>, <c>S1 -&gt; S2 : p</c> and <c>S emits word : p</c> describe the model (probabilities are scaled per group so they need not add up to 1); lines of <c>? word word ...</c> are sequences to decode; blank lines and <c>#</c> comments are skipped.</param>
    /// <returns>The model and its sequences.</returns>
    /// <exception cref="FormatException">A line is unreadable, a probability is bad, a state has nothing to emit or a start chance is missing, or the model is too large.</exception>
    public static (HiddenMarkovModel Model, IReadOnlyList<IReadOnlyList<string>> Sequences) Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var states = new List<string>();
        var starts = new Dictionary<string, double>();
        var moves = new Dictionary<(string, string), double>();
        var emits = new Dictionary<string, Dictionary<string, double>>();
        var sequences = new List<IReadOnlyList<string>>();
        var number = 0;
        foreach (var raw in text.Split('\n'))
        {
            number++;
            var line = raw.Split('#')[0].Trim();
            if (line.Length == 0)
            {
                continue;
            }

            if (line.StartsWith('?'))
            {
                var words = line[1..].Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                sequences.Add(words.Length > MostObservations ? throw new FormatException($"Line {number}: at most {MostObservations} observations.") : words.Length == 0 ? throw new FormatException($"Line {number}: nothing to decode after '?'.") : words);
                continue;
            }

            var colon = line.LastIndexOf(':');
            var head = colon < 0 ? string.Empty : line[..colon].Trim();
            if (colon < 0 || !double.TryParse(line[(colon + 1)..].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var chance) || chance < 0 || !double.IsFinite(chance))
            {
                throw new FormatException($"Line {number}: '{line}' should end with ': <probability>'.");
            }

            var parts = head.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 2 && parts[0] == "start")
            {
                Note(states, parts[1]);
                starts[parts[1]] = chance;
            }
            else if (parts.Length == 3 && parts[1] == "->")
            {
                Note(states, parts[0]);
                Note(states, parts[2]);
                moves[(parts[0], parts[2])] = chance;
            }
            else if (parts.Length == 3 && parts[1] == "emits")
            {
                Note(states, parts[0]);
                if (!emits.TryGetValue(parts[0], out var table))
                {
                    emits[parts[0]] = table = [];
                }

                table[parts[2]] = chance;
            }
            else
            {
                throw new FormatException($"Line {number}: expected 'start S : p', 'S -> T : p', 'S emits word : p' or '? words'.");
            }
        }

        if (states.Count == 0 || states.Count > MostStates)
        {
            throw new FormatException(states.Count == 0 ? "The model has no states." : $"At most {MostStates} states are allowed.");
        }

        foreach (var state in states.Where(state => !emits.ContainsKey(state) || emits[state].Values.Sum() <= 0))
        {
            throw new FormatException($"State '{state}' emits nothing; add a line such as '{state} emits word : 0.5'.");
        }

        if (starts.Values.Sum() <= 0)
        {
            throw new FormatException("Give at least one start chance, such as 'start S : 1'.");
        }

        var n = states.Count;
        var startVector = states.Select(state => starts.GetValueOrDefault(state)).ToArray();
        var startTotal = startVector.Sum();
        var matrix = new double[n, n];
        for (var i = 0; i < n; i++)
        {
            var total = states.Sum(to => moves.GetValueOrDefault((states[i], to)));
            for (var j = 0; j < n; j++)
            {
                matrix[i, j] = total <= 0 ? (i == j ? 1 : 0) : moves.GetValueOrDefault((states[i], states[j])) / total;
            }
        }

        var emission = states.Select(state => emits[state].ToDictionary(pair => pair.Key, pair => pair.Value / emits[state].Values.Sum())).ToArray();
        return (new HiddenMarkovModel(states, [.. startVector.Select(value => value / startTotal)], matrix, emission), sequences);
    }

    /// <summary>Explains a sequence of observations, working in log space so long sequences do not underflow.</summary>
    /// <param name="observations">The observed words, at least one.</param>
    /// <returns>The most likely hidden path, its log probability and the log likelihood of the observations.</returns>
    /// <exception cref="ArgumentException">There are no observations.</exception>
    public HiddenMarkovDecoding Decode(IReadOnlyList<string> observations)
    {
        ArgumentNullException.ThrowIfNull(observations);
        if (observations.Count == 0)
        {
            throw new ArgumentException("There is nothing to decode.", nameof(observations));
        }

        var n = states.Count;
        var best = Enumerable.Range(0, n).Select(s => Math.Log(start[s]) + Math.Log(Emit(s, observations[0]))).ToArray();
        var forward = (double[])best.Clone();
        var from = new int[observations.Count, n];
        for (var t = 1; t < observations.Count; t++)
        {
            var nextBest = new double[n];
            var nextForward = new double[n];
            for (var s = 0; s < n; s++)
            {
                var (arg, peak) = (0, double.NegativeInfinity);
                for (var p = 0; p < n; p++)
                {
                    var value = best[p] + Math.Log(transition[p, s]);
                    if (value > peak)
                    {
                        (arg, peak) = (p, value);
                    }
                }

                var emit = Math.Log(Emit(s, observations[t]));
                from[t, s] = arg;
                nextBest[s] = peak + emit;
                nextForward[s] = LogSum(Enumerable.Range(0, n).Select(p => forward[p] + Math.Log(transition[p, s]))) + emit;
            }

            best = nextBest;
            forward = nextForward;
        }

        var last = Array.IndexOf(best, best.Max());
        var path = new int[observations.Count];
        path[^1] = last;
        for (var t = observations.Count - 1; t > 0; t--)
        {
            path[t - 1] = from[t, path[t]];
        }

        return new HiddenMarkovDecoding([.. path.Select(index => states[index])], best[last], LogSum(forward));
    }

    private static double LogSum(IEnumerable<double> logs)
    {
        var values = logs.ToArray();
        var top = values.Max();
        return double.IsNegativeInfinity(top) ? top : top + Math.Log(values.Sum(value => Math.Exp(value - top)));
    }

    private static void Note(List<string> states, string state)
    {
        if (!states.Contains(state))
        {
            states.Add(state);
        }
    }

    private double Emit(int state, string word) => emission[state].GetValueOrDefault(word);
}
