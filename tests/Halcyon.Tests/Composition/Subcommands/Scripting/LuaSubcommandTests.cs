using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Scripting;
using Halcyon.Composition.Subcommands;
using Halcyon.Domain.Generation.Prose;

namespace Halcyon.Tests.Composition.Subcommands.Scripting;

public class LuaSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(string[] args, string input = "", Dictionary<string, string>? files = null) =>
        SubcommandTestHost.Run(new LuaSubcommand(), args, input, files);

    [Theory]
    [InlineData("print(halcyon.frame('hi', 'ascii', 0))", "+--+\n|hi|\n+--+\n")]
    [InlineData("print(halcyon.frame('hi', 'ascii', 0, 'T'))", "+- T -+\n|hi   |\n+-----+\n")]
    [InlineData("print(halcyon.rotate('ab\\ncd'))", "ca\ndb\n")]
    [InlineData("print(halcyon.rotate('ab\\ncd', 2))", "dc\nba\n")]
    [InlineData("print(halcyon.rotate('ab', 0, true))", "ba\n")]
    [InlineData("print(halcyon.spiral('123456789'))", "123\n894\n765\n")]
    [InlineData("print(halcyon.spiral('123456789', true))", "187\n296\n345\n")]
    [InlineData("print(halcyon.codec('hex', 'hi'))", "6869\n")]
    [InlineData("print(halcyon.codec('hex', '6869', true))", "hi\n")]
    [InlineData("print(halcyon.codec(nil, 'hi'))", "aGk=\n")]
    [InlineData("print(halcyon.rle('aaabcc'))", "3ab2c\n")]
    [InlineData("print(halcyon.rle('3ab2c', true))", "aaabcc\n")]
    [InlineData("print(halcyon.typo('hello world', 0))", "hello world\n")]
    [InlineData("print(#halcyon.scramble('reading', 'letters', 3))", "7\n")]
    [InlineData("print(halcyon.grep('apple\\nbanana\\ncherry', 'an'))", "banana\n")]
    [InlineData("print(halcyon.grep('apple\\nbanana\\ncherry', 'an', true))", "apple\ncherry\n")]
    [InlineData("print(halcyon.grep('a\\nb\\nc\\nd\\ne', 'a|e', false, 1))", "a\nb\n--\nd\ne\n")]
    [InlineData("print(halcyon.hash('abc'))", "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad\n")]
    [InlineData("print(halcyon.hash('abc', 'md5'))", "900150983cd24fb0d6963f7d28e17f72\n")]
    [InlineData("print(halcyon.freq('b a b c b a', 'words', 2))", "b 3\na 2\n")]
    [InlineData("print(halcyon.freq('A a', 'letters', 5, true))", "a 2\n")]
    [InlineData("print(halcyon.entropy('abbaabba'))", "1\n")]
    [InlineData("print(halcyon.entropy('abababab', 'characters', 1))", "0\n")]
    [InlineData("print(string.format('%.4f', halcyon.entropy('aaab')))", "0.8113\n")]
    [InlineData("print(halcyon.entropy_report('abababab', 'letters', 1))", "8 symbols, 2 different; at most 1 bits each\norder 0: 1 bits per symbol (0% below the maximum)\norder 1: 0 bits per symbol (100% below the maximum)\n")]
    [InlineData("print(halcyon.anagram('listen silent cat'))", "listen silent\n")]
    [InlineData("print(halcyon.anagram('listen silent cat act', 'tinsel'))", "listen\nsilent\n")]
    [InlineData("print(halcyon.paint('', 'fire'))", "\n")]
    [InlineData("print(halcyon.calc('2 * (3 + 4)'))", "14\n")]
    [InlineData("print(halcyon.calc('sqrt(16)') + 1)", "5\n")]
    [InlineData("print(halcyon.digest('Cats chase mice. Mice fear cats and cats love mice hunts. The sky was blue.', 1))", "Cats chase mice.\n")]
    [InlineData("print(halcyon.fuzzy('kitten\\nsitting\\nzebra', 'kiten', 1))", "kitten\n")]
    [InlineData("print(halcyon.fuzzy('CAT\\ndog', 'cat', 0, true))", "CAT\n")]
    [InlineData("print(halcyon.ladder('cot cog', 'cat', 'cog'))", "cat -> cot -> cog\n")]
    [InlineData("print(halcyon.markdown('# Hi'))", "<h1>Hi</h1>\n")]
    [InlineData("print(halcyon.markdown('# Hi', 'text'))", "Hi\n==\n")]
    [InlineData("print(halcyon.cards(1, 5, 3, true) == halcyon.cards(1, 5, 3, true))", "true\n")]
    [InlineData("print(#halcyon.cards(2, 3, 1, true))", "17\n")]
    [InlineData("print(halcyon.sandpile(3, 4))", " .\n. .\n .\n")]
    [InlineData("print(select(2, halcyon.nonogram(4, 3, 1):gsub('\\n', '\\n')))", "5\n")]
    [InlineData("print(halcyon.bracket('A\\nB'))", "A ──┐\n    ├───\nB ──┘\n")]
    [InlineData("print(halcyon.sequence('primes', 5))", "2\n3\n5\n7\n11\n")]
    [InlineData("print(halcyon.queens(4))", ". Q . .\n. . . Q\nQ . . .\n. . Q .\n")]
    [InlineData("print(halcyon.lightsout('.#./###/.#.'))", ".#.\n#X#\n.#.\n")]
    [InlineData("print(halcyon.lightsout('#.../..../..../....'))", "nil\n")]
    [InlineData("print(halcyon.slide('1 2 3/4 5 6/0 7 8'))", "RR\n")]
    [InlineData("print(halcyon.fit('0 1\\n1 3\\n2 5\\n3 7'))", "y = 2x + 1\nR² = 1, rmse = 0, 4 points\n")]
    [InlineData("print(halcyon.fit('0 1\\n1 0\\n2 3\\n3 10\\n4 21', 2, 4):match('^[^\\n]+'))", "y = 2x^2 - 3x + 1\n")]
    [InlineData("print(select(2, halcyon.scatter('1 1\\n2 2\\n3 3', 1, 20, 10):gsub('\\n', '')))", "10\n")]
    [InlineData("print(halcyon.scatter('1 1\\n2 2', nil, 10, 10):match('o data[^\\n]*$'))", "o data)\n")]
    [InlineData("print(halcyon.roots('x^2 - 4'))", "-2\n2\n")]
    [InlineData("print(halcyon.filter('1 2 3 4', 'cumulative-sum'))", "1\n3\n6\n10\n")]
    [InlineData("print(halcyon.filter('1 2 30 4 5 6', 'moving-median', 3):gsub('\\n', ' '))", "1 1.5 2 4 5 5\t5\n")]
    [InlineData("print(halcyon.autocorrelate(halcyon.signal('0.05', 200)))", "20\n")]
    [InlineData("print(halcyon.autocorrelate(halcyon.signal('0.05', 200, 1, 2, 'sine', 0, 0.3)))", "20\n")]
    [InlineData("print(halcyon.autocorrelate('1 2 3 4 5 6 7 8 9 10'))", "nil\n")]
    [InlineData("print(halcyon.signal('1', 4, 4, 0, 'square'))", "1\n1\n-1\n-1\n")]
    [InlineData("print(halcyon.spectrum(halcyon.signal('5:3 12:1.5', 64, 64), 64, 2, 'rectangular'))", "64 samples at 64 Hz, resolution 1 Hz\n5 Hz  amplitude 3  phase -1.57\n12 Hz  amplitude 1.5  phase -1.57\n")]
    [InlineData("print(string.format('%.6f', halcyon.ode('y', 1, 1)))", "2.718282\n")]
    [InlineData("print(string.format('%.4f', halcyon.ode('y', 2.718281828, 0, 1, 50)))", "1.0000\n")]
    [InlineData("print(string.format('%.7f', halcyon.ode('y', 1, 1, 0, 10, 'euler')))", "2.5937425\n")]
    [InlineData("print(halcyon.logistic_period(3.2), halcyon.logistic_period(3.9))", "2\t0\n")]
    [InlineData("print(string.format('%.6f', halcyon.heat_total(20, 3, 100, 'insulated', 1)))", "300.000000\n")]
    [InlineData("print(halcyon.heat_total(20, 3, 400, 'cold', 1) < 300)", "true\n")]
    [InlineData("print(halcyon.morphogen_coverage(0.0545, 0.062, 1500, 1) > 0.1)", "true\n")]
    [InlineData("print(halcyon.morphogen_coverage(0.0545, 0.062, 0, 1) < 0.2)", "true\n")]
    [InlineData("print(halcyon.ant_colours('RL', 4, 11, 11))", "117,4\n")]
    [InlineData("print(select(2, string.gsub(halcyon.ant('RL', 10, 9, 5), '@', '')))", "1\n")]
    [InlineData("print(halcyon.kuramoto(8, 1, 30, 100, 1) > 0.9)", "true\n")]
    [InlineData("print(halcyon.kuramoto(0, 1, 10, 500, 1) < 0.3)", "true\n")]
    [InlineData("print(string.format('%.6f', halcyon.queue_theory(0.8)))", "4.000000\n")]
    [InlineData("print(halcyon.queue_theory(2))", "nil\n")]
    [InlineData("print(halcyon.percentile('1 2 3 4 5', 50))", "3\n")]
    [InlineData("print(halcyon.percentile('1 2 3 4 5', 87.5))", "4.5\n")]
    [InlineData("print(halcyon.percentile_rank('1 2 3 4 5', 3))", "50\n")]
    [InlineData("print(halcyon.boxcox('1 4 9', 0.5))", "0 2 4\n")]
    [InlineData("print(math.abs(halcyon.boxcox_lambda('1 2 4 8 16 32 64 128')) < 0.3)", "true\n")]
    [InlineData("print(halcyon.boxcox('1 2 3', 1))", "0 1 2\n")]
    [InlineData("print(string.format('%.4f', halcyon.qq_straightness('-2 -1 -1 0 0 0 0 1 1 2')))", "0.9734\n")]
    [InlineData("print(select(2, halcyon.qq('1 2 3 4 5 6', 30, 12):gsub('o', 'o')) >= 4)", "true\n")]
    [InlineData("print(halcyon.pairwise('1 2 3 2 1.5\\n1.2 2.1 2.9 2.2 1.7\\n9 10 11 10 9.5'):match('^1 2 [^\\n]*'))", "1 2 -0.12 0.789919\n")]
    [InlineData("print(select(2, halcyon.pairwise('1 2 3 2 1.5\\n9 10 11 10 9.5'):gsub('\\n', '\\n')))", "0\n")]
    [InlineData("print(string.format('%.4f', halcyon.kruskal('1 2 3\\n4 5 6\\n7 8 9')))", "0.0273\n")]
    [InlineData("print(string.format('%.1f', halcyon.kruskal('1 2 3\\n4 5 6\\n7 8 9', 'h')))", "7.2\n")]
    [InlineData("print(string.format('%.1f', halcyon.kruskal('1 2 3\\n4 5 6\\n7 8 9', 'epsilon')))", "0.9\n")]
    [InlineData("print(halcyon.power(0.5))", "65\n")]
    [InlineData("print(string.format('%.3f', halcyon.power(0.5, 0.05, 0.8, 64)))", "0.799\n")]
    [InlineData("print(halcyon.power(0.5, 0.05, 0.8, nil, true))", "35\n")]
    [InlineData("print(string.format('%.3f', halcyon.normtest('-3 -2 -1 0 0 1 2 3', 'skewness')))", "0.000\n")]
    [InlineData("print(halcyon.normtest('-2 -1 -1 0 0 0 0 1 1 2') > 0.05)", "true\n")]
    [InlineData("print(halcyon.normtest('1 2 4 8 16 32 64 128 256 512') < 0.05)", "true\n")]
    [InlineData("print(halcyon.multitest('0.01 0.04 0.03 0.005'))", "0.03 0.06 0.06 0.02\n")]
    [InlineData("print(halcyon.multitest('0.01 0.04 0.03 0.005', 'bonferroni'))", "0.04 0.16 0.12 0.02\n")]
    [InlineData("print(halcyon.permtest('1 2 3 4 5\\n6 7 8 9 10', 1000, 1, 'difference'))", "-5\n")]
    [InlineData("print(halcyon.permtest('1 2 3 4 5\\n6 7 8 9 10', 1000, 1) < 0.05)", "true\n")]
    [InlineData("print(halcyon.permtest('1 2 3 9\\n4 5 6 7', 500, 7) == halcyon.permtest('1 2 3 9\\n4 5 6 7', 500, 7))", "true\n")]
    [InlineData("print(string.format('%.3f', halcyon.ranktest('1 2 3 4 5\\n6 7 8 9 10')))", "0.012\n")]
    [InlineData("print(halcyon.ranktest('1 2 3 4 5\\n6 7 8 9 10', 'rank-biserial'))", "-1\n")]
    [InlineData("print(halcyon.ranktest('1 3 5 7 9\\n2 4 6 8 10', 'u'))", "10\n")]
    [InlineData("print(string.format('%.4f', halcyon.ttest('1 2 3 4 5\\n3 4 5 6 7')))", "0.0805\n")]
    [InlineData("print(string.format('%.3f', halcyon.ttest('1 2 3 4 5\\n3 4 5 6 7', 'pooled', 't')))", "-2.000\n")]
    [InlineData("print(string.format('%.3f', halcyon.ttest('1 2 3 4 5', 'one-sample', 'difference', 1)))", "2.000\n")]
    [InlineData("print(string.format('%.4f', halcyon.kde('-1 1', 0, 1)))", "0.2420\n")]
    [InlineData("print(halcyon.kde_bandwidth('1 2 3', 0.5))", "0.5\n")]
    [InlineData("print(string.format('%.4f', halcyon.regress('2 1\\n4 2\\n5 3\\n4 4\\n5 5')))", "0.6000\n")]
    [InlineData("print(halcyon.regress('2 1\\n4 2\\n5 3\\n4 4\\n5 5', 'coefficients'))", "2.2 0.6\n")]
    [InlineData("print(string.format('%.4f', halcyon.regress_predict('2 1\\n4 2\\n5 3\\n4 4\\n5 5', '10')))", "8.2000\n")]
    [InlineData("print(string.format('%.4f', halcyon.chisq_p('20 30\\n30 20')))", "0.0455\n")]
    [InlineData("print(string.format('%.2f', halcyon.chisq_v('20 30\\n30 20')))", "0.20\n")]
    [InlineData("print(string.format('%.3f', halcyon.chisq_cdf(3.841458821, 1)))", "0.950\n")]
    [InlineData("print(halcyon.trend('1 2 3 4 5 6 7 8', 'slope'))", "1\n")]
    [InlineData("print(halcyon.trend('1 2 3 4 5 6 7 8', 'tau'))", "1\n")]
    [InlineData("print(halcyon.trend('1 2 3 4 5 6 7 8') < 0.01)", "true\n")]
    [InlineData("print(string.format('%.4f', halcyon.bayes(0.01, 0.99, 0.95)))", "0.1667\n")]
    [InlineData("print(string.format('%.4f', halcyon.bayes(0.01, 0.99, 0.95, 'positive positive')))", "0.7984\n")]
    [InlineData("print(halcyon.bayes(0.5, 0.9, 0.9, 'positive negative'))", "0.5\n")]
    [InlineData("print(halcyon.lp('max 3 2\\n1 1 <= 4\\n1 3 <= 6'))", "4 0\n")]
    [InlineData("print(halcyon.lp_value('max 3 2\\n1 1 <= 4\\n1 3 <= 6'))", "12\n")]
    [InlineData("print(halcyon.lp('max 1\\n1 <= 2\\n1 >= 5'))", "nil\n")]
    [InlineData("print(halcyon.lp_value('max 1 1\\n1 -1 <= 3'))", "nil\n")]
    [InlineData("print(halcyon.assign('4 1 3\\n2 0 5\\n3 2 2'))", "2 1 3\n")]
    [InlineData("print(halcyon.assign_total('4 1 3\\n2 0 5\\n3 2 2'))", "5\n")]
    [InlineData("print(halcyon.assign_total('4 1 3\\n2 0 5\\n3 2 2', true))", "11\n")]
    [InlineData("print(halcyon.assign('5 9\\n1 9\\n9 2'))", "0 1 2\n")]
    [InlineData("print(halcyon.critical('a 2\\nb 3 : a\\nc 1 : a\\nd 1 : b c'))", "a -> b -> d\n")]
    [InlineData("print(halcyon.critical_length('a 2\\nb 3 : a\\nc 1 : a\\nd 1 : b c'))", "6\n")]
    [InlineData("print(halcyon.critical_slack('a 2\\nb 3 : a\\nc 1 : a\\nd 1 : b c', 'c'))", "2\n")]
    [InlineData("print(halcyon.rate('ann bob'))", "ann 1016\nbob 984\n")]
    [InlineData("print(halcyon.rate_odds(1000, 1000))", "0.5\n")]
    [InlineData("print(halcyon.rate('ann bob\\nbob ann\\nann bob', 'bradleyterry'):match('^ann'))", "ann\n")]
    [InlineData("print(#halcyon.simhash('some words here'))", "16\n")]
    [InlineData("print(halcyon.simhash('Same, words!') == halcyon.simhash('same words'))", "true\n")]
    [InlineData("print(halcyon.simhash_distance('a b c d', 'a b c d'))", "0\n")]
    [InlineData("print(halcyon.simhash_distance('the cat sat on the mat today', 'quarterly revenue grew') > 5)", "true\n")]
    [InlineData("print(halcyon.interpolate('0 0\\n10 100', 2.5, 'linear'))", "25\n")]
    [InlineData("print(halcyon.interpolate('0 1\\n1 3\\n2 5\\n4 9', 2.5))", "6\n")]
    [InlineData("print(halcyon.density('0 0\\n0.5 0\\n0 0.5\\n0.5 0.5\\n10 10\\n10.5 10\\n10 10.5\\n10.5 10.5\\n40 40', 1, 3))", "4,4\n")]
    [InlineData("print(halcyon.density_noise('0 0\\n0.5 0\\n0 0.5\\n0.5 0.5\\n40 40', 1, 3))", "1\n")]
    [InlineData("print(halcyon.knn('0 0 a\\n0 1 a\\n1 0 a\\n9 9 b\\n9 10 b\\n10 9 b', 8, 8))", "b\n")]
    [InlineData("print(halcyon.knn_accuracy('0 0 a\\n0 1 a\\n1 0 a\\n9 9 b\\n9 10 b\\n10 9 b', 1))", "1\n")]
    [InlineData("print(halcyon.histogram('1 1 2 3 3 3', 3))", "2 1 3\n")]
    [InlineData("print(halcyon.forecast('1 3 5 7 9 11 13 15', 2))", "17 19\n")]
    [InlineData("print(halcyon.outliers('10 11 9 10 12 10 11 9 10 50'))", "9\n")]
    [InlineData("print(halcyon.outliers('10 11 9 10 12 10 11 9 10 50', 'mad', 100) == '')", "true\n")]
    [InlineData("print(string.format('%.4f', halcyon.correlate('1 2\\n2 4\\n3 6\\n4 8.5')))", "0.9984\n")]
    [InlineData("print(halcyon.changepoints('1 1.1 0.9 1 1.05 0.95 1 1.1 5 5.1 4.9 5 5.05 4.95 5 5.1'))", "8\n")]
    [InlineData("print(halcyon.changepoints('2 2.1 1.9 2 2.05 1.95 2 2.1') == '')", "true\n")]
    [InlineData("print(halcyon.survival_median('1\\n2\\n3\\n4'))", "2\n")]
    [InlineData("print(halcyon.survival_median('1\\n5 0\\n6 0\\n7 0'))", "nil\n")]
    [InlineData("print(halcyon.anova_p('1 2 3\\n1 2 3') > 0.99)", "true\n")]
    [InlineData("print(halcyon.sampsize(0.1, 0.2) >= 3838 and halcyon.sampsize(0.1, 0.2) <= 3844)", "true\n")]
    [InlineData("print(halcyon.sampsize(0.05, 0.1, 0.05, 0.9))", "41813\n")]
    [InlineData("print(string.format('%.4f', halcyon.normal_quantile(0.975)))", "1.9600\n")]
    [InlineData("print(string.format('%.4f', halcyon.normal_cdf(1.96)))", "0.9750\n")]
    [InlineData("print(string.format('%.4f', halcyon.abtest_p(120, 1000, 150, 1000)))", "0.0496\n")]
    [InlineData("print(string.format('%.2f', halcyon.abtest_lift(120, 1000, 150, 1000)))", "0.25\n")]
    [InlineData("print(halcyon.abtest_chance(100, 1000, 300, 1000, 1) > 0.99)", "true\n")]
    [InlineData("print(halcyon.id3('w,out\\nsun,go\\nsun,go\\nrain,stay\\nrain,stay'))", "w?\n  sun -> go\n  rain -> stay\n")]
    [InlineData("print(halcyon.id3_predict('w,out\\nsun,go\\nsun,go\\nrain,stay\\nrain,stay', 'rain'))", "stay\n")]
    [InlineData("print(halcyon.id3_accuracy('w,out\\nsun,go\\nsun,go\\nrain,stay\\nrain,stay'))", "1\n")]
    [InlineData("print(halcyon.separate_accuracy('1 1 cat\\n1 2 cat\\n2 1 cat\\n6 6 dog\\n6 7 dog\\n7 6 dog'))", "1\n")]
    [InlineData("print(halcyon.separate_side('1 1 cat\\n1 2 cat\\n2 1 cat\\n6 6 dog\\n6 7 dog\\n7 6 dog', 0, 0))", "cat\n")]
    [InlineData("print(halcyon.separate_side('1 1 cat\\n1 2 cat\\n2 1 cat\\n6 6 dog\\n6 7 dog\\n7 6 dog', 9, 9, 'perceptron'))", "dog\n")]
    [InlineData("print(select(2, string.gsub(halcyon.separate('1 1 cat\\n1 2 cat\\n2 1 cat\\n6 6 dog\\n6 7 dog\\n7 6 dog'), '\\n', '')))", "19\n")]
    [InlineData("print(halcyon.viterbi('start R : 0.6\\nstart S : 0.4\\nR -> R : 0.7\\nR -> S : 0.3\\nS -> R : 0.4\\nS -> S : 0.6\\nR emits walk : 0.1\\nR emits shop : 0.4\\nR emits clean : 0.5\\nS emits walk : 0.6\\nS emits shop : 0.3\\nS emits clean : 0.1', 'walk shop clean'))", "S R R\n")]
    [InlineData("print(string.format('%.5f', halcyon.viterbi_probability('start R : 0.6\\nstart S : 0.4\\nR -> R : 0.7\\nR -> S : 0.3\\nS -> R : 0.4\\nS -> S : 0.6\\nR emits walk : 0.1\\nR emits shop : 0.4\\nR emits clean : 0.5\\nS emits walk : 0.6\\nS emits shop : 0.3\\nS emits clean : 0.1', 'walk shop clean')))", "0.01344\n")]
    [InlineData("print(string.format('%.6f', halcyon.viterbi_likelihood('start R : 0.6\\nstart S : 0.4\\nR -> R : 0.7\\nR -> S : 0.3\\nS -> R : 0.4\\nS -> S : 0.6\\nR emits walk : 0.1\\nR emits shop : 0.4\\nR emits clean : 0.5\\nS emits walk : 0.6\\nS emits shop : 0.3\\nS emits clean : 0.1', 'walk shop clean')))", "0.033612\n")]
    [InlineData("print(halcyon.pca('1 2\\n2 4\\n3 6\\n4 8'))", "PC1 100% 0.447 0.894\nPC2 0% 0.894 -0.447\n")]
    [InlineData("print(string.format('%.3f', halcyon.pca_share('1 2\\n2 4\\n3 6\\n4 8')))", "1.000\n")]
    [InlineData("print(string.format('%.3f', halcyon.pca_share('1 2\\n2 4\\n3 6\\n4 8', 2)))", "0.000\n")]
    [InlineData("print(halcyon.chain('s -> s : 0.8\\ns -> r : 0.2\\nr -> s : 0.4\\nr -> r : 0.6'))", "s 0.6667\nr 0.3333\n")]
    [InlineData("print(halcyon.chain('s -> s : 0.8\\ns -> r : 0.2\\nr -> s : 0.4\\nr -> r : 0.6', 'r', 1))", "s 0.4\nr 0.6\n")]
    [InlineData("print(halcyon.chain_walk('a -> b\\nb -> a', 'a', 4))", "a b a b a\n")]
    [InlineData("print(halcyon.classify('spam: free prize now\\nspam: free money\\nham: team meeting\\nham: lunch meeting', 'a free prize'))", "spam\n")]
    [InlineData("print(halcyon.classify('spam: free prize now\\nspam: free money\\nham: team meeting\\nham: lunch meeting', 'meeting today'))", "ham\n")]
    [InlineData("print(halcyon.classify_probability('spam: free prize now\\nspam: free money\\nham: team meeting\\nham: lunch meeting', 'free money', 'spam') > 0.7)", "true\n")]
    [InlineData("print(halcyon.classify_accuracy('spam: free prize now\\nspam: free money\\nham: team meeting\\nham: lunch meeting') > 0.4)", "true\n")]
    [InlineData("print(halcyon.bandit_regret('0.2 0.5 0.7', 'thompson', 3000, 1) < 60)", "true\n")]
    [InlineData("print(halcyon.bandit_regret('0.2 0.5 0.7', 'random', 3000, 1) > 500)", "true\n")]
    [InlineData("print(select(2, string.gsub(halcyon.bandit('0.3 0.6', 100, 1), '\\n', '')))", "3\n")]
    [InlineData("print(halcyon.match('a: x > y\\nb: y > x\\n\\nx: a > b\\ny: b > a'))", "a-x\nb-y\n")]
    [InlineData("print(halcyon.match('a: x > y\\nb: x > y\\n\\nx: b > a\\ny: a > b', true))", "a-y\nb-x\n")]
    [InlineData("print(halcyon.match_stable('a: x > y\\nb: x > y\\n\\nx: b > a\\ny: a > b'))", "true\n")]
    [InlineData("print(halcyon.cluster_sizes('0 0\\n1 0\\n0 1\\n20 20\\n21 20', 2))", "2,3\n")]
    [InlineData("print(halcyon.cluster_elbow('0 0\\n1 0\\n20 20\\n21 20', 3))", "801,1,0.5\n")]
    [InlineData("print(select(2, string.gsub(halcyon.cluster('0 0\\n1 1\\n9 9', 2), 'points around', '')))", "2\n")]
    [InlineData("print(math.abs(halcyon.queue_wait(0.8, 1, 1, 50000, 1) - 4) < 0.7)", "true\n")]
    [InlineData("print(halcyon.queue_utilisation(0.5, 1, 1, 20000, 1) > 0.4)", "true\n")]
    [InlineData("print(halcyon.newton_shares(3, 1, 20, 10, 1, 0, 200))", "1,0,0\n")]
    [InlineData("print(select(2, string.gsub(halcyon.newton(3, 1, 20, 10), '\\n', '')))", "9\n")]
    [InlineData("print(#halcyon.morphogen(0.035, 0.065, 50, 1, 20, 12) > 200)", "true\n")]
    [InlineData("print(halcyon.heat_peak(20, 1, 0, 'cold', 1))", "100\n")]
    [InlineData("print(halcyon.heat_peak(20, 1, 50, 'cold', 1) < 20)", "true\n")]
    [InlineData("print(select(2, halcyon.heat(10, 1, 5):gsub('\\n', '')) + 1)", "10\n")]
    [InlineData("print(halcyon.percolate_chance(30, 0.8, 50, 1), halcyon.percolate_chance(30, 0.3, 50, 1))", "1\t0\n")]
    [InlineData("print(select(2, halcyon.percolate(12, 0.6, 1):gsub('\\n', '')) + 1)", "12\n")]
    [InlineData("print(math.floor(halcyon.walk_spread(400, 500, false, 1) + 0.5))", "21\n")]
    [InlineData("print(halcyon.walk_spread(40, 400, true, 2) > halcyon.walk_spread(40, 400, false, 2))", "true\n")]
    [InlineData("print(select(2, halcyon.walk(100, false, 1, 30, 12):gsub('\\n', '')) + 1)", "12\n")]
    [InlineData("print(halcyon.ising_magnetisation(10, 0.3, 50, 1, true))", "1\n")]
    [InlineData("print(halcyon.ising_magnetisation(30, 6, 100, 2, true) < 0.3)", "true\n")]
    [InlineData("print(select(2, halcyon.ising(8, 2, 5, 1):gsub('\\n', '')) + 1)", "8\n")]
    [InlineData("print(halcyon.schelling_segregation(30, 0.1, 0.4, 100, 2) > 0.7)", "true\n")]
    [InlineData("print(halcyon.schelling_segregation(30, 0.1, 0.4, 0, 2) < 0.6)", "true\n")]
    [InlineData("print(select(2, halcyon.schelling(10, 0.1, 0.4, 5, 1):gsub('\\n', '')) + 1)", "10\n")]
    [InlineData("print(halcyon.bezier_at('0,0 1,2 2,0', 0.5))", "1,1\n")]
    [InlineData("print(select(2, halcyon.bezier('0,0 1,3 4,3 5,0', 30, 12):gsub('\\n', '')) + 1)", "12\n")]
    [InlineData("print(select(2, halcyon.orbit(3, 30, 1, 5, 40, 15):gsub('\\n', '')) + 1)", "16\n")]
    [InlineData("print(halcyon.orbit(2, 0, 1, 7, 40, 15) == halcyon.orbit(2, 0, 1, 7, 40, 15))", "true\n")]
    [InlineData("print(halcyon.flock(20, 10, 3, 30, 12) == halcyon.flock(20, 10, 3, 30, 12))", "true\n")]
    [InlineData("print(select(2, halcyon.flock(20, 10, 3, 30, 12):gsub('\\n', '')) + 1)", "12\n")]
    [InlineData("print(halcyon.pendulum(120, -10, 5, 0.5):find('x') ~= nil)", "true\n")]
    [InlineData("print(halcyon.pendulum_divergence(120, -10, 30, 0.01) > 1)", "true\n")]
    [InlineData("print(halcyon.pendulum_divergence(5, 5, 10, 0.01))", "nil\n")]
    [InlineData("print(select(2, halcyon.lorenz(3000, 'xz', 20, 9):gsub('\\n', '')) + 1)", "9\n")]
    [InlineData("print(select(2, halcyon.logistic(2.5, 4, 20, 8):gsub('\\n', '')) + 1)", "8\n")]
    [InlineData("print(halcyon.epidemic(0.4, 0.1):match('^[^;]+'))", "R0 4\n")]
    [InlineData("print(string.format('%.6f', halcyon.integral('sin(x)', 0, 'pi')))", "2.000000\n")]
    [InlineData("print(string.format('%.5f', halcyon.derivative('x^3', 2)))", "12.00000\n")]
    [InlineData("local x, v = halcyon.extremum('(x - 1)^2 + 3', -5, 5):match('(%S+) (%S+)'); print(string.format('%.4f %.4f', tonumber(x), tonumber(v)))", "1.0000 3.0000\n")]
    [InlineData("print(select(2, halcyon.plot('x', -1, 1, 11, 11):gsub('\\n', '')))", "12\n")]
    [InlineData("print(halcyon.truth('a xor b'))", "a b | result\n0 0 | 0\n0 1 | 1\n1 0 | 1\n1 1 | 0\ncontingent (2 of 4 rows true)\n")]
    [InlineData("print(halcyon.equivalent('a -> b', 'b -> a'))", "not equivalent: they differ when a=0, b=1\n")]
    [InlineData("print(halcyon.equivalent('not (a and b)', 'not a or not b'))", "equivalent\n")]
    [InlineData("print(halcyon.sat('a b\\n-a c\\n-b -c'))", "a -b c\n")]
    [InlineData("print(halcyon.sat('a b\\n-a c\\n-b -c', 'count'))", "2\n")]
    [InlineData("print(halcyon.sat('a b\\n-a c\\n-b -c', 'all'))", "a -b c\n-a b -c\n")]
    [InlineData("print(halcyon.sat('a\\n-a'))", "nil\n")]
    [InlineData("print(halcyon.tfidf('cats purr\\ndogs bark', 'lines', 5, 'dogs'))", "0.707  2: dogs bark\n0.000  1: cats purr\n")]
    [InlineData("print(select(2, halcyon.dla(9, 9, 0, 100, 1):gsub('@', '')))", "1\n")]
    [InlineData("print(select(2, halcyon.chaos(3, 50, 0, 10, 10, 1):gsub('\\n', '')))", "9\n")]
    [InlineData("print(halcyon.mastermind_score('ABCD', 'AABB'))", "1 1\n")]
    [InlineData("print(halcyon.mastermind('BA', 2))", "AB 0 2\nBA 2 0\n")]
    [InlineData("print(halcyon.turing('a 1 -> 0 R a\\na _ -> 1 S halt', '11'))", "001\n")]
    [InlineData("print(select(2, halcyon.voronoi(10, 4, 1, 1):gsub('\\n', '')))", "3\n")]
    [InlineData("print(halcyon.slide('1 2 3/4 5 6/8 7 0'))", "nil\n")]
    [InlineData("print(halcyon.queens(4, 2))", ". . Q .\nQ . . .\n. . . Q\n. Q . .\n")]
    [InlineData("print(halcyon.roundrobin('A\\nB'))", "Round 1\n  A vs B\n")]
    [InlineData("print(halcyon.roundrobin('A\\nB', true))", "Round 1\n  A vs B\nRound 2\n  B vs A\n")]
    [InlineData("print(halcyon.graph('a -> b\\nb -> c'))", "a\nb\nc\n")]
    [InlineData("print(halcyon.graph('a -> b : 2\\nb -> c : 3', 'path', 'a', 'c'))", "a -> b -> c (cost 5)\n")]
    [InlineData("print(halcyon.graph('a -> b\\nc', 'components'))", "a b\nc\n")]
    [InlineData("print(halcyon.graph('a -- b\\nb -- c', 'color'))", "2 colors\n1: b\n2: a c\n")]
    [InlineData("print(halcyon.graph('a -- b : 4\\na -- c : 1\\nb -- c : 2', 'mst'))", "a -- c : 1\nb -- c : 2\ntotal weight 3\n")]
    [InlineData("print(halcyon.graph('s -> a : 3\\na -> t : 2', 'flow', 's', 't'))", "s -> a : 2/3\na -> t : 2/2\nmaximum flow 2\n")]
    [InlineData("print(halcyon.graph('a -> b\\nb -> a', 'rank'))", "0.5000  a\n0.5000  b\n")]
    [InlineData("print(halcyon.elect('A > B\\nA > B\\nB > A', 'plurality'))", "A: 2 first choices\nB: 1 first choices\nA wins\n")]
    [InlineData("print(halcyon.matrix('1 2\\n3 4', 'det'))", "-2\n")]
    [InlineData("print(halcyon.matrix('1 2\\n3 4', 'transpose'))", "1  3\n2  4\n")]
    [InlineData("print(halcyon.huffman('aab'))", "a 2 1\nb 1 0\n")]
    [InlineData("print(halcyon.hanoi(2))", " ===    |     |\n=====   |     |\n----- ----- -----\n  A     B     C\n")]
    [InlineData("print(halcyon.hanoi(2, 3))", "  |     |    ===\n  |     |   =====\n----- ----- -----\n  A     B     C\n")]
    [InlineData("print(halcyon.knight(5):sub(1, 14))", " 3 20 15 10  5\n")]
    [InlineData("print(halcyon.kwic('the cat sat', 'cat', 4))", "the cat sat\n")]
    [InlineData("print(halcyon.kwic('a cat', 'dog'))", "\n")]
    [InlineData("print(halcyon.align('kitten', 'sitting'))", "kitten-\n.|||.|\nsitting\nscore 1\n")]
    [InlineData("print(halcyon.align('abc', 'ab', 1, -1, -2))", "abc\n||\nab-\nscore 0\n")]
    [InlineData("print(halcyon.factor(360))", "2^3 * 3^2 * 5\n")]
    [InlineData("print(halcyon.factor(12, true))", "2^2 * 3\ndivisors: 1 2 3 4 6 12\n")]
    [InlineData("print(halcyon.factor(13))", "prime\n")]
    [InlineData("print(halcyon.palindrome('a level b', 3, 1))", "5 level\n")]
    [InlineData("print(halcyon.digits('pi', 5))", "3.14159\n")]
    [InlineData("print(halcyon.digits('e'):sub(1, 6))", "2.7182\n")]
    [InlineData("print(halcyon.digit_find('pi', '59'))", "4\n")]
    [InlineData("print(halcyon.digit_find('pi', '00000', 20))", "nil\n")]
    [InlineData("print(halcyon.coins(63))", "25 25 10 1 1 1\n")]
    [InlineData("print(halcyon.coins(6, '1,3,4'))", "3 3\n")]
    [InlineData("print(halcyon.coins(3, '2,5'))", "nil\n")]
    [InlineData("print(halcyon.coin_ways(100))", "242\n")]
    [InlineData("print(halcyon.gcd(240, 46))", "2 (240*-9 + 46*47)\n")]
    [InlineData("print(halcyon.lcm(4, 6))", "12\n")]
    [InlineData("print(halcyon.josephus(7, 3))", "3 6 2 7 5 1 4\n")]
    [InlineData("print(halcyon.josephus(4))", "3 2 4 1\n")]
    [InlineData("print(halcyon.cfrac('415/93'))", "4 2 6 7\n")]
    [InlineData("print(halcyon.egyptian('4/13'))", "1/4 + 1/18 + 1/468\n")]
    [InlineData("print(halcyon.egyptian('7/3'))", "2 + 1/3\n")]
    [InlineData("print(halcyon.aliquot(220))", "220 284\n")]
    [InlineData("print(halcyon.aliquot(12))", "12 16 15 9 4 3 1 0\n")]
    [InlineData("print(halcyon.pell(61))", "1766319049 226153980\n")]
    [InlineData("print(halcyon.pell(2, 3))", "3 2\n17 12\n99 70\n")]
    [InlineData("print(halcyon.partitions(4))", "4\n3 1\n2 2\n2 1 1\n1 1 1 1\n")]
    [InlineData("print(halcyon.partitions(6, 6, true))", "6\n5 1\n4 2\n3 2 1\n")]
    [InlineData("print(halcyon.partitions(10, 10, false, 2))", "10\n9 1\n")]
    [InlineData("print(halcyon.partition_count(100))", "190569292\n")]
    [InlineData("print(halcyon.partition_count(10, 3))", "14\n")]
    [InlineData("print(halcyon.gray(5))", "7\n")]
    [InlineData("print(halcyon.gray(7, true))", "5\n")]
    [InlineData("print(halcyon.zeckendorf(100))", "89 8 3\n")]
    [InlineData("print(halcyon.stirling(5))", "0 1 15 25 10 1\n")]
    [InlineData("print(halcyon.stirling(5, 'first'))", "0 24 50 35 10 1\n")]
    [InlineData("print(halcyon.bell(10))", "115975\n")]
    [InlineData("print(halcyon.dyck(3, 2))", "((()))\n(()())\n")]
    [InlineData("print(halcyon.dyck_at(4, 3))", "((()))()\n")]
    [InlineData("print(halcyon.bwt('banana'))", "3:nnbaaa\n")]
    [InlineData("print(halcyon.bwt('3:nnbaaa', true))", "banana\n")]
    [InlineData("print(halcyon.mtf('nnbaaa'))", "110 0 99 99 0 0\n")]
    [InlineData("print(halcyon.mtf('110 0 99 99 0 0', true))", "nnbaaa\n")]
    [InlineData("print(halcyon.lzw('ababab'))", "97 98 256 256\n")]
    [InlineData("print(halcyon.lzw('97 98 256 256', true))", "ababab\n")]
    [InlineData("print(halcyon.hamming('Hi'))", "1001100 1110000 1100110 0011001\n")]
    [InlineData("print(halcyon.crc('123456789'))", "cbf43926\n")]
    [InlineData("print(halcyon.crc('123456789', 'crc16-modbus'))", "4b37\n")]
    [InlineData("print(halcyon.crc('123456789', 'CRC8', true))", "F4\n")]
    [InlineData("print(halcyon.checkdigit('7992739871'))", "3\n")]
    [InlineData("print(halcyon.checkdigit('043942089', 'isbn10'))", "X\n")]
    [InlineData("print(halcyon.check_valid('79927398713'))", "true\n")]
    [InlineData("print(halcyon.check_valid('79927398710'))", "false\n")]
    [InlineData("print(halcyon.prng('randu', 1, 3))", "65539\n393225\n1769499\n")]
    [InlineData("print(halcyon.prng('splitmix64', 0, 1))", "16294208416658607535\n")]
    [InlineData("print(halcyon.prng('middle-square', 1234, 2))", "5227\n3215\n")]
    [InlineData("print(halcyon.trie('car cart cat dog', 'ca'))", "car\ncart\ncat\n")]
    [InlineData("print(halcyon.trie('Car CART cat dog', 'CA', 2))", "car\ncart\n")]
    [InlineData("print(halcyon.trie('b a c'))", "a\nb\nc\n")]
    [InlineData("print(halcyon.soundex('Robert'))", "R163\n")]
    [InlineData("print(halcyon.soundex('Braz', 'refined'))", "B1905\n")]
    [InlineData("print(halcyon.soundex_groups('Robert smith Rupert smyth'))", "R163: Robert Rupert\nS530: smith smyth\n")]
    [InlineData("print(halcyon.montecarlo('monty', 10, 1) == halcyon.montecarlo('monty', 10, 1))", "true\n")]
    [InlineData("print(halcyon.montecarlo('monty', 1, 1):match('%S+$'))", "0.66667\n")]
    [InlineData("print(halcyon.montecarlo('pi', 1, 1):match('%S+$'))", "3.14159\n")]
    [InlineData("print(halcyon.montecarlo('birthday', 1, 1, 23):match('%S+$'))", "0.5073\n")]
    [InlineData("print(math.abs(tonumber(halcyon.montecarlo('pi', 20000, 3):match('^%S+')) - math.pi) < 0.1)", "true\n")]
    [InlineData("print(halcyon.bloom('the quick brown fox', 'FOX'))", "true\n")]
    [InlineData("print(halcyon.bloom('the quick brown fox', 'cat', 5000))", "false\n")]
    [InlineData("print(halcyon.hamming(halcyon.hamming('Hello', false, 5, 2), true))", "Hello\n")]
    [InlineData("print(halcyon.permute('a b c', 2))", "a b\na c\nb a\nb c\nc a\nc b\n")]
    [InlineData("print(halcyon.permute('a b c', 2, true))", "a b\na c\nb c\n")]
    [InlineData("print(halcyon.permute('a b c', 3, false, 2))", "a b c\na c b\n")]
    [InlineData("print(halcyon.magic())", "8 1 6\n3 5 7\n4 9 2\n")]
    [InlineData("print(select(2, halcyon.magic(4):gsub('\\n', '')))", "3\n")]
    [InlineData("print(halcyon.subset('3 34 4 12 5 2', 9))", "3 + 4 + 2\n4 + 5\n")]
    [InlineData("print(halcyon.subset('1 1 1 1', 2, 1))", "1 + 1\n")]
    [InlineData("print(halcyon.lcs('AGGTAB', 'GXTXAYB'))", "GTAB\n")]
    [InlineData("print(halcyon.lcs('ABC', 'abc', true))", "ABC\n")]
    [InlineData("print(#halcyon.lcs('abc', 'xyz'))", "0\n")]
    [InlineData("print(halcyon.knapsack('a:1:1 b:3:4 c:4:5 d:5:7', 7))", "b\nc\n")]
    [InlineData("print(#halcyon.knapsack('a:9:1', 3))", "0\n")]
    [InlineData("print(halcyon.tsp('a:0:0 b:2:2 c:2:0 d:0:2'))", "a -> d -> b -> c\n8\n")]
    [InlineData("print(halcyon.tsp('a:0:0 b:3:0 c:1:0', true))", "a -> c -> b\n3\n")]
    [InlineData("print(halcyon.sorting('5 2 4 1'))", "2 4 1 5\n2 1 4 5\n1 2 4 5\n6 comparisons, 5 swaps\n")]
    [InlineData("print(halcyon.sorting('3 -1 2', 'selection'))", "-1 3 2\n-1 2 3\n3 comparisons, 2 swaps\n")]
    [InlineData("print(halcyon.sorting('1 2'))", "1 comparisons, 0 swaps\n")]
    [InlineData("print(halcyon.tictactoe('XX.OO....'):match('3 win'))", "3 win\n")]
    [InlineData("print(select(2, halcyon.tictactoe('.........'):gsub('draw', '')))", "9\n")]
    [InlineData("print(#halcyon.tictactoe('XXXOO....'))", "0\n")]
    [InlineData("print(halcyon.nim('3 4 5'))", "take 2 from heap 1\n")]
    [InlineData("print(#halcyon.nim('1 2 3'))", "0\n")]
    [InlineData("print(halcyon.nim('3 1', true))", "take 3 from heap 1\n")]
    [InlineData("print(halcyon.hull('0:0 4:0 4:4 0:4 2:2'))", "0:0 4:0 4:4 0:4\n16\n")]
    [InlineData("print(halcyon.hull('-3:4 0:0 3:4'))", "-3:4 0:0 3:4\n12\n")]
    [InlineData("print(halcyon.hull('5:5'))", "5:5\n0\n")]
    [InlineData("print(halcyon.crt('2:3 3:5 2:7'))", "23 105\n")]
    [InlineData("print(halcyon.crt('1:4 3:6'))", "9 12\n")]
    [InlineData("print(halcyon.crt('1:2 0:4'))", "nil\n")]
    [InlineData("print(halcyon.modpow(4, 13, 497))", "445\n")]
    [InlineData("print(halcyon.modpow('3', '200', '1000000007'))", "136318165\n")]
    [InlineData("print(halcyon.modpow(5, 0, 1))", "0\n")]
    [InlineData("print(halcyon.rsa(61, 53, 17))", "17 2753 3233\n")]
    [InlineData("print(halcyon.rsa(61, 53, 17, 65))", "17 2753 3233\n2790\n")]
    [InlineData("print(halcyon.rsa(61, 53))", "7 1783 3233\n")]
    [InlineData("print(halcyon.is_prime(97), halcyon.is_prime(100))", "true\tfalse\n")]
    [InlineData("print(halcyon.is_prime('2305843009213693951'))", "true\n")]
    [InlineData("print(halcyon.next_prime(97), halcyon.next_prime('2305843009213693951'))", "101\t2305843009213693967\n")]
    [InlineData("print(halcyon.prev_prime(97), halcyon.prev_prime(2))", "89\tnil\n")]
    [InlineData("print(halcyon.ulam(3))", "# . #\n. . #\n# . .\n")]
    [InlineData("print(select(2, halcyon.ulam(5):gsub('\\n', '')))", "4\n")]
    [InlineData("print(halcyon.ulam(3, 10))", ". # .\n. . #\n. # .\n")]
    [InlineData("print(halcyon.base('255', 2))", "11111111\n")]
    [InlineData("print(halcyon.base('ff', 10, 16))", "255\n")]
    [InlineData("print(halcyon.base('0b1010'))", "10\n")]
    [InlineData("print(halcyon.bingo(1, 1):match('^[^\\n]*'))", "   B    I    N    G    O\n")]
    [InlineData("print(select(2, halcyon.bingo(2, 1, 3):gsub('\\n\\n', '|')))", "2\n")]
    [InlineData("print(halcyon.barcode('1', 1, 1, true))", "  #   # ### ### # ### #   # # ### #   # ### ### #\n")]
    [InlineData("print(halcyon.barcode_read(halcyon.barcode('Hi 5', 2)))", "HI 5\n")]
    [InlineData("print(halcyon.nonogram_solve('     1  1\\n  +------\\n2 | . .\\n0 | . .\\n'))", "     1  1\n  +------\n2 | #  #\n0 | .  .\n")]
    [InlineData("print(halcyon.minesweeper(3, 3, 8, 1, true):gsub('[^*]', ''))", "********\t3\n")]
    [InlineData("print(halcyon.cryptogram('Meet me', 'EFYZKUMDXHIRPQNCLWGJOSAVTB'))", "PKKJ PK\n")]
    [InlineData("print(halcyon.cryptogram('PKKJ PK', 'EFYZKUMDXHIRPQNCLWGJOSAVTB', true))", "MEET ME\n")]
    [InlineData("print(halcyon.cryptogram('Meet me', 4))", "PKKJ PK\n")]
    [InlineData("print(halcyon.readability('The cat sat on the mat.'):match('^[^\\n]*'))", "words 6, sentences 1, syllables 6\n")]
    [InlineData("print(halcyon.odds('d4', 4))", "average 2.5, range 1 to 4\n1  25.0% ####\n2  25.0% ####\n3  25.0% ####\n4  25.0% ####\n")]
    [InlineData("print(halcyon.odds('d2', 2, true))", "average 1.5, range 1 to 2\n>=1 100.0% ##\n>=2  50.0% #\n")]
    [InlineData("print(halcyon.life_fate('.....\\n.##..\\n.##..\\n.....\\n.....'))", "still life from generation 0 (4 cells)\n")]
    [InlineData("print(halcyon.maze_solve('# #\\n# #\\n# #'))", "#.#\n#.#\n#.#\n")]
    [InlineData("print(halcyon.sequence('fibonacci', 3, 5))", "5\n8\n13\n")]
    [InlineData("print(halcyon.sequence())", "0\n1\n1\n2\n3\n5\n8\n13\n21\n34\n")]
    [InlineData("print(halcyon.brainfuck(halcyon.brainfuck_emit('Hi')))", "Hi\n")]
    [InlineData("print(halcyon.brainfuck(',[.,]', 'echo'))", "echo\n")]
    [InlineData("print(halcyon.wordle_score('crane', 'slate'))", "bbgbg\n")]
    [InlineData("print(halcyon.wordle('slate crane stale steal', 'crane=bbgbg'))", "slate\nstale\n")]
    [InlineData("print(halcyon.boggle('catdogsun', 'cat dog cow'))", "cat\ndog\n")]
    [InlineData("print(halcyon.spell('the cat sat on teh mat', 'the cat sat on mat'))", "1:16: teh -> the\n")]
    [InlineData("print(halcyon.spell('teh', 'the', 0))", "1:1: teh\n")]
    [InlineData("print(halcyon.crack(halcyon.cipher('caesar', 'It was the best of times, it was the worst of times, it was the age of wisdom', 4)))", "It was the best of times, it was the worst of times, it was the age of wisdom\n")]
    public void TheLayoutAndEncodingFunctions_Work(string code, string expected) => Assert.Equal(expected, Run(["-e", code]).Out);

    [Theory]
    [InlineData("print(halcyon.lsystem('A', 'A=AB,B=A', 5))", "ABAABABAABAAB\n")]
    [InlineData("print(halcyon.lsystem('A', 'A=AB,B=A'))", "ABAABABA\n")]
    [InlineData("print(halcyon.lsystem('FX'))", "FX\n")]
    public void LSystem_GrowsTheString(string code, string expected) => Assert.Equal(expected, Run(["-e", code]).Out);

    [Fact]
    public void Automaton_DrawsRule90() =>
        Assert.Equal("   #   \n  # #  \n #   # \n# # # #\n", Run(["-e", "print(halcyon.automaton(90, 7, 4))"]).Out);

    [Fact]
    public void Terrain_DrawsASeededMap()
    {
        var output = Run(["-e", "print(halcyon.terrain(20, 6, 3))"]).Out;

        Assert.Equal(6, output.TrimEnd('\n').Split('\n').Length);
        Assert.Equal(output, Run(["-e", "print(halcyon.terrain(20, 6, 3))"]).Out);
    }

    [Fact]
    public void Inspect_ListsEachCharacter()
    {
        var lines = Run(["-e", "print(halcyon.inspect('A\\n'))"]).Out;

        Assert.Contains("U+0041", lines);
        Assert.Contains("U+000A", lines);
    }

    [Fact]
    public void Paint_ColoursAndStripsBack()
    {
        var output = Run(["-e", "local p = halcyon.paint('hi', 'ocean', 'words') print(#p > 2, p ~= 'hi')"]).Out;

        Assert.Equal("true\ttrue\n", output);
    }

    [Fact]
    public void ScrambleAndTypo_AreRepeatableWithASeed() =>
        Assert.Equal(
            Run(["-e", "print(halcyon.scramble('reading scrambled words', 'inner', 4)) print(halcyon.typo('some longer text here', 50, 4))"]).Out,
            Run(["-e", "print(halcyon.scramble('reading scrambled words', 'inner', 4)) print(halcyon.typo('some longer text here', 50, 4))"]).Out);

    [Fact]
    public void Eval_RunsTheCodeAndPrints()
    {
        var (code, output, _) = Run(["-e", "print('hi') print(1 + 1)"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("hi\n2\n", output);
    }

    [Fact]
    public void AFile_IsRead() =>
        Assert.Equal("from file\n", Run(["s.lua"], files: new() { ["s.lua"] = "print('from file')" }).Out);

    [Fact]
    public void Dash_ReadsTheScriptFromStandardInput() =>
        Assert.Equal("piped\n", Run(["-"], input: "print('piped')").Out);

    [Fact]
    public void AMissingFile_Fails()
    {
        var (code, _, error) = Run(["gone.lua"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("cannot read 'gone.lua'", error);
    }

    [Fact]
    public void AScriptError_FailsAndSaysWhy()
    {
        var (code, output, error) = Run(["-e", "print('before') error('boom')"]);

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("before\n", output);
        Assert.Contains("boom", error);
    }

    [Fact]
    public void TheHalcyonTable_OffersTheGenerators()
    {
        var script = "print(halcyon.lorem_words(3, 5)) print(halcyon.case('upper', 'abc')) print(halcyon.greeting('french')) print(halcyon.greeting())"
            + " print(halcyon.wrap('aaa bbb ccc ddd', 8)) print(halcyon.lorem_sentences(1, 5)) print(halcyon.lorem_paragraphs(1, 5))";

        var lines = Run(["-e", script]).Out.Split('\n');

        Assert.Equal(LoremIpsum.Words(3, 5), lines[0]);
        Assert.Equal("ABC", lines[1]);
        Assert.Equal("Bonjour", lines[2]);
        Assert.Equal("Hello", lines[3]);
        Assert.Equal("aaa bbb", lines[4]);
        Assert.Equal("ccc ddd", lines[5]);
    }

    [Fact]
    public void TheMarkovFunction_WritesInTheStyleOfTheSample()
    {
        var (code, output, _) = Run(["-e", "print(halcyon.markov('a b c a b c a b c', 6, 1, 2))"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("a b c a b c\n", output);
    }

    [Fact]
    public void TheBannerFunction_DrawsBigLetters()
    {
        var (code, output, _) = Run(["-e", "print(halcyon.banner('i'))"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("#####\n  #\n  #\n  #\n#####\n", output);
    }

    [Fact]
    public void TheCipherFunction_EncodesAndDecodes()
    {
        var script = "print(halcyon.cipher('caesar', 'abc', 1)) print(halcyon.cipher('caesar', 'bcd', 1, true))"
            + " print(halcyon.cipher('vigenere', 'attack', 'lemon')) print(halcyon.cipher('rot13', 'hi')) print(halcyon.cipher('morse', 'e'))";

        Assert.Equal("bcd\nabc\nlxfopv\nuv\n.\n", Run(["-e", script]).Out);
    }

    [Fact]
    public void TheMadlibFunction_FillsBlanksWithRepeatedLabels()
    {
        var words = Run(["-e", "print(halcyon.madlib('{noun:x} {noun:x}', 5))"]).Out.Trim().Split(' ');

        Assert.Equal(words[0], words[1]);
    }

    [Fact]
    public void TheTableFunctionRendersCsv() =>
        Assert.Equal("a  b\n-  -\n1  2\n", Run(["-e", "print(halcyon.table('a,b\\n1,2'))"]).Out);

    [Fact]
    public void TheWordsAndSentencesFunctions_CountText() =>
        Assert.Equal("5\n2\n", Run(["-e", "local t = 'One two. Three four five!' print(halcyon.words(t)) print(halcyon.sentences(t))"]).Out);

    [Fact]
    public void TheMazeFunction_DrawsASeededMaze()
    {
        var plain = Run(["-e", "print(halcyon.maze(5, 4, 3))"]).Out;

        Assert.Equal(plain, Run(["-e", "print(halcyon.maze(5, 4, 3))"]).Out);
        Assert.Equal(9, plain.TrimEnd().Split('\n').Length);
        Assert.Contains('.', Run(["-e", "print(halcyon.maze(5, 4, 3, true))"]).Out);
    }

    [Fact]
    public void TheWordsearchFunction_HidesTheWords()
    {
        var grid = Run(["-e", "print(halcyon.wordsearch('cat dog', 6, 1))"]).Out.TrimEnd().Split('\n');

        Assert.Equal(6, grid.Length);
        Assert.All(grid, row => Assert.Equal(11, row.Length));
    }

    [Fact]
    public void TheGrammarFunction_ExpandsRules()
    {
        Assert.Equal("a b\n", Run(["-e", "print(halcyon.grammar('top: {x} b\\nx: a'))"]).Out);
        Assert.Equal("a\n", Run(["-e", "print(halcyon.grammar('top: b\\nx: a', 'x', 1))"]).Out);
    }

    [Fact]
    public void TheDiceFunction_ReturnsASeededTotal()
    {
        var first = Run(["-e", "print(halcyon.dice('2d6+3', 4))"]).Out;

        Assert.Equal(first, Run(["-e", "print(halcyon.dice('2d6+3', 4))"]).Out);
        Assert.InRange(int.Parse(first), 5, 15);
        Assert.Equal("7\n", Run(["-e", "print(halcyon.dice('7'))"]).Out);
    }

    [Fact]
    public void TheCalendarFunction_DrawsAMonth() =>
        Assert.StartsWith("     March 2024\nMo Tu We", Run(["-e", "print(halcyon.calendar(2024, 3))"]).Out);

    [Fact]
    public void TheTreeFunction_DrawsAnOutline()
    {
        Assert.Equal("a\n`-- b\n", Run(["-e", "print(halcyon.tree('a\\n  b', true))"]).Out);
        Assert.Equal("a\n\u2514\u2500\u2500 b\n", Run(["-e", "print(halcyon.tree('a\\n  b'))"]).Out);
    }

    [Fact]
    public void TheJsonFunction_PicksAValueAsText()
    {
        Assert.Equal("Ada\n", Run(["-e", "print(halcyon.json('{\"u\":[{\"n\":\"Ada\"}]}', 'u[0].n'))"]).Out);
        Assert.Equal("{\"a\":1}\n", Run(["-e", "print(halcyon.json('{ \"a\": 1 }'))"]).Out);
    }

    [Fact]
    public void TheReplaceFunction_RewritesWithARegex() =>
        Assert.Equal("1815: Ada\n", Run(["-e", "print(halcyon.replace('Ada 1815', '(\\\\w+) (\\\\d+)', '$2: $1'))"]).Out);

    [Fact]
    public void TheDiffFunction_MarksTheLines() =>
        Assert.Equal("  a\n- b\n+ c\n", Run(["-e", "print(halcyon.diff('a\\nb', 'a\\nc'))"]).Out);

    [Fact]
    public void ThePatternFunction_FillsInTheGenerators()
    {
        var (code, output, _) = Run(["-e", "print(halcyon.pattern('id-{int:5-5}-{pick:x}-{{y}}', 1))"]);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("id-5-x-{y}\n", output);
    }

    [Theory]
    [InlineData("halcyon.lorem_words('x')", "halcyon.lorem_words: argument 1 must be a whole number.")]
    [InlineData("halcyon.lorem_words(1.5)", "argument 1 must be a whole number.")]
    [InlineData("halcyon.lorem_words(0)", "Ask for between 1 and 10000 items.")]
    [InlineData("halcyon.markov('one two', 5, 1)", "The sample needs more than 2 words to learn from.")]
    [InlineData("halcyon.markov('a b c d', 0, 1)", "Ask for between 1 and 100000 words.")]
    [InlineData("halcyon.pattern('{nope}')", "Unknown generator '{nope}' at position 1.")]
    [InlineData("halcyon.banner('@')", "Cannot draw '@'")]
    [InlineData("halcyon.cipher('nope', 'x')", "Unknown method 'nope'.")]
    [InlineData("halcyon.cipher('vigenere', 'x')", "vigenere needs a key word.")]
    [InlineData("halcyon.madlib('{nope}')", "Unknown kind of word")]
    [InlineData("halcyon.wrap(5, 10)", "halcyon.wrap: argument 1 must be a string.")]
    [InlineData("halcyon.maze(1, 5)", "must be greater than or equal to '2'.")]
    [InlineData("halcyon.maze('a', 5)", "argument 1 must be a whole number.")]
    [InlineData("halcyon.wordsearch('', 5)", "Give between 1 and 50 words.")]
    [InlineData("halcyon.grammar('top: {nope}')", "there is no rule named 'nope'.")]
    [InlineData("halcyon.grammar('a: b', 'zzz')", "There is no rule named 'zzz'.")]
    [InlineData("halcyon.dice('2d')", "after 'd'")]
    [InlineData("halcyon.dice(6)", "argument 1 must be a string.")]
    [InlineData("halcyon.calendar(2024, 13)", "month")]
    [InlineData("halcyon.tree('')", "nothing to draw")]
    [InlineData("halcyon.json('{')", "Not valid JSON")]
    [InlineData("halcyon.json('{}', 'a')", "nothing at 'a'")]
    [InlineData("halcyon.replace('a', '(', 'b')", "halcyon.replace")]
    [InlineData("halcyon.diff('a')", "argument 2 must be a string.")]
    [InlineData("halcyon.case('nope', 'x')", "unknown case 'nope'.")]
    [InlineData("halcyon.frame('x', 'wavy')", "unknown FrameStyle 'wavy'. Choose one of: ascii, single, double, round.")]
    [InlineData("halcyon.frame(5)", "halcyon.frame: argument 1 must be a string.")]
    [InlineData("halcyon.frame('x', 'ascii', -1)", "padding")]
    [InlineData("halcyon.rotate('x', 'a')", "argument 2 must be a whole number.")]
    [InlineData("halcyon.codec('rot13', 'x')", "unknown CodecFormat 'rot13'.")]
    [InlineData("halcyon.codec('hex', 'zz', true)", "halcyon.codec")]
    [InlineData("halcyon.rle('3', true)", "no character after it")]
    [InlineData("halcyon.scramble('x', 'sideways')", "unknown ScrambleMode 'sideways'.")]
    [InlineData("halcyon.typo('x', 101)", "halcyon.typo")]
    [InlineData("halcyon.paint('x', 'neon')", "unknown PaintScheme 'neon'.")]
    [InlineData("halcyon.grep('a')", "argument 2 must be a string.")]
    [InlineData("halcyon.grep('a', '(')", "halcyon.grep")]
    [InlineData("halcyon.hash('a', 'crc')", "unknown HashKind 'crc'.")]
    [InlineData("halcyon.freq('a', 'syllables')", "unknown FrequencyUnit 'syllables'.")]
    [InlineData("halcyon.entropy('a')", "at least 2 symbols")]
    [InlineData("halcyon.entropy('abc', 'bytes')", "unknown EntropyUnit 'bytes'")]
    [InlineData("halcyon.inspect(5)", "halcyon.inspect: argument 1 must be a string.")]
    [InlineData("halcyon.anagram('a', 5)", "argument 2 must be a string.")]
    [InlineData("halcyon.terrain(2, 2)", "greater than or equal to")]
    [InlineData("halcyon.automaton(300, 9, 3)", "rule")]
    [InlineData("halcyon.lsystem('')", "axiom")]
    [InlineData("halcyon.lsystem('A', 'AB=C')", "one symbol")]
    [InlineData("halcyon.lsystem('A', 'A=AAAAAA', 20)", "halcyon.lsystem")]
    [InlineData("halcyon.automaton('a', 9, 3)", "argument 1 must be a whole number.")]
    [InlineData("halcyon.terrain('a', 9)", "argument 1 must be a whole number.")]
    [InlineData("halcyon.calc('1 / 0')", "division by zero")]
    [InlineData("halcyon.calc(1)", "halcyon.calc: argument 1 must be a string.")]
    [InlineData("halcyon.ladder('a', 'cat', 'dog')", "no ladder")]
    [InlineData("halcyon.markdown('x', 'pdf')", "unknown format 'pdf'")]
    [InlineData("halcyon.digest('x', 0)", "count")]
    [InlineData("halcyon.cards(11, 5)", "need 55 cards")]
    [InlineData("halcyon.sandpile(4, 1)", "odd number")]
    [InlineData("halcyon.bracket('only')", "2 to 64 entrants")]
    [InlineData("halcyon.sequence('nonsense')", "unknown SequenceKind 'nonsense'")]
    [InlineData("halcyon.queens(3)", "no such solution")]
    [InlineData("halcyon.lightsout('#.')", "square")]
    [InlineData("halcyon.fit('1 1')", "at least 2 points")]
    [InlineData("halcyon.scatter('')", "no points")]
    [InlineData("halcyon.integral('x', 3, 1)", "range must run")]
    [InlineData("halcyon.filter('1 2', 'blur')", "unknown FilterMethod 'blur'")]
    [InlineData("halcyon.filter('1 x')", "not a number")]
    [InlineData("halcyon.filter('5', 'difference')", "too short")]
    [InlineData("halcyon.autocorrelate('3 3 3 3 3')", "constant")]
    [InlineData("halcyon.autocorrelate('1 2 3')", "4 to 20000")]
    [InlineData("halcyon.signal('')", "at least one tone")]
    [InlineData("halcyon.signal('x')", "not a tone")]
    [InlineData("halcyon.spectrum('1 2 3')", "4 to 4096")]
    [InlineData("halcyon.spectrum('1 2 3 4', 1, 1, 'blob')", "unknown SpectrumWindow 'blob'")]
    [InlineData("halcyon.ode('y +', 1, 1)", "ends too soon")]
    [InlineData("halcyon.ode('y', 1)", "argument 3")]
    [InlineData("halcyon.ode('y', 1, 1, 0, 10, 'midpoint')", "unknown OdeMethod 'midpoint'")]
    [InlineData("halcyon.lorenz(10, 'ab')", "unknown LorenzPlane 'ab'")]
    [InlineData("halcyon.logistic(3, 2)", "to")]
    [InlineData("halcyon.logistic_period(5)", "rate")]
    [InlineData("halcyon.ant('RX')", "rule")]
    [InlineData("halcyon.newton(1)", "degree")]
    [InlineData("halcyon.percentile('1 2 3', 101)", "share must be")]
    [InlineData("halcyon.percentile_rank('', 1)", "number")]
    [InlineData("halcyon.boxcox('1 -2 3')", "must be positive")]
    [InlineData("halcyon.boxcox('1 2 3', 9)", "exponent must be")]
    [InlineData("halcyon.qq('1 2')", "at least 3")]
    [InlineData("halcyon.qq_straightness('3 3 3')", "all equal")]
    [InlineData("halcyon.pairwise('1 2 3')", "between 2 and")]
    [InlineData("halcyon.pairwise('1 2\\n3 4', 'bogus')", "unknown CorrectionMethod")]
    [InlineData("halcyon.kruskal('1 2 3')", "at least 2 groups")]
    [InlineData("halcyon.kruskal('1 2\\n3 4', 'bogus')", "statistic must be")]
    [InlineData("halcyon.power(0)", "effect other than 0")]
    [InlineData("halcyon.power(0.5, 0.05, 0.01)", "between alpha and 1")]
    [InlineData("halcyon.normtest('1 2 3')", "at least 8")]
    [InlineData("halcyon.normtest('1 2 3 4 5 6 7 8', 'bogus')", "statistic must be")]
    [InlineData("halcyon.multitest('0.5 2')", "between 0 and 1")]
    [InlineData("halcyon.multitest('0.5', 'bogus')", "unknown CorrectionMethod")]
    [InlineData("halcyon.permtest('1 2 3')", "Give 2")]
    [InlineData("halcyon.permtest('1 2\\n3 4', 1000, 1, 'bogus')", "statistic must be")]
    [InlineData("halcyon.ranktest('1 2 3')", "Give 2")]
    [InlineData("halcyon.ranktest('1 2\\n3 4', 'bogus')", "statistic must be")]
    [InlineData("halcyon.ttest('1 2 3\\n4 5 6', 'bogus')", "test must be")]
    [InlineData("halcyon.ttest('1 2 3\\n4 5 6', 'welch', 'bogus')", "statistic must be")]
    [InlineData("halcyon.ttest('1 2 3', 'welch')", "Give 2")]
    [InlineData("halcyon.kde('5', 1)", "at least 2")]
    [InlineData("halcyon.kde('2 2 2', 1)", "bandwidth")]
    [InlineData("halcyon.regress('2 1\\n4 2\\n5 3', 'bogus')", "statistic must be")]
    [InlineData("halcyon.regress_predict('2 1\\n4 2\\n5 3\\n4 4', '1 2')", "predictor values")]
    [InlineData("halcyon.chisq_p('0 0\\n3 4')", "all zero")]
    [InlineData("halcyon.chisq_cdf(1, 0)", "degrees")]
    [InlineData("halcyon.trend('1 2 3 4', 'mean')", "p, slope, tau or z")]
    [InlineData("halcyon.trend('1 2 3')", "Give 4")]
    [InlineData("halcyon.bayes(0.5, 0.9, 0.9, 'maybe')", "positive or negative")]
    [InlineData("halcyon.bayes(2, 0.9, 0.9)", "probability")]
    [InlineData("halcyon.lp('max 1 2\\n1 <= 3')", "coefficients")]
    [InlineData("halcyon.assign('1 2\\n3')", "expected 2 values")]
    [InlineData("halcyon.critical('a 1 : b\\nb 1 : a')", "cycle")]
    [InlineData("halcyon.critical_slack('a 1', 'zzz')", "no task")]
    [InlineData("halcyon.rate('ann ann')", "themself")]
    [InlineData("halcyon.simhash('a b', 9)", "shingle")]
    [InlineData("halcyon.interpolate('0 0\\n1 1', 5)", "outside")]
    [InlineData("halcyon.density('1 2', 0)", "radius")]
    [InlineData("halcyon.knn('1 2 a\\n3 4 b', 0, 0, 5)", "k")]
    [InlineData("halcyon.histogram('1 2', 0)", "bins")]
    [InlineData("halcyon.forecast('1 2')", "Give 3")]
    [InlineData("halcyon.outliers('1 2 3 4', 'grubbs')", "unknown OutlierMethod")]
    [InlineData("halcyon.correlate('1 2\\n2 3\\n3 5', 'kendall')", "pearson or spearman")]
    [InlineData("halcyon.changepoints('1 2')", "at least")]
    [InlineData("halcyon.anova_p('1 2 3')", "two groups")]
    [InlineData("halcyon.sampsize(0, 0.2)", "baseline")]
    [InlineData("halcyon.normal_quantile(1)", "probability")]
    [InlineData("halcyon.abtest_p(11, 10, 1, 10)", "less than or equal")]
    [InlineData("halcyon.abtest_p(1.5, 10, 1, 10)", "whole number")]
    [InlineData("halcyon.id3_predict('w,out\\nsun,go', 'a b')", "one per feature")]
    [InlineData("halcyon.id3('w,out')", "training row")]
    [InlineData("halcyon.separate('1 2 a\\n3 4 a')", "two labels")]
    [InlineData("halcyon.separate('1 2 a\\n3 4 b', 'svm')", "unknown LinearLearner")]
    [InlineData("halcyon.viterbi('start A : 1', 'x')", "emits nothing")]
    [InlineData("halcyon.pca_share('1 2\\n3 5', 3)", "component must be")]
    [InlineData("halcyon.pca('1 2')", "two rows")]
    [InlineData("halcyon.chain_walk('a -> b', 'z')", "no node 'z'")]
    [InlineData("halcyon.classify('only: one label', 'x')", "two labels")]
    [InlineData("halcyon.bandit_regret('0.5 0.6', 'bogus')", "unknown strategy")]
    [InlineData("halcyon.bandit('0.5')", "arms")]
    [InlineData("halcyon.match('a: x')", "two groups")]
    [InlineData("halcyon.cluster('1 2 3')", "two numbers")]
    [InlineData("halcyon.queue_wait(0)", "arrivalRate")]
    [InlineData("halcyon.kuramoto(-1)", "coupling")]
    [InlineData("halcyon.heat(2)", "size")]
    [InlineData("halcyon.heat(10, 0)", "spots")]
    [InlineData("halcyon.heat(10, 1, 5, 'warm')", "unknown PlateEdge 'warm'")]
    [InlineData("halcyon.percolate(2)", "size")]
    [InlineData("halcyon.percolate_chance(10, 0.5, 0)", "trials")]
    [InlineData("halcyon.walk(0)", "steps")]
    [InlineData("halcyon.walk_spread(10, 0)", "walks")]
    [InlineData("halcyon.ising(2)", "size")]
    [InlineData("halcyon.ising(10, 0)", "temperature")]
    [InlineData("halcyon.schelling(10, 0.99)", "vacancy")]
    [InlineData("halcyon.schelling_segregation(10, 0.1, 2)", "tolerance")]
    [InlineData("halcyon.bezier('0,0')", "control points")]
    [InlineData("halcyon.bezier('0,0 oops')", "not a point")]
    [InlineData("halcyon.orbit(0)", "planets")]
    [InlineData("halcyon.flock(1)", "boids")]
    [InlineData("halcyon.pendulum(1, 1, 0)", "seconds")]
    [InlineData("halcyon.epidemic(0, 0.1)", "beta")]
    [InlineData("halcyon.integral('x', 'oops', 1)", "argument 2")]
    [InlineData("halcyon.derivative('x')", "argument 2 must be a number")]
    [InlineData("halcyon.plot('')", "1 to 5 functions")]
    [InlineData("halcyon.truth('a and')", "ends too soon")]
    [InlineData("halcyon.sat('a', 'enumerate')", "unknown mode 'enumerate'")]
    [InlineData("halcyon.tfidf('...')", "words")]
    [InlineData("halcyon.dla(2, 2)", "width")]
    [InlineData("halcyon.chaos(2)", "sides")]
    [InlineData("halcyon.mastermind('ABZ')", "letters from A to F")]
    [InlineData("halcyon.turing('a _ -> _ R a', '', 5)", "did not halt")]
    [InlineData("halcyon.voronoi(2, 2)", "width")]
    [InlineData("halcyon.slide('1 2 3')", "tiles")]
    [InlineData("halcyon.roundrobin('only')", "needs 2 to 64 entrants")]
    [InlineData("halcyon.graph('a -> b\\nb -> a')", "cycle")]
    [InlineData("halcyon.graph('a -> b', 'path', 'a', 'z')", "no node 'z'")]
    [InlineData("halcyon.graph('a -> b', 'tour')", "unknown mode 'tour'")]
    [InlineData("halcyon.elect('A > A')", "ranked twice")]
    [InlineData("halcyon.elect('A', 'dictator')", "unknown method 'dictator'")]
    [InlineData("halcyon.matrix('1 2\\n2 4', 'inverse')", "singular")]
    [InlineData("halcyon.matrix('1', 'eigen')", "unknown operation 'eigen'")]
    [InlineData("halcyon.huffman('')", "no text")]
    [InlineData("halcyon.hanoi(0)", "disks")]
    [InlineData("halcyon.knight(4)", "no knight's tour")]
    [InlineData("halcyon.kwic('a', 'two words')", "whitespace")]
    [InlineData("halcyon.align('a')", "argument 2")]
    [InlineData("halcyon.factor(1)", "number")]
    [InlineData("halcyon.factor('x')", "argument 1")]
    [InlineData("halcyon.palindrome('abc', 0)", "minimumLetters")]
    [InlineData("halcyon.base('zz', 10)", "not a digit")]
    [InlineData("halcyon.base('1', 99)", "numberBase")]
    [InlineData("halcyon.digits('tau')", "Unknown constant")]
    [InlineData("halcyon.digits('pi', 0)", "decimals")]
    [InlineData("halcyon.digit_find('pi', '')", "pattern")]
    [InlineData("halcyon.coins(5, 'x')", "not a coin value")]
    [InlineData("halcyon.coins(5, '0')", "positive coin values")]
    [InlineData("halcyon.coin_ways(-1)", "amount")]
    [InlineData("halcyon.gcd(0, 5)", "halcyon.gcd:")]
    [InlineData("halcyon.lcm('x', 2)", "argument 1")]
    [InlineData("halcyon.josephus(0, 3)", "halcyon.josephus:")]
    [InlineData("halcyon.cfrac('abc')", "halcyon.cfrac:")]
    [InlineData("halcyon.egyptian('0')", "halcyon.egyptian:")]
    [InlineData("halcyon.aliquot(0)", "halcyon.aliquot:")]
    [InlineData("halcyon.pell(4)", "halcyon.pell:")]
    [InlineData("halcyon.gray(-1)", "halcyon.gray:")]
    [InlineData("halcyon.zeckendorf(0)", "halcyon.zeckendorf:")]
    [InlineData("halcyon.stirling(201)", "halcyon.stirling:")]
    [InlineData("halcyon.bell(-1)", "halcyon.bell:")]
    [InlineData("halcyon.dyck(3, 0)", "halcyon.dyck:")]
    [InlineData("halcyon.dyck_at(3, 5)", "halcyon.dyck_at:")]
    [InlineData("halcyon.bwt('')", "halcyon.bwt:")]
    [InlineData("halcyon.bwt('nocolon', true)", "halcyon.bwt:")]
    [InlineData("halcyon.mtf('999', true)", "halcyon.mtf:")]
    [InlineData("halcyon.lzw('x', true)", "halcyon.lzw:")]
    [InlineData("halcyon.lzw('999', true)", "halcyon.lzw:")]
    [InlineData("halcyon.hamming('abc', true)", "halcyon.hamming:")]
    [InlineData("halcyon.hamming('a', false, 99)", "halcyon.hamming:")]
    [InlineData("halcyon.crc('x', 'crc64')", "halcyon.crc:")]
    [InlineData("halcyon.checkdigit('12a')", "halcyon.checkdigit:")]
    [InlineData("halcyon.checkdigit('12', 'isbn13')", "halcyon.checkdigit:")]
    [InlineData("halcyon.check_valid('7')", "halcyon.check_valid:")]
    [InlineData("halcyon.prng('mersenne')", "halcyon.prng:")]
    [InlineData("halcyon.prng('pcg32', 1, 0)", "halcyon.prng:")]
    [InlineData("halcyon.trie('a b', 'a', 0)", "halcyon.trie:")]
    [InlineData("halcyon.soundex('1234')", "halcyon.soundex:")]
    [InlineData("halcyon.soundex('x', 'metaphone')", "halcyon.soundex:")]
    [InlineData("halcyon.montecarlo('roulette')", "halcyon.montecarlo:")]
    [InlineData("halcyon.montecarlo('pi', 0)", "halcyon.montecarlo:")]
    [InlineData("halcyon.montecarlo('birthday', 10, 1, 1)", "halcyon.montecarlo:")]
    [InlineData("halcyon.bloom('a b', 'a', 0)", "halcyon.bloom:")]
    [InlineData("halcyon.partitions(-1)", "halcyon.partitions:")]
    [InlineData("halcyon.partitions(5, 5, false, 0)", "halcyon.partitions:")]
    [InlineData("halcyon.partition_count(2000)", "halcyon.partition_count:")]
    [InlineData("halcyon.permute('a b', 3)", "halcyon.permute:")]
    [InlineData("halcyon.permute('a b', 1, false, 0)", "limit")]
    [InlineData("halcyon.magic(2)", "halcyon.magic:")]
    [InlineData("halcyon.subset('1 x', 1)", "not a positive whole number")]
    [InlineData("halcyon.subset('1', 1, 0)", "limit")]
    [InlineData("halcyon.lcs('a')", "argument 2")]
    [InlineData("halcyon.lcs(string.rep('a', 2001), 'a')", "at most")]
    [InlineData("halcyon.knapsack('a:0:1', 5)", "not an item")]
    [InlineData("halcyon.knapsack('a:1:1', -1)", "halcyon.knapsack:")]
    [InlineData("halcyon.tsp('a:x:1')", "not a point")]
    [InlineData("halcyon.tsp('')", "points")]
    [InlineData("halcyon.sorting('1 x')", "not a whole number")]
    [InlineData("halcyon.sorting('1 2', 'quick')", "unknown algorithm")]
    [InlineData("halcyon.sorting('')", "values")]
    [InlineData("halcyon.tictactoe('XXX......')", "X moves first")]
    [InlineData("halcyon.tictactoe('XO')", "nine squares")]
    [InlineData("halcyon.nim('1 x')", "not a heap size")]
    [InlineData("halcyon.nim('-1')", "not a heap size")]
    [InlineData("halcyon.hull('1:x')", "not a point")]
    [InlineData("halcyon.hull('')", "points")]
    [InlineData("halcyon.crt('1:0')", "not a congruence")]
    [InlineData("halcyon.crt('')", "congruences")]
    [InlineData("halcyon.modpow(2, 3)", "needs a base")]
    [InlineData("halcyon.modpow(2, 3, 0)", "halcyon.modpow:")]
    [InlineData("halcyon.modpow('x', 3, 5)", "non-negative whole number")]
    [InlineData("halcyon.rsa(60, 53)", "not a prime")]
    [InlineData("halcyon.rsa(61, 61)", "different")]
    [InlineData("halcyon.rsa(61, 53, 17, 99999)", "halcyon.rsa:")]
    [InlineData("halcyon.is_prime('x')", "non-negative whole number")]
    [InlineData("halcyon.is_prime('3317044064679887385961981')", "halcyon.is_prime:")]
    [InlineData("halcyon.next_prime('3317044064679887385961980')", "beyond")]
    [InlineData("halcyon.ulam(2)", "halcyon.ulam:")]
    [InlineData("halcyon.ulam(5, 0)", "halcyon.ulam:")]
    [InlineData("halcyon.bingo(0)", "cards")]
    [InlineData("halcyon.barcode('a_b')", "cannot be written")]
    [InlineData("halcyon.barcode_read('## ##')", "Code 39")]
    [InlineData("halcyon.nonogram_solve('nope')", "Expected column clues")]
    [InlineData("halcyon.minesweeper(2, 9, 1)", "width")]
    [InlineData("halcyon.cryptogram('abc', 'ABC')", "26 letters")]
    [InlineData("halcyon.readability('123')", "no words")]
    [InlineData("halcyon.odds('nonsense')", "Expected")]
    [InlineData("halcyon.life_fate('')", "no rows")]
    [InlineData("halcyon.maze_solve('# #\\n###\\n# #')", "no way")]
    [InlineData("halcyon.maze_solve('###')", "gaps")]
    [InlineData("halcyon.sudoku_solve('123')", "81 cells")]
    [InlineData("halcyon.sequence('primes', 0)", "count")]
    [InlineData("halcyon.brainfuck('[')", "Unmatched")]
    [InlineData("halcyon.brainfuck('+[]', '', 100)", "steps")]
    [InlineData("halcyon.wordle('a', 'bad')", "must look like crane=bybbg")]
    [InlineData("halcyon.boggle('abc', 'a')", "square number")]
    [InlineData("halcyon.crack('abc', 'rot47')", "unknown method 'rot47'")]
    [InlineData("halcyon.crack('123', 'vigenere')", "no letters")]
    [InlineData("halcyon.spell('a', 'b', -1)", "suggestionCount")]
    [InlineData("halcyon.greeting('klingon')", "unknown language 'klingon'.")]
    public void TheHostFunctions_RefuseBadArguments(string code, string message)
    {
        var (exit, _, error) = Run(["-e", code]);

        Assert.Equal(ExitCode.Failure, exit);
        Assert.Contains(message, error);
    }

    [Theory]
    [InlineData("")]
    [InlineData("a.lua b.lua")]
    [InlineData("-e x a.lua")]
    [InlineData("--bogus")]
    public void BadArguments_AreRefusedWithTheUsage(string spaced)
    {
        var (code, _, error) = Run(spaced.Split(' ', StringSplitOptions.RemoveEmptyEntries));

        Assert.Equal(SubcommandCatalog.UsageError, code);
        Assert.Contains("Usage: halcyon lua", error);
    }

    [Fact]
    public void ItDescribesItself()
    {
        var command = new LuaSubcommand();

        Assert.Equal("lua", command.Name);
        Assert.NotEmpty(command.Summary);
    }
}
