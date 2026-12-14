using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Similarity;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon simhash</c>: fingerprints each line (document) of a file or standard input and lists the pairs that are near-duplicates.</summary>
internal sealed class SimhashSubcommand : TextInputSubcommand<(int Shingle, int MaxDistance)>
{
    private const string Shingle = "--shingle";
    private const string Within = "--within";
    private const int MostLines = 2000;

    /// <inheritdoc />
    public override string Name => "simhash";

    /// <inheritdoc />
    public override string Summary => "Fingerprint each line with SimHash and list the near-duplicate pairs.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon simhash [<file> | -] [{Shingle} <1-{SimHash.MostShingle}>] [{Within} <0-{SimHash.Bits}>]   (one document per line)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Shingle, Within];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Shingle, int MaxDistance) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Shingle, 1, SimHash.MostShingle, 2, out var shingle, out problem)
            || !parsed.TryGetBoundedNumber(Within, 0, SimHash.Bits, 12, out var within, out problem))
        {
            return false;
        }

        options = (shingle, within);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Shingle, int MaxDistance) options, string text, SubcommandIo io)
    {
        var documents = text.Split('\n').Select(line => line.TrimEnd('\r')).Where(line => line.Trim().Length > 0).ToList();
        if (documents.Count == 0 || documents.Count > MostLines)
        {
            return SubcommandCatalog.Refuse(this, io, $"Give 1 to {MostLines} lines, not {documents.Count}.");
        }

        var prints = documents.Select(document => SimHash.Of(document, options.Shingle)).ToList();
        for (var i = 0; i < documents.Count; i++)
        {
            var preview = documents[i].Length > 50 ? documents[i][..47] + "..." : documents[i];
            io.Out.WriteLine($"{i + 1,3}  {prints[i]:x16}  {preview}");
        }

        var pairs = 0;
        for (var i = 0; i < documents.Count; i++)
        {
            for (var j = i + 1; j < documents.Count; j++)
            {
                var distance = SimHash.Distance(prints[i], prints[j]);
                if (distance <= options.MaxDistance)
                {
                    io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"lines {i + 1} and {j + 1}: {distance} bits apart ({SimHash.Similarity(distance) * 100:0.#}% alike)"));
                    pairs++;
                }
            }
        }

        io.Out.WriteLine(pairs == 0 ? $"no pairs within {options.MaxDistance} bits" : $"{pairs} near-duplicate pair{(pairs == 1 ? string.Empty : "s")}");
        return ExitCode.Success;
    }
}
