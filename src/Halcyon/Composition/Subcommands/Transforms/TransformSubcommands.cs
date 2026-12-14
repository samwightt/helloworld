using Halcyon.Composition.Subcommands.Transforms.Layout;
using Halcyon.Composition.Subcommands.Transforms.Analysis;
using Halcyon.Composition.Subcommands.Transforms.Encoding;
using Halcyon.Composition.Subcommands.Transforms.Editing;

namespace Halcyon.Composition.Subcommands.Transforms;

/// <summary>The subcommands that read text and rewrite, analyse, or lay it out, in the order the help lists them.</summary>
internal static class TransformSubcommands
{
    /// <summary>Every subcommand in this group.</summary>
    public static IReadOnlyList<ISubcommand> All { get; } =
    [
        new CipherSubcommand(),
        new CryptogramSubcommand(),
        new BarcodeSubcommand(),
        new BarcodeReadSubcommand(),
        new CrackSubcommand(),
        new HuffmanSubcommand(),
        new StatsSubcommand(),
        new TableSubcommand(),
        new LinesSubcommand(),
        new DiffSubcommand(),
        new TemplateSubcommand(),
        new ChartSubcommand(),
        new ReplaceSubcommand(),
        new TreeSubcommand(),
        new JsonSubcommand(),
        new ColumnsSubcommand(),
        new ScrambleSubcommand(),
        new WrapSubcommand(),
        new CodecSubcommand(),
        new FrameSubcommand(),
        new SpiralSubcommand(),
        new RotateSubcommand(),
        new TypoSubcommand(),
        new RleSubcommand(),
        new BwtSubcommand(),
        new MtfSubcommand(),
        new LzwSubcommand(),
        new HammingSubcommand(),
        new GrepSubcommand(),
        new InspectSubcommand(),
        new HashSubcommand(),
        new CrcSubcommand(),
        new BloomSubcommand(),
        new TrieSubcommand(),
        new SoundexSubcommand(),
        new TfidfSubcommand(),
        new FitSubcommand(),
        new SpectrumSubcommand(),
        new FilterSubcommand(),
        new EntropySubcommand(),
        new AutocorrelateSubcommand(),
        new FreqSubcommand(),
        new PaintSubcommand(),
        new AnagramSubcommand(),
        new HaikuSubcommand(),
        new PassphraseSubcommand(),
        new DigestSubcommand(),
        new BracketSubcommand(),
        new RoundRobinSubcommand(),
        new MarkdownSubcommand(),
        new FuzzySubcommand(),
        new KwicSubcommand(),
        new CompareSubcommand(),
        new LcsSubcommand(),
        new ReadabilitySubcommand(),
        new PalindromeSubcommand(),
        new AlignSubcommand(),
        new SpellSubcommand(),
        new LadderSubcommand(),
        new GraphSubcommand(),
        new MatrixSubcommand(),
        new ElectSubcommand(),
        new BoggleSubcommand(),
        new WordleSubcommand(),
    ];
}
