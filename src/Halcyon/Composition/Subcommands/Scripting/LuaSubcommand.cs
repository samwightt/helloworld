using Halcyon.Application.ExitCodes;
using Halcyon.Scripting.Lua;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>
/// <c>halcyon lua</c>: runs a Lua script that generates text. The script prints with <c>print</c> and calls the generators through the
/// <c>halcyon</c> table (see <see cref="LuaApi"/>); it runs in a sandbox with no file or operating-system access.
/// </summary>
internal sealed class LuaSubcommand : ISubcommand
{
    private const string Eval = "-e";

    /// <inheritdoc />
    public string Name => "lua";

    /// <inheritdoc />
    public string Summary => "Run a Lua script that generates text, with halcyon.lorem_*, halcyon.markov, halcyon.pattern, halcyon.banner, halcyon.cipher, halcyon.madlib, halcyon.words, halcyon.sentences, halcyon.table, halcyon.maze, halcyon.wordsearch, halcyon.diff, halcyon.dice, halcyon.calendar, halcyon.tree, halcyon.json, halcyon.replace, halcyon.grammar, halcyon.lsystem, halcyon.terrain, halcyon.automaton, halcyon.wrap, halcyon.frame, halcyon.rotate, halcyon.spiral, halcyon.codec, halcyon.rle, halcyon.bwt, halcyon.mtf, halcyon.lzw, halcyon.hamming, halcyon.scramble, halcyon.typo, halcyon.paint, halcyon.grep, halcyon.hash, halcyon.crc, halcyon.soundex, halcyon.soundex_groups, halcyon.trie, halcyon.bloom, halcyon.freq, halcyon.entropy, halcyon.cluster, halcyon.id3, halcyon.id3_predict, halcyon.id3_accuracy, halcyon.separate, halcyon.separate_accuracy, halcyon.separate_side, halcyon.viterbi, halcyon.viterbi_probability, halcyon.viterbi_likelihood, halcyon.pca, halcyon.pca_share, halcyon.classify, halcyon.classify_probability, halcyon.classify_accuracy, halcyon.match, halcyon.match_stable, halcyon.density, halcyon.density_noise, halcyon.knn, halcyon.knn_accuracy, halcyon.cluster_sizes, halcyon.cluster_elbow, halcyon.entropy_report, halcyon.inspect, halcyon.anagram, halcyon.calc, halcyon.plot, halcyon.roots, halcyon.integral, halcyon.derivative, halcyon.extremum, halcyon.fit, halcyon.scatter, halcyon.abtest_p, halcyon.abtest_lift, halcyon.abtest_chance, halcyon.sampsize, halcyon.normal_quantile, halcyon.normal_cdf, halcyon.changepoints, halcyon.survival_median, halcyon.anova_p, halcyon.correlate, halcyon.interpolate, halcyon.histogram, halcyon.forecast, halcyon.outliers, halcyon.chisq_p, halcyon.chisq_v, halcyon.chisq_cdf, halcyon.regress, halcyon.regress_predict, halcyon.kde, halcyon.kde_bandwidth, halcyon.ttest, halcyon.ranktest, halcyon.permtest, halcyon.multitest, halcyon.normtest, halcyon.power, halcyon.kruskal, halcyon.pairwise, halcyon.qq, halcyon.qq_straightness, halcyon.boxcox, halcyon.boxcox_lambda, halcyon.percentile, halcyon.percentile_rank, halcyon.trend, halcyon.bayes, halcyon.lp, halcyon.lp_value, halcyon.truth, halcyon.signal, halcyon.spectrum, halcyon.filter, halcyon.autocorrelate, halcyon.equivalent, halcyon.ode, halcyon.lorenz, halcyon.logistic, halcyon.logistic_period, halcyon.epidemic, halcyon.orbit, halcyon.flock, halcyon.pendulum, halcyon.pendulum_divergence, halcyon.ising, halcyon.ising_magnetisation, halcyon.schelling, halcyon.schelling_segregation, halcyon.percolate, halcyon.percolate_chance, halcyon.walk, halcyon.walk_spread, halcyon.heat, halcyon.heat_peak, halcyon.heat_total, halcyon.morphogen, halcyon.ant, halcyon.ant_colours, halcyon.kuramoto, halcyon.morphogen_coverage, halcyon.queue_wait, halcyon.queue_utilisation, halcyon.queue_theory, halcyon.newton, halcyon.newton_shares, halcyon.bandit, halcyon.bandit_regret, halcyon.bezier, halcyon.bezier_at, halcyon.sat, halcyon.digest, halcyon.fuzzy, halcyon.simhash, halcyon.simhash_distance, halcyon.ladder, halcyon.markdown, halcyon.cards, halcyon.sandpile, halcyon.nonogram, halcyon.bracket, halcyon.queens, halcyon.lightsout, halcyon.mastermind, halcyon.mastermind_score, halcyon.voronoi, halcyon.dla, halcyon.chaos, halcyon.tfidf, halcyon.turing, halcyon.slide, halcyon.roundrobin, halcyon.graph, halcyon.critical, halcyon.critical_length, halcyon.critical_slack, halcyon.chain, halcyon.chain_walk, halcyon.elect, halcyon.rate, halcyon.rate_odds, halcyon.matrix, halcyon.huffman, halcyon.hanoi, halcyon.knight, halcyon.kwic, halcyon.align, halcyon.factor, halcyon.palindrome, halcyon.odds, halcyon.life_fate, halcyon.sudoku_solve, halcyon.maze_solve, halcyon.nonogram_solve, halcyon.barcode, halcyon.barcode_read, halcyon.base, halcyon.digits, halcyon.digit_find, halcyon.gcd, halcyon.lcm, halcyon.josephus, halcyon.cfrac, halcyon.egyptian, halcyon.aliquot, halcyon.pell, halcyon.partitions, halcyon.partition_count, halcyon.gray, halcyon.zeckendorf, halcyon.stirling, halcyon.bell, halcyon.dyck, halcyon.dyck_at, halcyon.checkdigit, halcyon.check_valid, halcyon.prng, halcyon.permute, halcyon.magic, halcyon.subset, halcyon.lcs, halcyon.assign, halcyon.assign_total, halcyon.knapsack, halcyon.ulam, halcyon.montecarlo, halcyon.is_prime, halcyon.next_prime, halcyon.prev_prime, halcyon.rsa, halcyon.modpow, halcyon.crt, halcyon.hull, halcyon.tsp, halcyon.sorting, halcyon.tictactoe, halcyon.nim, halcyon.coins, halcyon.coin_ways, halcyon.bingo, halcyon.readability, halcyon.minesweeper, halcyon.cryptogram, halcyon.sequence, halcyon.brainfuck, halcyon.crack, halcyon.wordle, halcyon.boggle, halcyon.spell, halcyon.case and halcyon.greeting.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon lua ({Eval} <code> | <file> | -)";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Eval], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        string source;
        string chunk;
        var hasCode = parsed.TryGet(Eval, out var code);
        if (hasCode && parsed.Positionals.Count == 0)
        {
            (source, chunk) = (code, Eval);
        }
        else if (!hasCode && parsed.Positionals.Count == 1)
        {
            chunk = parsed.Positionals[0];
            if (!SubcommandInput.TryRead(Name, io, chunk, out source))
            {
                return ExitCode.Failure;
            }
        }
        else
        {
            return SubcommandCatalog.Refuse(this, io, $"Give either {Eval} <code> or one script file (or - for standard input).");
        }

        try
        {
            LuaEngine.Run(source, chunk, LuaApi.Functions, io.Out);
            return ExitCode.Success;
        }
        catch (LuaException failure)
        {
            io.Error.WriteLine($"halcyon lua: {failure.Message}");
            return ExitCode.Failure;
        }
    }
}
