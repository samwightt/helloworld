# Halcyon

A small C# command-line application for generating text. Its original command prints greetings; subcommands
(`halcyon lorem`, `halcyon markov`, `halcyon pattern`, `halcyon banner`, `halcyon cipher`, `halcyon cryptogram`, `halcyon barcode`, `halcyon barcode-read`, `halcyon madlib`, `halcyon stats`, `halcyon table`, `halcyon lines`, `halcyon wordsearch`, `halcyon maze`, `halcyon maze-solve`, `halcyon diff`, `halcyon template`, `halcyon grammar`, `halcyon chart`, `halcyon sudoku`, `halcyon sudoku-solve`, `halcyon replace`, `halcyon life`, `halcyon life-fate`, `halcyon calendar`, `halcyon dice`, `halcyon odds`, `halcyon tree`, `halcyon pipe`, `halcyon json`, `halcyon mandelbrot`, `halcyon acrostic`, `halcyon columns`, `halcyon pascal`, `halcyon uuid`, `halcyon scramble`, `halcyon wrap`, `halcyon codec`, `halcyon frame`, `halcyon spiral`, `halcyon rotate`, `halcyon typo`, `halcyon rle`, `halcyon bwt`, `halcyon mtf`, `halcyon lzw`, `halcyon hamming`, `halcyon cron`, `halcyon grep`, `halcyon inspect`, `halcyon hash`, `halcyon crc`, `halcyon bloom`, `halcyon trie`, `halcyon soundex`, `halcyon tfidf`, `halcyon fit`, `halcyon interpolate`, `halcyon spectrum`, `halcyon filter`, `halcyon entropy`, `halcyon autocorrelate`, `halcyon changepoint`, `halcyon survival`, `halcyon anova`, `halcyon correlate`, `halcyon forecast`, `halcyon outliers`, `halcyon bootstrap`, `halcyon histogram`, `halcyon freq`, `halcyon paint`, `halcyon anagram`, `halcyon haiku`, `halcyon calc`, `halcyon lp`, `halcyon truth`, `halcyon plot`, `halcyon numeric`, `halcyon ode`, `halcyon bezier`, `halcyon signal`, `halcyon rpn`, `halcyon terrain`, `halcyon voronoi`, `halcyon dla`, `halcyon chaos`, `halcyon lorenz`, `halcyon logistic`, `halcyon epidemic`, `halcyon orbit`, `halcyon flock`, `halcyon pendulum`, `halcyon ising`, `halcyon kuramoto`, `halcyon ant`, `halcyon newton`, `halcyon queue`, `halcyon cluster`, `halcyon density`, `halcyon classify`, `halcyon chain`, `halcyon viterbi`, `halcyon separate`, `halcyon knn`, `halcyon id3`, `halcyon abtest`, `halcyon sampsize`, `halcyon pca`, `halcyon match`, `halcyon bandit`, `halcyon schelling`, `halcyon percolate`, `halcyon walk`, `halcyon heat`, `halcyon morphogen`, `halcyon automaton`, `halcyon lsystem`, `halcyon ulam`, `halcyon passphrase`, `halcyon digest`, `halcyon bracket`, `halcyon cards`, `halcyon bingo`, `halcyon sandpile`, `halcyon montecarlo`, `halcyon nonogram`, `halcyon nonogram-solve`, `halcyon queens`, `halcyon minesweeper`, `halcyon hanoi`, `halcyon lightsout`, `halcyon slide`, `halcyon peg`, `halcyon mastermind`, `halcyon magic`, `halcyon nim`, `halcyon tictactoe`, `halcyon knight`, `halcyon fuzzy`, `halcyon simhash`, `halcyon kwic`, `halcyon compare`, `halcyon readability`, `halcyon palindrome`, `halcyon align`, `halcyon ladder`, `halcyon roundrobin`, `halcyon markdown`, `halcyon boggle`, `halcyon wordle`, `halcyon spell`, `halcyon crack`, `halcyon huffman`, `halcyon graph`, `halcyon matrix`, `halcyon elect`, `halcyon rate`, `halcyon critical`, `halcyon assign`, `halcyon brainfuck`, `halcyon turing`, `halcyon sequence`, `halcyon base`, `halcyon factor`, `halcyon prime`, `halcyon digits`, `halcyon coins`, `halcyon gcd`, `halcyon crt`, `halcyon modpow`, `halcyon rsa`, `halcyon josephus`, `halcyon sat`, `halcyon cfrac`, `halcyon aliquot`, `halcyon pell`, `halcyon partition`, `halcyon stirling`, `halcyon dyck`, `halcyon gray`, `halcyon zeckendorf`, `halcyon checkdigit`, `halcyon prng`, `halcyon permute`, `halcyon lcs`, `halcyon subset`, `halcyon knapsack`, `halcyon tsp`, `halcyon hull`, `halcyon sorting`, `halcyon lua`) generate other kinds of text.

## Running

You need the [.NET SDK](https://dotnet.microsoft.com/download) 10.0 (the exact
version is pinned in `mise.toml`; if you use [mise](https://mise.jdx.dev/),
`mise install` sets it up for you).

```sh
dotnet run --project src/Halcyon
```

## What it does

### Subcommands

`halcyon <subcommand> ...` runs a command of its own with its own options; a wrong argument prints that
subcommand's usage on standard error and exits with code 2.

- `halcyon lorem [--words <n> | --sentences <n> | --paragraphs <n>] [--seed <n>] [--wrap <width>] [--case <case>]` writes
  placeholder ("lorem ipsum") text: one paragraph by default, up to 10000 words, sentences or paragraphs. The same
  `--seed` always gives the same text; `--wrap` breaks lines at a width from 8 to 1000 (blank lines between paragraphs are
  kept); `--case` rewrites the letter case with any of the `--case` choices of the greeting command (`halcyon lorem --words 5 --case title`).
- `halcyon markov [<file> | -] [--words <n>] [--order <n>] [--seed <n>] [--wrap <width>]` learns from sample text (a file,
  or standard input) and writes new text in its style: a word-level Markov chain whose `--order` (1 to 5, default 2) is how
  many words of context decide the next one, `--words` how many to write (default 50, up to 100000), and `--seed` makes
  the result repeatable. `cat essay.txt | halcyon markov --words 80 --wrap 60`. It pipes into the other subcommands too.
- `halcyon pattern <pattern> [--count <n>] [--seed <n>] [--unique]` writes lines made from a pattern of literal text and
  random generators: `{word}` (a lorem word), `{int:1-99}` (a whole number in a range), `{pick:a|b|c}` (one of the
  choices), `{hex:8}` (hexadecimal digits) and `{alpha:5}` (lower-case letters); `{{` and `}}` are literal braces.
  `--count` writes up to 100000 lines, `--seed` makes them repeatable and `--unique` makes every line different (it fails
  with exit code 1 when the pattern cannot make enough different lines).
  `halcyon pattern 'user-{alpha:4}-{int:10-99}@{pick:example|test}.com' --count 3`
- `halcyon banner (<text>... | -) [--fill <char>] [--spacing <n>] [--width <columns>]` draws text as big block letters,
  five rows tall: letters (either case), digits, spaces and `!` `?` `.` `-`. `--fill` picks the drawing character
  (default `#`), `--spacing` the blank columns between letters (0 to 10, default 1), and `--width` wraps whole words onto
  further rows, separated by a blank line, so none is wider than that many columns (a single longer word is not split).
  With `-` it draws each line of standard input. `halcyon banner hi --fill '*'`
- `halcyon cipher <method> (<text>... | -) [--shift <n>] [--key <word>] [--decode]` encodes text with a classic cipher, or
  decodes it with `--decode`: `caesar` (rotates letters by `--shift`, default 3), `rot13`, `atbash` (mirrors the
  alphabet), `vigenere` (needs `--key <letters>`) and `morse` (dots and dashes, ` / ` between words). Case and
  non-letters are kept by the letter ciphers; with `-` the text is read from standard input, so it pipes after other
  subcommands: `halcyon lorem --words 5 | halcyon cipher rot13 -`.
- `halcyon madlib (<story> | -) [--set <label>=<word>]... [--count <n>] [--seed <n>]` fills the blanks of a story with
  random words. A blank is `{kind}` with a kind of `noun`, `verb`, `adjective`, `adverb`, `animal`, `color`, `place` or
  `name`; `{kind:label}` makes every blank with that label the same word, and `--set label=word` picks the word
  yourself (a label the story does not use is an error). `--count` writes up to 1000 stories and `--seed` makes them
  repeatable. `halcyon madlib 'The {adjective} {animal:pet} {verb}s; {name:who} loves the {animal:pet}.' --set who=Ada`
- `halcyon stats [<file> | -] [--top <n>] [--min-length <n>] [--format text|json]` measures text from a file or standard
  input: lines, words, unique words, sentences, characters, average and longest word, reading time (at 200 words a
  minute) and the `--top` most used words (default 5, 0 for none; `--min-length` skips short words such as "the"). It reads
  what the generators write: `halcyon markov essay.txt --words 200 | halcyon stats --top 10`. `--format json` prints one
  JSON object for other programs.
- `halcyon table [<file> | -] [--delimiter <char|tab>] [--style plain|markdown|box] [--align left|right|center] [--no-header]`
  turns CSV or TSV text (quoted fields, doubled quotes and line breaks inside quotes are understood) into an aligned
  table. The first row is the header unless `--no-header`; `--style markdown` writes a GitHub table, `--style box` draws
  borders. Pipe it: `printf 'a,b\n1,2\n' | halcyon table --style box`.
- `halcyon lines [<file> | -] [--unique] [--sort] [--reverse] [--shuffle [--seed <n>]] [--take <n>] [--number]` reshapes
  the lines of a file or standard input. The steps always run in that order (drop repeats, sort ignoring case, reverse,
  seeded shuffle, keep the first n, number), so `halcyon pattern '{word}' --count 50 | halcyon lines --unique --sort
  --take 10 --number` works as a pipeline. `--seed` needs `--shuffle`.
- `halcyon wordsearch <word>... [--size <n>] [--seed <n>] [--answers]` hides the words (letters A-Z only) in a square
  grid, in any of eight directions and sometimes sharing letters, fills the rest with random letters and prints the
  puzzle with its word list; `--answers` adds the key with everything else dotted out. The grid is 10 wide or the longest
  word plus 2 unless `--size` (3 to 40) says otherwise; the same `--seed` makes the same puzzle.
- `halcyon maze [--width <cells>] [--height <cells>] [--seed <n>] [--solve]` draws a random maze in text (`#` walls,
  an entrance in the top wall and an exit in the bottom one; 12 by 8 cells unless told, 2 to 60 per side). The maze is
  perfect: one route links any two cells. `--solve` marks the route from entrance to exit with dots; the same `--seed`
  draws the same maze.
- `halcyon diff <file|-> <file|-> [--changes-only]` compares two texts line by line (at most 3000 lines each; one may
  be `-` for standard input) and prints every line marked `  ` (same), `- ` (only in the first) or `+ ` (only in the
  second); `--changes-only` hides the shared ones. Like the classic tool it exits with 0 when the texts match and 1 when
  they differ, so it works in scripts: `halcyon lorem --seed 1 | halcyon diff old.txt - --changes-only`. Unreadable
  files and bad arguments exit with 2.
- `halcyon template <file | -> [--set <name>=<value>]... [--data <csv>] [--separator <text>]` fills a template's
  `{name}` placeholders, or `{name|case}` to rewrite the value in any `--case` style (`{city|upper}`); `{{` and `}}` are
  literal braces. `--set` gives values; `--data` is a CSV file whose header row names the columns, and the template is
  filled once per row (a mail merge; `--set` supplies defaults the columns override, `--separator` goes between the
  results). Every placeholder needs a value, or the command refuses before writing anything:
  `halcyon template letter.txt --data people.csv --separator '----'`.
- `halcyon grammar <file | -> [--start <rule>] [--count <n>] [--seed <n>]` generates text from a grammar: one rule per
  line, `name: option | option | option`, where an option is literal text with `{other}` references to other rules
  (`{{` and `}}` are literal braces; blank lines and `#` comments are ignored). Generation starts at the first rule unless
  `--start` names another, picks an option at random and expands the references, so
  `story: {hero} finds the {thing}.` with a few `hero:`/`thing:` rules describes many sentences. A rule that expands
  itself without end stops with an error after 60 levels; the same `--seed` writes the same text.
- `halcyon chart [<file> | -] [--style bars|spark] [--width <columns>] [--fill <char>]` draws numbers as text. Each input
  line is a number or `label number` (the last word is the number; unlabelled points are numbered). `bars` (the default)
  writes one labelled bar per line, the largest spanning `--width` columns (1 to 200, default 40) built from `--fill`
  (default `#`), with the value after it; `spark` writes a one-line sparkline of block characters. Values must be zero
  or more: `printf 'mon 3\ntue 7\n' | halcyon chart`.
- `halcyon sudoku [--clues <n>] [--seed <n>] [--solution]` prints a 9x9 Sudoku puzzle that has exactly one solution
  (dots are empty cells). It keeps 30 given digits unless `--clues` (22 to 81) says otherwise; asking for very few may
  leave a few more, because a cell is only blanked while the solution stays unique. `--solution` adds the solved grid;
  the same `--seed` makes the same puzzle.
- `halcyon replace [<file> | -] --find <regex> [--with <text>] [--ignore-case] [--only-matching] [--count]` is regular
  expression find and replace over a file or standard input (.NET syntax; `^` and `$` match at every line). With `--with`
  it writes the text with every match replaced (`$1`, `${name}` and `$&` insert groups and the whole match);
  `--only-matching` lists just the matches, one per line (rewritten by `--with` when given), and `--count` prints how
  many there are. A pattern that takes over a second is abandoned with an error:
  `halcyon pattern '{word} {int:1900-2000}' --count 5 | halcyon replace --find '\d+' --with '<$&>'`.
- `halcyon life [<pattern-file> | -] [--width <n>] [--height <n>] [--density <percent>] [--seed <n>] [--generations <n>] [--frames]`
  runs Conway's Game of Life and prints the last generation (`#` live, `.` dead), or with `--frames` every generation
  separated by blank lines. The start is a pattern read from a file or standard input (`#`, `O` or `*` are live cells) or,
  without one, a random grid (`--width` and `--height` 3 to 100, default 30 by 15; `--density` 0 to 100 percent, default
  30; `--seed` makes it repeatable). `--generations` (0 to 1000, default 10) sets how many steps to run. The grid wraps
  around at its edges, so a pattern drawn near an edge continues on the other side (leave a few empty rows and columns around small patterns: on a tiny grid every cell touches every other): `printf '.....\n..#..\n..#..\n..#..\n.....\n' | halcyon life - --generations 1`.
- `halcyon calendar [YYYY-MM] [--week-start monday|sunday] [--mark <day>]...` draws a month as a text calendar: the
  current month unless one is named, weeks starting on Monday unless `--week-start sunday`, and every `--mark` day
  followed by a `*` (for example `halcyon calendar 2024-03 --mark 5 --mark 31`).
- `halcyon dice <expression>... [--count <n>] [--seed <n>] [--verbose]` rolls dice expressions: `2d6+3`, `d20`, `d%`
  (percentile), `4d6k3` (roll four, keep the highest three), `2d20kl1` (keep the lowest one) and sums such as
  `1d8+1d4-2` (up to 100 dice of 2 to 1000 sides, 20 terms). It prints one total per expression, `--count` times;
  `--verbose` shows every die (`4d6k3: [4, 3, ~1, 6] = 13`, `~` marking dropped dice). The same `--seed` rolls the same
  dice. An expression starting with `-` would look like an option, so write `0-1d4` instead of `-1d4`.
- `halcyon tree [<file> | -] [--paths] [--ascii]` draws an indented outline as a tree with branch lines, like the `tree`
  command: each non-blank line is a node nested under the closest earlier line indented less (a tab counts as four
  spaces; several top-level lines are fine). `--paths` reads a list of `/`-separated paths instead and merges shared
  prefixes (`find . -type f | halcyon tree --paths`); `--ascii` draws with `|--` and `` `-- ``. Up to 10000 nodes.
- `halcyon pipe "<subcommand> [args]" "<subcommand> [args]"...` runs subcommands as a pipeline in one invocation, with
  no shell needed: each stage is one quoted argument (shell-style quoting works inside it), a stage's output becomes
  the next stage's standard input, the first stage reads `pipe`'s own standard input and the last writes its output.
  The whole pipeline is checked before anything runs, and it stops at the first stage that fails, reporting which and
  with what exit code: `halcyon pipe "lorem --words 200 --seed 1" "markov - --words 40" "stats --top 3"`. A stage cannot
  itself be `pipe`.
- `halcyon json [<file> | -] [--path <path>] [--keys] [--compact] [--raw]` validates, pretty-prints and queries JSON
  (comments and trailing commas are tolerated). `--path` picks a value: `users[0].name`, `[2]`, `a.b`, or
  `["odd key"]` for names with unusual characters. `--keys` lists an object's property names or an array's positions,
  `--compact` writes one line and `--raw` writes strings without quotes. A missing step or invalid JSON exits with 1,
  a malformed path or option with 2: `halcyon pipe "stats words.txt --format json" "json --path words --raw"`.
- `halcyon mandelbrot [--width <n>] [--height <n>] [--real <x>] [--imaginary <y>] [--zoom <factor>] [--iterations <n>]`
  draws the Mandelbrot set in text, shaded from ` ` (escapes at once) to `@` (stays forever). The view is 70 by 24
  characters (4 to 300) centred on -0.5 + 0i and 3.5 units wide; `--real` and `--imaginary` move the centre, `--zoom`
  magnifies (0.1 to 1e12; try `--real -0.75 --imaginary 0.1 --zoom 20`) and `--iterations` (default 100, up to 10000)
  sharpens the edge at the cost of speed. Decimals are written with a dot.
- `halcyon acrostic <word> [<sample-file> | -] [--words <per line>] [--order <n>] [--seed <n>]` spells a word down the
  first letters of generated lines: one line per letter (other characters are skipped), each starting with that letter
  and continued, `--words` words long (default 5), from a Markov chain of the sample text (a file, `-` for standard
  input, or a built-in Latin sample, in which no word starts with `b`, `g`, `h`, `j`, `k`, `w`, `x`, `y` or `z`). `--order` sets the chain's context as in
  `halcyon markov`; a letter no word of the sample starts with is refused. Feed it your own writing:
  `halcyon acrostic HALCYON essay.txt --seed 3`.
- `halcyon columns [<file> | -] [--columns <n>] [--width <n>] [--gap <n>] [--divider <char>]` sets text in newspaper
  columns: it wraps the text to `--width` (8 or more, default 30), fills `--columns` (1 to 12, default 2) top to
  bottom and left to right as evenly as it can, and joins them side by side with `--gap` spaces (1 to 20, default 4),
  with `--divider` drawn in the middle of each gap. Paragraph breaks stay in the columns; a word longer than the
  width stretches only its own column: `halcyon pipe "lorem --paragraphs 3 --seed 1" "columns --columns 3 --divider |"`.
- `halcyon pascal [--rows <n>] [--mod <m>]` draws Pascal's triangle with the numbers centred (8 rows by default, up
  to 60, where the biggest entry still fits in 64 bits). With `--mod m` (2 to 1000) it instead marks each entry that
  is not divisible by `m` with `*`, up to 128 rows (32 by default): `halcyon pascal --mod 2` is the Sierpinski
  triangle, `--mod 3` a sparser cousin.
- `halcyon uuid [--count <n>] [--version 4|7|nil] [--seed <n>] [--upper] [--no-hyphens]` prints UUIDs (RFC 9562), one by
  default, up to 10000: version 4 (random, the default), version 7 (the current time in milliseconds first, so values
  sort in the order they were made) or the all-zero nil UUID. `--seed` makes the values reproducible (for fixtures and
  tests; leave it out for fresh ones), `--upper` writes capitals and `--no-hyphens` drops the dashes. These are not
  cryptographically secure: do not use them as secrets.
- `halcyon scramble [<file> | -] [--mode inner|letters|words] [--seed <n>]` mixes up the words of a text while spaces,
  punctuation, digits and line breaks stay exactly where they are (a word is a run of letters; accents stay on their
  letters). `inner` (the default) shuffles the middle letters of each word and keeps its first and last, which stays
  surprisingly readable; `letters` shuffles all of a word's letters; `words` shuffles the words among their places.
  The same `--seed` gives the same result: `halcyon pipe "lorem --sentences 3 --seed 1" "scramble --seed 4"`.
- `halcyon wrap [<file> | -] [--width <columns>] [--align left|right|center|justify]` reflows text to a width (default 72):
  words are packed greedily onto lines, blank lines separate paragraphs and are kept, and a word longer than the width
  keeps a line to itself. `--align` pads lines on the left (`right`, `center`) or spreads spaces between the words so
  every line but a paragraph's last fills the width (`justify`): `halcyon pipe "lorem --sentences 4 --seed 1" "wrap --width 30 --align justify"`.
- `halcyon codec [<file> | -] [--format base64|base64url|hex|binary|url] [--decode]` converts text to and from byte-level
  representations of its UTF-8 bytes (default `base64`): `hex` is lower-case, `binary` is eight digits per byte separated
  by spaces, `url` is percent-encoding. A trailing line break on the input is not encoded; `--decode` reverses the
  conversion (whitespace is ignored) and exits with code 2 when the input is not valid in the format:
  `halcyon pipe "lorem --words 3 --seed 1" "codec --format hex" "codec --format hex --decode"`.
- `halcyon frame [<file> | -] [--style ascii|single|double|round] [--padding <n>] [--title <text>]` draws a border
  around text (default `single` lines, padding 1, at most 20): `--title` is set into the top edge and widens the frame
  if needed. Pair it with `wrap` for neat boxes: `halcyon pipe "lorem --sentences 2 --seed 1" "wrap --width 30" "frame --style round --title Notes"`.
- `halcyon spiral [<file> | -] [--direction clockwise|anticlockwise] [--fill <char>]` winds the visible characters of a
  text (whitespace is skipped, accented letters stay whole) into a square spiral that starts at the top-left corner and
  turns inwards: clockwise (the default) heads right first, anticlockwise heads down first. A text that does not fill
  its square leaves the centre cells as the fill character (`.` by default): `halcyon spiral --fill " " notes.txt`.
- `halcyon rotate [<file> | -] [--turn 0|90|180|270] [--flip none|horizontal|vertical|both]` treats text as a block of
  characters (short lines are padded with spaces) and flips it, then turns it clockwise (default 90 degrees, no flip);
  trailing spaces are trimmed from the result. It suits the grid-shaped output of other subcommands:
  `halcyon pipe "maze --seed 3" "rotate --turn 180"`.
- `halcyon typo [<file> | -] [--rate <percent>] [--seed <n>]` adds believable typing mistakes: each ASCII letter goes
  wrong with the given chance (0-100, default 5) by being swapped with the letter after it, dropped, doubled, or replaced
  by a neighbouring key on a QWERTY keyboard (keeping its case). Everything else is left as typed. The same `--seed`
  gives the same mistakes, which makes it handy for testing spell-checkers: `halcyon pipe "lorem --sentences 2 --seed 1" "typo --rate 15 --seed 9"`.
- `halcyon rle [<file> | -] [--decode]` run-length encodes text: a run of two or more equal characters becomes its length
- `halcyon bwt [<file> | -] [--decode]` applies the Burrows–Wheeler transform to one line of text (up to 2000 characters), the reversible shuffle at the heart of bzip2 that gathers equal letters together: `echo banana | halcyon bwt` prints `3:nnbaaa` (the row holding the original text, then the transformed text), and `--decode` turns that back into `banana`. Pipe it into `halcyon rle` to see why it helps compression.
- `halcyon mtf [<file> | -] [--decode]` applies the move-to-front transform to the UTF-8 bytes of the input, replacing each byte by its position in a list that moves it to the front after use, so repeated letters become small numbers: `echo nnbaaa | halcyon mtf` prints `110 0 99 99 0 0`, and `--decode` (numbers from 0 to 255) reverses it. Chained after `bwt` it is the second stage of the bzip2 pipeline: `echo banana | halcyon bwt | halcyon mtf` (the `row:` prefix of `bwt` is encoded too, so strip it for the pure letters).
- `halcyon lzw [<file> | -] [--decode | --steps]` compresses text with Lempel–Ziv–Welch, the algorithm behind GIF and Unix `compress`: it reads the UTF-8 bytes while a dictionary of phrases grows, and writes one code per longest known phrase (`TOBEORNOTTOBEORTOBEORNOT` becomes `84 79 66 69 79 82 78 79 84 256 258 260 265 259 261 263`, sixteen codes for twenty-four letters). `--steps` shows each emitted code and the phrase the dictionary learned from it, and `--decode` decompresses a line of codes.
- `halcyon hamming [<file> | -] [--damage <words> [--seed <n>] | --decode]` encodes text with the Hamming(7,4) error-correcting code: every four data bits gain three parity bits, so each byte becomes two seven-bit words (`echo Hi | halcyon hamming` prints `1001100 1110000 1100110 0011001`). `--damage <n>` flips one bit in each of n different words (repeatably with `--seed`), and `--decode` finds and repairs any single wrong bit per word before turning the words back into text, reporting how many it repaired on standard error. `halcyon hamming --damage 4 | halcyon hamming --decode` shows noise being corrected.
  and the character (`aaabcc` is `3ab2c`), and `--decode` reverses it. Digits, backslashes and line breaks are written as
  `\1`, `\\`, `\n` and `\r`, so the encoded text is unambiguous and always one line. Malformed input (a count with no
  character, a zero count, a dangling backslash, or more than ten million decoded characters) exits with code 2.
  Great for pixel-art-like text such as `halcyon pipe "life --seed 3" "rle"`.
- `halcyon cron "<minute hour day-of-month month day-of-week>" [--count <n>] [--from "yyyy-MM-dd HH:mm"]` lists the next
  times a five-field cron schedule fires, one per line as `2026-03-02 09:15 Mon` (5 by default, up to 1000), starting
  after now or after `--from`. Fields accept `*`, numbers, ranges (`1-5`), lists (`1,3`) and steps (`*/15`, `10-30/5`);
  day-of-week is 0-7 (0 and 7 are Sunday) and, as in classic cron, a day matches if either restricted day field does.
  A schedule that never fires (31 February) prints nothing: `halcyon cron "*/15 9-17 * * 1-5" --count 8`.
- `halcyon grep <regex> [<file> | -] [--ignore-case] [--invert] [--number] [--count] [--context <n>]` keeps the lines
  that match a .NET regular expression: `--invert` keeps the others, `--context n` adds n lines before and after each hit
  (groups that are not adjacent are separated by `--`), `--number` prefixes line numbers (`3:` for a hit, `2-` for a
  context line) and `--count` prints only how many lines matched. Finding nothing is not an error (it prints nothing, or
  0), so it is safe in a pipeline: `halcyon pipe "lorem --sentences 20 --seed 1" "wrap --width 40" "grep --ignore-case --number the"`.
  A pattern that takes more than a second is abandoned with exit code 1; an invalid one exits with code 2.
- `halcyon inspect [<file> | -] [--limit <n>]` takes a text apart one Unicode character at a time, printing its code
  point, the character (controls, format characters and spaces are shown as escapes such as `\n` or `\u{200b}`, a space
  as `␣`), its Unicode category and its UTF-8 bytes: it tells look-alikes, invisible characters and encodings apart.
  At most `--limit` characters are listed (10000 by default, up to 100000), followed by a count of the rest:
  `echo "café" | halcyon inspect`.
- `halcyon hash [<file> | -] [--algorithm sha256|sha512|sha1|md5] [--per-line] [--upper]` prints a hexadecimal digest of
- `halcyon crc [<file> | -] [--algorithm crc32|crc32c|crc16-modbus|crc16-xmodem|crc8] [--per-line] [--upper]` prints a cyclic redundancy check, the cheap checksum used to catch accidental corruption in zip files, PNG images, Ethernet frames and Modbus links (`printf 123456789 | halcyon crc` gives the standard check value `cbf43926`). It is computed bit by bit from the algorithm's published parameters, so every preset reproduces its catalogue check value; `--per-line` checksums each line, and `--upper` prints capital letters.
- `halcyon bloom [<file> | -] [--bits <m>] [--hashes <k>] [--query <word>]...` pours the words of its input into a Bloom filter, the compact set that can say "definitely never added" or "probably added" but never forgets a word, and shows how it works: the bits drawn as rows of `#` and `.`, how many are set, the chance that a word never added looks present, and an answer for each `--query` word (case is ignored). Fewer bits or more words fill the filter and push the false-positive chance up, which is the trade-off the filter makes for its small size.
- `halcyon trie [<file> | -] [--complete <prefix> [--limit <n>]] [--ascii]` builds a trie, or prefix tree, from the whitespace-separated words of its input (lower-cased, duplicates ignored) and draws it with branch characters, so words that start alike visibly share their path and `•` marks where a word ends (`echo car cart cat | halcyon trie`). `--complete <prefix>` instead lists the words that start with the prefix in alphabetical order, up to `--limit` (default 20), and `--ascii` avoids box-drawing characters.
- `halcyon soundex [<file> | -] [--algorithm soundex|refined] [--group]` gives each word of its input a phonetic code, so words that sound alike get the same one: `Robert` and `Rupert` are both `R163`, `Ashcraft` is `A261`. `--group` instead collects the words of the input that share a code (`R163: Robert Rupert`, ignoring case), which is a quick way to find the spelling variants of a name, and `--algorithm refined` uses Refined Soundex, whose longer codes keep the vowel positions (`Braz` is `B1905`). Anything that is not an ASCII letter is ignored.
- `halcyon tfidf [<file> | -] [--by lines|paragraphs] [--top <n>] [--query <words>]` splits the input into documents (each line, or each blank-line-separated paragraph) and lists each one's most characteristic words by TF-IDF (term frequency times the smoothed inverse document frequency `ln((1+N)/(1+df))+1`), as `1: word (0.333), …`. With `--query` it instead ranks the documents by cosine similarity to the query words (`0.604  3: quantum physics of the cat`).
- `halcyon fit [<file> | -] [--degree <1-6>] [--digits <n>] [--at <x>]... [--residuals] [--plot]` fits a least-squares line (or polynomial, with `--degree`) to `x y` points, one per line (separated by spaces, commas, semicolons or tabs; `#` comments allowed), by solving the normal equations. It prints the equation (`y = 1.99x + 1.05`), then `R² = …, rmse = …, 5 points`; each `--at` adds a prediction (`f(6) = 12.99`) `--residuals` lists every point's error and `--plot` draws the points (`o`) with the fitted curve (`*`) on a text grid. It needs more points than the degree and at least two different x values.
- `halcyon interpolate [<file> | -] [--method linear|lagrange|spline|nearest] [--at <x>]... [--samples <n>] [--plot]` estimates values between known `x y` points (any order, distinct x): straight `linear` pieces, the single `lagrange` polynomial through every point (at most 25 points; it swings wildly between many), a smooth natural cubic `spline` (the default) or the `nearest` point. Each `--at x` prints `x y`; without one, `--samples` (default 11) evenly spaced values across the data are printed. `--plot` draws the points with the curve through them. Asking for an x outside the data exits 2: extrapolating is not offered, since every method guesses wildly there.
- `halcyon spectrum [<file> | -] [--rate <hz>] [--top <n>] [--window hann|none] [--chart]` finds the frequencies in a series of numbers (spaces, commas or lines, 4 to 4096 of them) with a discrete Fourier transform: it lists the strongest peaks with their frequency, true amplitude and phase (a Hann window, the default, keeps tones that do not fit a whole number of cycles from smearing across the spectrum, and the amplitudes are corrected for it), given the sampling `--rate` in hertz (default 1). `--chart` draws the whole spectrum as bars.
- `halcyon filter [<file> | -] [--method average|median|exponential|diff|sum|zscore|minmax] [--window <n>] [--alpha <0-1>] [--digits <n>]` tidies a series of numbers (spaces, commas or lines), printing one result per line: a trailing moving `average` or `median` over `--window` values (the median shrugs off single spikes), `exponential` smoothing with weight `--alpha` on the newest value, `diff` (differences between neighbours, one shorter), `sum` (running total, the inverse of `diff`), `zscore` (standard scores) or `minmax` (rescaled to 0..1). It sits in a pipeline with the number generators: `halcyon signal --tone 1 --noise 0.5 --samples 200 | halcyon filter --window 10 | halcyon fit`.
- `halcyon entropy [<file> | -] [--by characters|letters|words] [--order <0-4>]` measures the Shannon entropy of a text in bits per symbol, next to the most any text of that alphabet could need (log2 of the number of different symbols). Order 0 knows only how common each symbol is; order `k` also knows the previous `k` symbols, so predictable text scores much lower (English letters fall from about 4.2 bits at order 0 toward 2 at order 2). Higher orders read too low on short texts, where every context has been seen only once. `abababab` has entropy 1 at order 0 and 0 at order 1.
- `halcyon autocorrelate [<file> | -] [--max-lag <n>] [--chart]` correlates a series of numbers with itself shifted by each lag (0 up to `--max-lag`, by default half the series) and reports its period: the lag of the first clear peak after the correlation has first dropped below zero, or `no period found` for noise or a trend. `--chart` first draws every lag as a signed bar. It works through noise where the eye does not: `halcyon signal --tone 0.05 --noise 0.3 --samples 200 | halcyon autocorrelate` finds `period: 20 samples`. A constant series has nothing to correlate and exits 1.
- `halcyon changepoint [<file> | -] [--min-size <n>] [--sensitivity <x>]` finds where the level of a series of numbers shifts, by binary segmentation: it splits the series wherever that removes more squared error than the noise (estimated robustly from successive differences) would, and searches each half again. It prints each steady stretch as `first..last  mean  (n values)` and a summary such as `2 changes at 20, 45`. `--min-size` (default 3) is the shortest stretch allowed and `--sensitivity` (default 1) scales the evidence needed: lower finds more changes. Fewer than 6 values exits 2.
- `halcyon survival [<file> | -] [--chart]` estimates a Kaplan–Meier survival curve from one `time [event]` pair per line, where event is `1` (it happened, the default) or `0` (the subject was censored: it left the study without the event). It prints a row for every time an event happened (subjects at risk, events, estimated survival and its 95% interval by Greenwood's formula) and the median survival time, or `not reached`. `--chart` adds a bar per step. Input with no events exits 2.
- `halcyon anova [<file> | -] [--alpha <p>]` tests whether groups of numbers share a mean. Each line is one group (at least two groups of at least two numbers; `#` lines are ignored). It prints each group's size, mean and standard deviation, the one-way ANOVA F test with its p-value and the share of variance the grouping explains, and, for exactly two groups, Welch's unequal-variance t-test. The verdict compares the p-value (Welch's for two groups, otherwise ANOVA's) with `--alpha` (default 0.05).
- `halcyon correlate [<file> | -]` measures how strongly two columns move together, from one `x y` pair per line. It prints the Pearson (linear) and Spearman (rank, so monotonic curves count and outliers matter less) coefficients, each with its two-sided p-value and a strength word such as `strong positive`, a 95% interval for Pearson's r (Fisher's z, from 4 pairs), and the number of pairs. Fewer than 3 pairs, or a column that never changes, exits 2.
- `halcyon forecast [<file> | -] [--ahead <n>] [--period <n>] [--alpha <x>] [--beta <x>] [--gamma <x>]` extends a series of numbers with Holt–Winters exponential smoothing: a level and a trend, plus a repeating additive season when `--period` is given (the series then needs two whole seasons). The smoothing factors are searched for the lowest one-step-ahead error unless fixed with `--alpha`, `--beta` and `--gamma` (above 0, at most 1). It prints the chosen factors with the error, then `--ahead` (default 5) forecast values as `+1`, `+2`, and so on. A steady climb continues as a line, and a repeating wave continues as the wave: `halcyon signal --tone 0.05 --samples 100 | halcyon forecast --period 20`.
- `halcyon outliers [<file> | -] [--method tukey|zscore|mad] [--threshold <x>]` lists the values of a series that sit far from the rest, as `[index] value (score)`, then a count. `tukey` (the default) flags values beyond the quartiles by `--threshold` (default 1.5) interquartile ranges; `zscore` flags values more than `--threshold` (default 3) standard deviations from the mean; `mad` uses the median and median absolute deviation (`--threshold` default 3.5) so that the outliers cannot hide by inflating the spread. Fewer than 4 values exits 2.
- `halcyon bootstrap [<file> | -] [--stat mean|median|stddev] [--resamples <n>] [--level <p>] [--seed <n>] [--chart]` estimates how uncertain a statistic of a series is without assuming a distribution: it resamples the series with replacement `--resamples` times (default 5000), and prints the observed statistic, the percentile confidence interval at `--level` (default 0.95) and the standard error. `--chart` adds a ten-bin histogram of the resampled statistics. The same `--seed` always gives the same answer; fewer than 3 values exits 2.
- `halcyon histogram [<file> | -] [--bins <n>] [--width <n>]` counts a series of numbers into equal-width bins and draws a bar per bin (`low up to high`, the last bin closed at the maximum). Without `--bins` the count is chosen by the Freedman–Diaconis rule (Sturges' when the quartiles coincide), up to 60. It ends with `N values in M bins`; `halcyon signal --noise 1 --tone 0 | halcyon histogram` shows the bell of the noise.
  the UTF-8 bytes of a text, exactly as given (a trailing line break is part of it, so `echo hi | halcyon hash` matches
  `echo hi | sha256sum`). `--per-line` hashes each line on its own and prints `<digest>  <line>`; `--upper` writes capital
  hex digits. SHA-1 and MD5 are offered as checksums only, not for security:
  `halcyon pipe "lorem --words 3 --seed 1" "hash --algorithm md5"`.
- `halcyon freq [<file> | -] [--by words|letters|characters|lines|pairs] [--top <n>] [--ignore-case]` counts how often
  each item occurs and prints the most frequent first as `item count` lines (ties in alphabetical order; 10 items by
  default, up to 1000). `words` (the default) uses the same definition of a word as `stats`, `letters` and `characters`
  skip whitespace (`characters` keeps punctuation and digits), `lines` counts whole non-blank lines and `pairs` counts
  neighbouring letters inside words (the "th" of "the"). `--ignore-case` merges capitals into lower case. The output is
  what `chart` reads, so the two compose: `halcyon pipe "lorem --words 200 --seed 1" "freq --by letters --top 8" "chart"`.
- `halcyon paint [<file> | -] [--scheme rainbow|fire|ocean|forest] [--by characters|words|lines] [--strip]` colours text
  with a smooth sweep of 24-bit terminal colours from its first unit to its last (`--by` chooses how much shares a
  colour; whitespace and line breaks stay as they are). `--strip` does the opposite and removes colour codes, which is
  handy before `wc`, `grep` or a file. When the `NO_COLOR` environment variable is set the text passes through
  uncoloured: `halcyon banner HELLO | halcyon paint --scheme fire`.
- `halcyon anagram [<file> | -] [--of <letters> [--partial]] [--min-length <n>]` uses the words of its input as the
  dictionary (a word list such as `/usr/share/dict/words`, a book or a sentence all work). By default it prints each group
  of different words that are anagrams of each other on one line (`listen silent enlist`), biggest groups first. With
  `--of <letters>` it prints the words that use exactly those letters, or with `--partial` any words that can be made
  from them (longest first). Case, digits and punctuation are ignored, and words shorter than `--min-length` letters
  (2 by default) are skipped: `halcyon anagram dict.txt --of retinas`.
- `halcyon haiku [<file> | -] [--count <n>] [--seed <n>]` composes haiku from the words of its input: three lines of
  5, 7 and 5 syllables, each line built from random words whose syllables add up exactly (the count is an estimate from
  the spelling, so some words will scan differently when spoken). `--count` makes up to 100 poems separated by blank
  lines, and the same `--seed` gives the same poems. The input needs enough short words to make both line lengths, or
  the command exits with code 1: `halcyon pipe "lorem --paragraphs 2 --seed 1" "haiku --seed 7"`.
- `halcyon calc (--eval <expression> | [<file> | -]) [--precision <digits>]` evaluates arithmetic: the expression given
- `halcyon lp [<file> | -]` solves a linear program by the two-phase simplex method. The first line is `max` or `min` followed by the objective's weights; every other line is a constraint written as its weights, then `<=`, `>=` or `=`, then the limit; every variable is also at least zero. For example `max 3 2` with `1 1 <= 4` and `1 3 <= 6` prints `maximum 12`, `x1 = 4`, `x2 = 0`. A program with no solution reports `infeasible` and one whose objective can grow forever reports `unbounded`, both exiting 1; a malformed program exits 2.
- `halcyon truth [<file> | -] [--equivalent]` draws the truth table of logic expressions, one per line (`a and (b or not c) -> d`): `and`/`&`/`&&`, `or`/`|`/`||`, `xor`/`^`, `not`/`!`/`~`, `->`/`implies`, `<->`/`iff`, parentheses and the constants `true`/`false`, from loosest to tightest `iff`, `->` (right-associative), `or`, `xor`, `and`, `not`; up to 12 variables. Each table (`a b | result`, rows counting up in binary) ends with `tautology`, `contradiction` or `contingent (k of n rows true)`. With `--equivalent` and exactly two expressions it prints `equivalent`, or exits 1 naming an assignment where they differ (`a=0, b=1`).
- `halcyon plot <f(x)>... [--from <x>] [--to <x>] [--width <n>] [--height <n>] [--ymin <y>] [--ymax <y>]` plots up to five functions of `x` (arithmetic expressions as in `calc`, such as `sin(x)`, `x^2 - 2` or `sqrt(x) * ln(x + 1)`) on a character grid (x from -10 to 10, 61 by 21 cells by default). Axes are drawn with `|`, `-` and `+` when zero is in range, each function has its own mark (`*`, `o`, `+`, `x`, `#`), the y range fits the data unless `--ymin`/`--ymax` are given, points where a function is undefined (such as `sqrt` of a negative) are left blank, and a footer gives the ranges and a legend. Use `--` before a function that starts with a minus sign.
- `halcyon numeric <root|integral|derivative|min|max> <f(x)> [--from <x>] [--to <x>] [--at <x>] [--digits <n>]` does numerical calculus on an expression of `x` (the same expressions as `calc` and `plot`). `root` lists every sign-change root in the range (scanning 4000 points, then bisecting), `integral` integrates with adaptive Simpson's rule, `derivative --at <x>` differentiates by Richardson-extrapolated central differences, and `min`/`max` find the extremum in the range by golden-section search, printing `x = …, f(x) = …`. Limits may be expressions (`--to 2*pi`), the range is -10 to 10 by default and results show 10 significant digits unless `--digits` says otherwise. It exits 1 when `root` finds none.
- `halcyon ode <f(x,y)> [--from <x>] [--y0 <y>] [--to <x>] [--steps <n>] [--method euler|heun|rk4] [--digits <n>] [--all] [--plot]` solves the differential equation `dy/dx = f(x, y)` numerically, with `f` an expression in `x` and `y` (`y` is exponential growth, `x - y` a relaxing curve). It integrates from `--from` (0) with `y(from) = --y0` (1) to `--to` (1) in `--steps` equal steps (100) with Euler's method, Heun's method or the classic fourth-order Runge-Kutta method (the default), and prints `x y` rows (at most 21 evenly spaced ones unless `--all`); `--plot` draws the solution. Limits may be expressions (`--to pi`). A solution that blows up or leaves the function's domain exits 1.
- `halcyon bezier <x,y> <x,y> [<x,y> ...] [--width <n>] [--height <n>] [--samples <n>] [--at <0-1>]` draws the Bézier curve of 2 to 20 control points (de Casteljau's algorithm): the curve as `*`, the control polygon as `.` and the control points as `O`, with its degree and approximate length. `--at <t>` prints just the point at parameter `t`, and `--samples <n>` lists `n` evenly spaced points along the curve; put negative coordinates after `--`.
- `halcyon signal --tone <freq[:amp[:phase]]>... [--shape sine|square|saw|triangle] [--samples <n>] [--rate <hz>] [--offset <n>] [--noise <n>] [--digits <n>] [--seed <n>]` synthesises a test signal, one number per line: the sum of the `--tone`s (frequency in hertz, optional amplitude and phase in cycles, e.g. `--tone 5:3 --tone 12:1.5:0.25`) in the chosen shape, plus a constant `--offset` and uniform random `--noise` (the same `--seed` repeats it). It is made to be piped: `halcyon signal --tone 5:3 --tone 12:1.5 --noise 0.2 --samples 128 --rate 128 | halcyon spectrum --rate 128` recovers the tones, and the numbers also feed `fit` and `plot`.
  with `--eval`, or one expression per non-blank line of a file or standard input, printing each result on its own line.
  Operators are `+ - * / %` and `^` (right-associative, binding tighter than unary minus, so `-2^2` is -4), with
  parentheses; numbers may use a decimal point and exponent (`1.5e3`); constants are `pi` and `e`; functions are
  `sqrt abs sign floor ceil round exp ln log sin cos tan pow min max` (radians; `log` is base 10). Results print with up to
  15 significant digits, or exactly `--precision` decimals (0-15). A malformed expression, division by zero or a
  non-finite result exits with code 1 naming the line and position:
  `halcyon calc --eval "sqrt(3^2 + 4^2)"`, or `halcyon pipe "dice 2d6" "calc"`.
- `halcyon terrain [--width <n>] [--height <n>] [--seed <n>] [--scale <n>] [--sea <percent>]` draws a map of sea and land
- `halcyon voronoi [--width <n>] [--height <n>] [--sites <1-52>] [--seed <n>] [--metric euclidean|manhattan|chebyshev] [--borders] [--areas]` draws a Voronoi diagram: random sites on a character grid and every cell labelled with its nearest site (`a`, `b`, …; each site itself is shown in capitals). Horizontal distances count half because terminal cells are about twice as tall as wide; the metric changes the region shapes (round, diamond or square). `--borders` draws only the outlines (`.`, with `#` at the sites) and `--areas` lists each site's cell count.
- `halcyon dla [--width <n>] [--height <n>] [--particles <n>] [--stickiness <1-100>] [--seed <n>] [--plain]` grows a diffusion-limited aggregation cluster: a seed in the middle of the grid, then random walkers released from the edge that wander until they touch the cluster and stick, building a branching coral-like fractal. Particles are shaded by arrival (`@` oldest through `#*+:.` to the newest); `--plain` draws every particle as `#`; lower `--stickiness` (the chance of sticking on contact, 100 by default) gives denser, rounder clusters.
- `halcyon chaos [--sides <3-8>] [--ratio <10-90>] [--points <n>] [--width <n>] [--height <n>] [--seed <n>] [--no-repeat]` plays the chaos game: a point repeatedly jumps a fraction (`--ratio` per cent, 50 by default) of the way to a randomly chosen corner of a regular polygon (a triangle by default), and the density of the places it visits is drawn (` .:+*#@`, busier cells darker). Three corners and a half-way jump give the Sierpinski triangle; `--no-repeat` forbids choosing the same corner twice running, which gives different fractals for more corners.
- `halcyon lorenz [--sigma <n>] [--rho <n>] [--beta <n>] [--dt <n>] [--steps <n>] [--plane xz|xy|yz] [--width <n>] [--height <n>]` integrates the chaotic Lorenz system (fourth-order Runge-Kutta from (1, 1, 1)) and draws the trajectory as a density plot: the classic butterfly with the defaults σ=10, ρ=28, β=8/3. Lower `--rho` below 1 or to about 10 and the orbit collapses to a fixed point instead; a step too large for the parameters diverges and exits 1.
- `halcyon logistic [--from <0-4>] [--to <0-4>] [--width <n>] [--height <n>] [--settle <n>] [--record <n>] [--rate <0-4>]` draws the bifurcation diagram of the logistic map `x → r·x·(1−x)`: each column is a growth rate `r` (default 2.5 to 4), and its marks are the populations the iteration settles on, so you can watch one steady value split into 2, 4, 8 … and dissolve into chaos, with the period-3 window near 3.83. Zoom in with `--from`/`--to`; `--rate <r>` instead reports the cycle length at one rate (`r = 3.2: period 2`).
- `halcyon epidemic [--beta <n>] [--gamma <n>] [--initial <0-1>] [--vaccinated <0-1>] [--days <n>] [--width <n>] [--height <n>] [--summary]` simulates the SIR epidemic model (infection rate β 0.4/day, recovery rate γ 0.1/day, 0.1% initially infected, 160 days by default) and charts the susceptible (`S`), infected (`I`) and recovered (`R`) shares of the population, then reports R₀ = β/γ, the herd-immunity threshold `1 − 1/R₀`, the day and height of the peak, and how many were infected overall. `--vaccinated` starts a share of the population immune, so you can see an outbreak fizzle once it passes the threshold; `--summary` prints only the report.
- `halcyon orbit [--planets <1-8>] [--eccentricity <0-90>] [--orbits <1-20>] [--width <n>] [--height <n>] [--seed <n>]` simulates planets circling a heavy star under Newtonian gravity (leapfrog integration, the planets start at the far end of their orbits and do not disturb each other) and draws each planet's trail with its number, with the star as `*`. A legend gives each orbit's semi-major axis, eccentricity and period, which obey Kepler's third law (period² ∝ axis³). The same `--seed` gives the same system; `--eccentricity` is the percentage stretch of the ellipses and `--orbits` runs that many orbits of the outermost planet.
- `halcyon flock [--boids <2-400>] [--steps <n>] [--frames <n>] [--width <n>] [--height <n>] [--seed <n>]` simulates a flock of boids on a wrapping field, each steering by three local rules (separate from close neighbours, align with their heading, move towards their centre), and prints snapshots of it as it organises itself: each boid is an arrow letter for its heading (`>`, `v`, `<`, `^`; `#` where several share a cell), with the step and the flock's alignment (0 scattered to 1 all heading together). `--frames <n>` prints `n` snapshots at evenly spaced steps; the same `--seed` gives the same flock.
- `halcyon pendulum [--first <degrees>] [--second <degrees>] [--seconds <n>] [--twin <degrees>] [--width <n>] [--height <n>]` simulates a double pendulum (two unit masses on unit rods, released at rest from the two angles, fourth-order Runge-Kutta) and draws the path of the lower mass (`o`), with the start `S` and the pivot `+`. For big swings it is chaotic: `--twin <degrees>` runs a second pendulum released that much further round (`x`, `*` where the paths coincide) and reports when the two drifted more than a unit apart, so you can see a hundredth of a degree grow into a different motion. A gentle swing stays predictable and the twin never separates.
- `halcyon ising [--size <n>] [--temperature <t>] [--sweeps <n>] [--ordered] [--seed <n>]` simulates the two-dimensional Ising model of a magnet: a wrapping grid of up (`#`) and down (`.`) spins, each preferring to agree with its four neighbours, updated by the Metropolis rule at `--temperature` (default 2) for `--sweeps` sweeps from a random start (or all up with `--ordered`). Below the critical temperature 2.269 the spins gather into large domains and the magnetisation stays away from 0; above it the grid stays a speckle. It reports the magnetisation and energy per spin; the same `--seed` repeats the run.
- `halcyon schelling [--size <n>] [--vacancy <0.02-0.9>] [--tolerance <0-1>] [--rounds <n>] [--seed <n>]` simulates Schelling's model of segregation: residents of two kinds (`X` and `O`) on a wrapping grid with some empty cells (`.`) are content when at least `--tolerance` of their occupied neighbours are their own kind, and each round the discontented ones move to random empty cells until everyone is content. Even a mild preference (the default 0.4, or 0.3) sorts a randomly mixed grid into single-kind neighbourhoods: the report shows the share content and how the average share of like neighbours rose, e.g. `50% -> 85%`.
- `halcyon percolate [--size <n>] [--p <0-1>] [--trials <n>] [--seed <n>]` pours water through a random grid in which each cell is open with probability `--p` (default 0.6): the water floods from the top row through open cells to their open neighbours, drawn as `#` wet, `o` dry but open and `.` blocked, with whether it reaches the bottom. This is site percolation, which has a sharp threshold at p = 0.593: below it a big grid almost never lets water through, above it almost always. `--trials <n>` skips the picture and estimates the chance of getting through over `n` grids, so a few runs at different `--p` trace the transition (`0.55` about 6%, `0.59` about 48%, `0.63` about 93% on 60x60 grids).
- `halcyon walk [--steps <n>] [--self-avoiding] [--walks <n>] [--width <n>] [--height <n>] [--seed <n>]` draws a random walk on the square lattice (each step one cell up, down, left or right at random) scaled to fit, with `S` the start, `E` the end and `*` cells visited more than once, and reports how far it ended from the start. `--self-avoiding` forbids revisiting a cell, so the walk may trap itself in a dead end and stop early. `--walks <n>` skips the picture and measures the root-mean-square distance over `n` walks, which for plain walks is the square root of the steps (400 steps gives about 20) and for self-avoiding ones is noticeably larger.
- `halcyon ant [--rule <letters>] [--width <n>] [--height <n>] [--steps <n>] [--glyphs <chars>]` walks Langton's ant across a wrapped grid and draws its trail. The rule has one letter per colour (`L`/`R` turn left or right, `U` turns round, `N` goes straight): on each step the ant turns as its cell's letter says, advances the cell to the next colour and moves forward. The default `RL` is the classic ant, which wanders chaotically for about ten thousand steps and then builds a diagonal highway; rules such as `LLRR` or `RLR` grow symmetric blobs and spirals. The ant is drawn as `@` and the summary counts cells by colour.
- `halcyon newton [--degree <2-8>] [--relaxation <a>] [--real <x>] [--imaginary <y>] [--zoom <factor>] [--width <n>] [--height <n>]` draws the Newton fractal of `z^n - 1`: every point of the complex plane is drawn with the glyph of the root (`o + x * # @ % &`, counter-clockwise from 1) that Newton's method converges to from there, and a space where it never settles. The legend lists each root and the share of the picture in its basin. `--relaxation` scales the step (1 is plain Newton) to bend the boundaries into new shapes; `--real`, `--imaginary` and `--zoom` explore the fractal edges.
- `halcyon queue [--arrival <rate>] [--service <rate>] [--servers <n>] [--customers <n>] [--seed <n>]` simulates a shop queue customer by customer: Poisson arrivals, exponential service times and any number of tills, first come first served. It prints a sparkline of how many people are waiting over time, the mean wait and time in the system, how busy the servers were and the longest queue, and compares the measured wait with the exact Erlang C result (or says the queue is unbounded when arrivals outpace service). With the defaults (load 0.8, one till) the wait settles near the theoretical 4 time units; add a second till and it collapses.
- `halcyon cluster [<file> | -] [-k <1-9>] [--elbow] [--width <n>] [--height <n>] [--seed <n>]` groups the `x y` points of a file or standard input (one pair per line) into k clusters with k-means (k-means++ seeding, Lloyd iterations): it draws every point as its cluster's digit, each centre as `X`, then lists each cluster's size and centre and the total squared distance. `--elbow` instead charts that total for k = 1 up to 9, so you can see where adding clusters stops paying off.
- `halcyon density [<file> | -] --radius <d> [--min <n>] [--width <n>] [--height <n>]` clusters the `x y` points of a file or standard input by density (DBSCAN): a point with at least `--min` points (itself included, default 4) within `--radius` seeds a cluster, which grows through every point it can reach. Unlike `cluster` it needs no cluster count, finds clusters of any shape (two rings, a crescent) and leaves isolated points as noise. It draws each cluster with its own mark (`1`-`9`, then `a`-`z`) and noise as `.`, then lists each cluster's size and centre and the noise count. `--radius` is required.
- `halcyon match [<file> | -] [--second-proposes] [--check]` pairs two equal-sized groups by their ranked preferences with the Gale-Shapley algorithm, so that no two people would both rather be with each other than with their partners (the stable marriage problem). The input is two blocks separated by a blank line, one `name: choice > choice > ...` line per person ranking everyone in the other block. It prints each pair with how each side ranked the other, then the average rank per group; the group that proposes gets its best stable outcome, so `--second-proposes` flips who is favoured, and `--check` verifies there is no blocking pair.
- `halcyon bandit [--arm <win chance>]... [--rounds <n>] [--epsilon <0-1>] [--seed <n>]` races explore-or-exploit strategies on a multi-armed bandit: slot machines with hidden win chances (give each with `--arm`, default 0.2, 0.5 and 0.7), the same number of pulls for each of random pulling, epsilon-greedy, UCB1 and Thompson sampling. For each it prints the wins, the regret (expected wins lost by not always pulling the best arm) and how the pulls were spread over the arms; the learning strategies quickly pile their pulls on the best machine while random pulling wastes two thirds of them.
- `halcyon classify [<file> | -] [--all] [--validate]` trains a naive Bayes text classifier from the input and labels new texts: lines of `label: some text` are training examples (at least two labels), lines starting with `?` are texts to classify, and each gets its most likely label with the classifier's confidence, such as `free prize inside: spam (90%)`. `--all` shows the probability of every label, and `--validate` reports leave-one-out accuracy (each example classified by a model trained on all the others).
- `halcyon chain [<file> | -] [--from <node>] [--steps <n> | --walk <n>] [--seed <n>]` reads a weighted graph (the same `a -> b : 0.3` lines as `graph`) as a Markov chain: from each node the walker moves along an outgoing edge with a chance proportional to its weight (a node with no exits is absorbing). By default it charts the long-run percent of time spent on each node (the stationary distribution, so `sunny -> rainy : 0.2` / `rainy -> sunny : 0.4` settles at 66.7% and 33.3%) and names absorbing nodes; `--from <node> --steps <n>` charts where a walker that starts on that node is after n moves; `--from <node> --walk <n>` prints a random walk of n moves.
- `halcyon pca [<file> | -] [--standardise] [--scores <n>]` runs principal component analysis on a table of numbers (one row per line, separated by spaces, tabs, commas or semicolons, with an optional first line of column names): it charts the percent of the variance along each principal component (found by diagonalising the covariance matrix with the Jacobi method) and lists each component's loadings, the weight of every column in that direction, so correlated columns reveal themselves. `--standardise` scales every column to unit variance first so units do not matter, and `--scores <n>` also prints every row projected onto the first n components.
- `halcyon viterbi [<file> | -] [--likelihood]` decodes a hidden Markov model written as text: `start Rainy : 0.6` gives starting chances, `Rainy -> Sunny : 0.3` the chances of moving between hidden states, `Rainy emits walk : 0.1` the chances of each visible observation, and each `? walk shop clean` line is a sequence to explain (probabilities are scaled per group, so they need not add up to 1). For each sequence it prints the most likely hidden state behind every observation, found with the Viterbi algorithm in log space so long sequences do not underflow, and its probability; `--likelihood` adds the total probability of the observations over every possible path (the forward algorithm). Observations the model cannot produce are reported as impossible.
- `halcyon separate [<file> | -] [--method logistic|perceptron] [--width <n>] [--height <n>]` learns a straight line that splits two labelled groups of points: each line of the input is `x y label`, with exactly two different labels. The line is learned by logistic regression (the default, gradient descent on the log loss) or by the perceptron rule (which stops as soon as no point is misclassified, and so never settles if the groups cannot be split by a line, as with XOR). The picture shades the first label's side with dots and leaves the second blank, with the points drawn as `o` and `x`; below it come the line's equation in the original coordinates and the percentage of points on the right side.
- `halcyon knn [<file> | -] [-k <n>] [--at <x,y>]...` classifies new points by k-nearest-neighbours: the training points are `x y label` lines (any number of labels), and each `--at x,y` prints `(x, y) -> label (votes: ...)`, the label most common among its `-k` (default 3) nearest points (a tie goes to the label whose voters are closest overall). It always finishes with the leave-one-out accuracy at `-k` (each point labelled by the others) and the best `k` up to 15, to help choose. `-k` above the number of points minus one, or an unparsable `--at`, exits 2.
- `halcyon id3 [<file> | -] [--answers-only]` learns a decision tree from a table of examples with the ID3 algorithm and draws it. The input starts with a header naming the features and then the label (separated by commas, tabs or spaces), followed by one training row per line, with every value a plain word; lines beginning with `?` give feature values (without the label) to classify. At each step the tree asks about the feature with the greatest information gain, so the classic play-golf table grows `outlook?` at the root with `humidity?` under `sunny` and `wind?` under `rain`; the output also gives the leaf count, depth and the share of training rows labelled correctly, and each `?` row ends with its predicted label (a value never seen in training falls back to the most common label at that point). `--answers-only` prints just the predictions.
- `halcyon abtest --a <conversions>/<visitors> --b <conversions>/<visitors> [--draws <n>] [--seed <n>]` compares two conversion rates, as in an A/B test. It prints both rates and the lift of B over A, the classical two-proportion z-test (the z statistic and two-sided p-value), a 95% confidence interval for the difference, the Bayesian probability that B's true rate is really higher than A's (sampled from beta posteriors with uniform priors, `--draws` samples, default 20000), and a plain-English verdict at the 5% level. For example 120/1000 against 150/1000 gives z = 1.963 and p = 0.0496, just significant, while 10/100 against 12/100 does not come close.
- `halcyon sampsize --baseline <rate> --lift <relative lift> [--alpha <0-0.5>] [--power <0-1>] [--daily <visitors>]` plans an A/B test, the companion of `abtest`: how many visitors each group needs for a two-sided two-proportion z-test to detect the lift with the wanted confidence (`--alpha`, default 0.05) and power (default 0.8). `--baseline 0.1 --lift 0.2` (10% rising to 12%) needs 3,841 visitors per group; halving the lift roughly quadruples it. With `--daily` it also says how many days the test takes at that traffic, split evenly.
- `halcyon kuramoto [--oscillators <n>] [--coupling <k>] [--spread <sigma>] [--time <t>] [--sweep] [--seed <n>]` lets a crowd of oscillators with different natural frequencies pull each other into step, like fireflies: it draws the order parameter r (0 scattered, 1 in perfect step) over time as a sparkline, the phase circle as a bar chart and the final r. Below the critical coupling (about 1.6 times the spread) the crowd stays scattered; above it a growing share locks together. `--sweep` instead settles a fresh crowd at eleven couplings either side of the critical one and charts r against K, showing the phase transition.
- `halcyon heat [--size <n>] [--spots <n>] [--edge insulated|cold] [--steps <n>] [--frames <n>] [--seed <n>]` lets heat diffuse across a square plate: a few random hot spots spread by the heat equation (each cell drifting towards the average of its four neighbours), drawn as snapshots with hotter cells darker (scaled to the plate's hottest cell at the time) and the step, peak temperature and total heat beneath each. With an `insulated` edge (the default) the total heat is conserved and the plate slowly evens out; with a `cold` edge heat drains away. `--frames <n>` prints `n` snapshots at evenly spaced steps.
- `halcyon morphogen [--pattern spots|coral|mitosis|worms] [--feed <0-0.1>] [--kill <0-0.1>] [--width <n>] [--height <n>] [--steps <n>] [--seed <n>]` grows Turing-style patterns with the Gray-Scott reaction-diffusion model: a chemical U is fed in at rate `--feed`, a second chemical V is made from it and removed at rate feed + `--kill`, both diffuse (V more slowly) on a wrapping field, and from a small patch of V in the middle the mixture organises itself into spots, labyrinths of coral, dividing blobs or worms, drawn with denser V darker. `--pattern` sets a known feed/kill pair (the default is `coral`) and `--feed`/`--kill` override it, so you can explore the parameter plane; the report shows how much of the field is pattern.
  (60x20 by default, up to 200x200) from four layers of smoothly interpolated random noise: `~` deep water, `-` shallows,
  `.` sand, `"` grass, `^` forest, `A` mountains and `*` snow. `--scale` is the size in characters of the coarsest noise
  cell (2-64, default 12; bigger gives larger landforms), `--sea` is the share of the map under water (0-90, default 35),
  and the same `--seed` gives the same map. It colours well: `halcyon terrain --seed 4 | halcyon paint --scheme forest`.
- `halcyon automaton [--rule <0-255>] [--width <n>] [--generations <n>] [--start single|random] [--seed <n>] [--fill <char>]`
  draws the generations of a one-dimensional cellular automaton, one row per generation (61 cells and 30 generations
  by default, up to 200 each). Each cell's next state depends on itself and its two neighbours according to the Wolfram
  rule number: 30 (the default) is chaotic, 90 draws Sierpinski triangles, 110 is Turing-complete, and the other 253 are
  all there; rows wrap around at the ends. `--start single` (the default) begins with only the middle cell on, `random`
  with a seeded random row, and `--fill` changes the `#` used for a live cell:
  `halcyon automaton --rule 90 --generations 16 --width 33`.
- `halcyon lsystem --axiom <symbols> [--rule <symbol>=<symbols>]... [--generations <n>] [--draw]` grows a Lindenmayer
  system: every generation (0-20, default 4) replaces each symbol that has a `--rule` by its replacement, all at once, and
  leaves the others alone (it refuses to grow beyond 200000 symbols). Algae: `halcyon lsystem --axiom A --rule A=AB --rule B=A --generations 5`
  prints `ABAABABAABAAB`. With `--draw` the result is a turtle drawing on a grid of cells: `F` or `G` steps forward and
  marks the cell, `f` steps without marking, `+` and `-` turn right and left by 90 degrees, `[` and `]` save and restore
  the position, and other symbols (such as `X` and `Y`) only take part in rewriting. The dragon curve:
  `halcyon lsystem --axiom FX --rule X=X+YF+ --rule Y=-FX-Y --generations 8 --draw`. Drawings are limited to 300x150 cells.
- `halcyon passphrase [<file> | -] [--words <n>] [--count <n>] [--separator <text>] [--min-length <n>] [--max-length <n>] [--capitalize] [--digit] [--entropy] [--seed <n>]`
  makes passphrases of random words, using the words of its input as the word list (a dictionary file, or any text:
  only words made of letters count, once each, in lower case, between `--min-length` 3 and `--max-length` 12 letters by
  default). Each passphrase has 4 words (up to 20) joined by `-`; `--count` makes up to 100, `--capitalize` and `--digit`
  add a capital to each word and a final digit, and `--entropy` reports on standard error the bits of entropy and the size
  of the vocabulary: 4 words from a 7776-word list is about 51 bits, from a 100-word text only about 27. Randomness is
  cryptographically secure unless you give `--seed`, which makes the output repeatable and therefore guessable:
  `halcyon passphrase /usr/share/dict/words --words 5 --entropy`.
- `halcyon digest [<file> | -] [--sentences <n>] [--lines]` summarises a text by keeping its most representative sentences (those built from the words that recur most, ignoring filler words), in their original order: three by default, as one paragraph or one per line with `--lines`.
- `halcyon bracket [<file> | -] [--shuffle] [--seed <n>]` draws a single-elimination tournament bracket for the entrants listed one per line (2 to 64): in seed order by default (the first line is the top seed, and when the field is not a power of two the top seeds get byes), or shuffled with `--shuffle` / a repeatable `--seed`.
- `halcyon cards [--hands <n>] [--size <n>] [--poker] [--ascii] [--seed <n>]` shuffles a 52-card deck and deals hands from it (one five-card hand by default, up to 52 cards in all), written with suit symbols (`A♠ 7♦`) or plain letters with `--ascii` (`As 7d`). `--poker` names each five-card hand's rank (royal flush down to high card). A `--seed` repeats the deal.
- `halcyon sandpile [--size <odd n>] [--grains <n>] [--glyphs <4 characters>]` drops grains of sand on the middle of a square table (3 to 81 wide, 31 by default) and draws the abelian-sandpile fractal they settle into: any cell with four grains topples one grain to each neighbour, and grains falling off the edge are lost. The four glyphs draw heights 0 to 3 (` .*#` by default).
- `halcyon montecarlo <pi|buffon|birthday|monty|coupon>... [--trials <n>] [--seed <n>] [--size <n>]` estimates a number by random experiment and shows the estimate settling as the trials grow (after 1, 10, 100, … trials) beside the exact answer: darts thrown at a square give π (`halcyon montecarlo pi`), Buffon's needle gives π from dropped needles, `birthday` finds the chance that two of `--size` people (23) share a birthday, `monty` shows that switching doors wins about two games in three, and `coupon` estimates the draws needed to collect `--size` coupons (10). Up to 10 million trials, repeatable with `--seed`.
- `halcyon nonogram [--width <n>] [--height <n>] [--density <percent>] [--solution] [--seed <n>]` makes a nonogram (picture-cross) puzzle: a hidden random picture (2 to 30 cells a side, 10 by 10 and 55% filled by default) described only by the lengths of the runs of filled cells in each row (left of the grid) and column (above it). `--solution` fills the picture in; a `--seed` repeats the puzzle.
- `halcyon fuzzy --to <query> [<file> | -] [--top <n>] [--within <distance>] [--ignore-case] [--scores]` is a typo-tolerant search: it lists the lines of a file or standard input that are within `--within` edits (Levenshtein distance, 3 by default) of the query, nearest first, at most `--top` of them (5 by default); `--scores` prefixes each with its distance. It exits 1 when nothing is close enough.
- `halcyon simhash [<file> | -] [--shingle <n>] [--within <bits>]` finds near-duplicate documents without comparing them word by word. Each non-blank line is a document, fingerprinted as a 64-bit SimHash (case and punctuation ignored; `--shingle` words, default 2, make one feature): similar texts get fingerprints that differ in few bits. It prints each line's fingerprint in hex with a preview, then every pair of lines at most `--within` bits apart (default 12) with the percentage of matching bits, and a count. No lines, or more than 2000, exits 2.
- `halcyon ladder --from <word> --to <word> [<wordlist> | -] [--inline]` finds the shortest word ladder between two words of the same length: a chain that changes one letter at a time, every step a word from the word list (a file or standard input, whitespace-separated; the two end words need not be in it). It prints one word per line, or `cold -> cord -> word -> ward -> warm` with `--inline`, and exits 1 when no ladder exists.
- `halcyon markdown [<file> | -] [--to html|text]` converts a Markdown document (headings, paragraphs, bulleted and numbered lists, block quotes, fenced code, horizontal rules, and inline `code`, **bold**, *italic* and links) to HTML (the default) or to readable plain text (headings underlined, links written `text (address)`).
- `halcyon brainfuck [<file> | -] [--input <text>] [--max-steps <n>] [--emit]` runs a Brainfuck program (30,000 byte cells, the eight commands, everything else a comment) read from a file or standard input; `--input` supplies what `,` reads (UTF-8 bytes, then 0). A runaway program stops at `--max-steps` (10 million by default) and a bad one exits 1 with a message. `--emit` goes the other way: it writes a Brainfuck program that prints the text it reads, so `halcyon brainfuck --emit hello.txt | halcyon brainfuck` round-trips.
- `halcyon turing [<rules-file> | -] [--tape <symbols>] [--start <state>] [--max-steps <n>] [--trace]` runs a Turing machine on an unbounded tape. Rules are lines of `state symbol -> write move next` (move `L`, `R` or `S` to stay; `_` is blank; `#` starts a comment); the first rule's state starts the run unless `--start` says otherwise, and the machine halts in the state `halt`. It prints the final tape and, on standard error, how it ended (exit 1 when it got stuck with no matching rule or hit the step limit, default 100000); `--trace` prints the state and tape before every step with the head in brackets.
- `halcyon sequence <fibonacci|lucas|primes|triangular|squares|factorial|catalan|collatz> [--count <n>] [--start <n>] [--separator <text>]` lists the first `--count` terms (10 by default, up to 500) of an integer sequence, one per line or joined by `--separator`. Values are exact however large (`halcyon sequence factorial --count 30`). `--start` skips that many terms; for `collatz` it is instead the starting value (27 by default) and the chain stops early on reaching 1.
- `halcyon boggle [<wordlist> | -] [--board <letters> | --size <n> [--seed <n>]] [--min-length <n>] [--words-only]` plays Boggle against a word list (a file or standard input, whitespace-separated). It makes a board — random, 4x4 by default, with letters drawn in proportion to how often the word list uses them, or given with `--board catdogsun` (a square number of letters, 2x2 to 8x8) — and lists every word of the list (at least `--min-length` letters, 3 by default) that can be spelled by walking between neighbouring cells, diagonals included, without reusing a cell. Longest words come first; `--words-only` hides the board.
- `halcyon wordle [<wordlist> | -] [--guess <word>=<pattern>]... [--top <n>] [--suggest]` is a Wordle helper. Give it a word list (a file or standard input) and the clues so far, each as a guess and its feedback in `g` (right place), `y` (elsewhere in the word) and `b` (not in the word): `halcyon wordle words.txt --guess crane=bybbg --guess slate=ggbbg`. It lists the words still possible (the first 20 by default, `--top` for more, exiting 1 when none remain), and `--suggest` also names the candidate whose feedback would split the rest into the most groups. `halcyon wordle --score <guess> --answer <word>` instead plays referee and prints the feedback pattern (repeated letters scored the way Wordle does).
- `halcyon crack [<file> | -] [--method shift|vigenere] [--max-key <n>] [--top <n>]` breaks a Caesar (`shift`, the default) or Vigenère cipher on English text without being given the key, by letter-frequency analysis (chi-squared against English letter frequencies; for Vigenère the key length comes from the index of coincidence, then each key letter is a column's best shift). It prints `shift: 7` or `key: LEMON` and then the decoded text; `--top <n>` lists the n most likely shifts with a short preview instead. It needs a reasonable amount of text (a sentence or two for Caesar, a paragraph for Vigenère); `--max-key` (12 by default, at most 20) bounds the key lengths tried. It is the inverse of `halcyon cipher`: `halcyon cipher vigenere --key lemon text | halcyon crack --method vigenere`.
- `halcyon spell --dict <wordlist> [<file> | -] [--suggestions <n>] [--words-only]` is a command-line spell checker. It checks the words of a file or standard input against a dictionary (a word list file, whitespace-separated, case ignored) and prints each unknown word as `line:column: word -> suggestion, suggestion`, the suggestions being the closest dictionary words within two edits (3 by default, none with `--suggestions 0`) in the word's own capitalisation. `--words-only` lists each unknown word once instead. Single letters and numbers are not checked; it exits 1 when anything is misspelled, so it works in scripts and CI.
- `halcyon huffman [<file> | -] [--bits]` builds the Huffman code for a text (a file or standard input, trailing newlines ignored): it prints a table of each character, how often it occurs and its bit string — frequent characters get short codes — followed by the size saved, such as `56 bits as UTF-8 -> 10 bits (17.9%); entropy limit 9.7 bits`, where the entropy limit is the lower bound for any symbol-by-symbol code. `--bits` also prints the encoded text as a string of 0s and 1s. The same text always gives the same code (ties are broken by character).
- `halcyon graph [<file> | -] [--mode sort|path|components|color|rank|mst|flow] [--from <node> --to <node> [--undirected]] [--damping <0-0.99>]` reads a graph written as text, one edge per line — `app -> lib` (directed), `a -- b` (both ways), `a -> b : 2.5` (weighted, 1 by default), a lone name for an isolated node, `#` comments — and answers a question about it. `sort` (the default) prints a dependency order in which every edge points forwards, or exits 1 naming a cycle (`cycle: a -> b -> a`); `path` (implied by `--from`/`--to`) prints the cheapest route and its cost, such as `a -> c -> d (cost 3)`, following edge direction unless `--undirected` is given, and exits 1 when there is none; `components` prints each group of connected nodes on a line; `mst` ignores direction and lists a minimum spanning tree (a forest if the graph is in pieces) cheapest edge first with its total weight, found with Kruskal's algorithm; `flow` (needs `--from` and `--to`) reads each weight as a capacity and prints the edges that carry flow as `carried/capacity` and the maximum flow, found with Edmonds-Karp; `rank` scores every node by PageRank (the long-run chance that a surfer following random outgoing edges, in proportion to their weights, and jumping to a random node with probability 1 minus `--damping`, default 0.85, is on it) and lists them highest first, so `A -> C`-style link graphs reveal their most-linked-to nodes; `color` ignores direction and weights and colours the nodes with the fewest colours so no edge joins two of the same colour, printing the count (the chromatic number) and the nodes of each colour (`3 colors`, `1: a z`, …); a node joined to itself or a search past two million steps exits 1.
- `halcyon elect [<file> | -] [--method irv|plurality|borda|condorcet]` counts ranked ballots, one per line with candidates in order of preference separated by `>` or commas (`A > B > C`), optionally prefixed with a number of identical ballots (`42: Memphis > Nashville`; blank lines and `#` comments are ignored; a ballot need not rank everyone). It prints the number of ballots and candidates and then the count: `irv` (the default) shows each instant-runoff round and who is eliminated until someone has a majority of the ballots still in play; `plurality` counts first choices; `borda` scores n-1 points for first place down to 0; `condorcet` shows every head-to-head result and whether one candidate beats all the others. It exits 1 when the method produces no single winner (a tie, or a Condorcet cycle), so the same ballots can give different winners under different methods.
- `halcyon rate [<file> | -] [--method elo|bt] [-k <x>] [--start <x>]` ranks players from head-to-head results, one per line as `winner loser` (or `first second draw`). `elo` (the default) moves ratings after each contest in the order played, by at most `-k` (default 32) points, from `--start` (default 1000); `bt` fits Bradley–Terry strengths, the one set that makes all the results most likely, regardless of order (a virtual drawn game against an average opponent keeps unbeaten and winless players finite). It prints a table of rank, rating, games and wins-draws-losses and how often the top player is expected to beat the bottom one. A player meeting themself, a malformed line, or no results exits 2.
- `halcyon critical [<file> | -] [--chart] [--width <n>]` plans a project by the critical path method. Each line is `name duration` optionally followed by `: dependency dependency...` (the tasks that must finish first). It prints each task's earliest start and finish and its slack (how far it can slip without delaying the project), marking tasks with none as `critical`, then the project length and the critical path. `--chart` adds a Gantt chart (`#` critical, `=` with slack) `--width` columns wide. An unknown or self dependency, a cycle, a repeated name or a malformed line exits 2.
- `halcyon assign [<file> | -] [--max]` solves the assignment problem: each line of the input is a row of a cost table (numbers separated by spaces or commas; rows are workers, columns are jobs), and it pairs rows with columns one-to-one for the lowest total cost by the Hungarian algorithm, printing `row 2 -> column 1 (cost)` for each row and the total. `--max` maximises the total instead (a table of gains or scores). A table with more rows than columns leaves some rows `unassigned`; one with more columns lists the `unused columns`. An empty, ragged or non-numeric table exits 2.
- `halcyon roundrobin [<file> | -] [--double] [--shuffle] [--seed <n>]` writes a round-robin fixture list for the entrants listed one per line (2 to 64): every entrant plays every other exactly once, arranged in rounds by the circle method (`Round 1`, then `  A vs D`, `  B vs C`), with an entrant who sits a round out marked `(bye)` when the field is odd. `--double` adds a return leg with home and away swapped; `--shuffle` or a repeatable `--seed` randomises the order. It is the companion of `halcyon bracket`, which draws a knockout instead.
- `halcyon matrix [<file> | -] [--op show|det|inverse|transpose|rank|rref|power] [--power <n>]` does exact linear algebra on a matrix written as one row of numbers per line (spaces or commas between entries, each a whole number, a decimal such as `-0.25` or a ratio such as `2/3`; up to 12 by 12). Nothing is ever rounded: `det` prints the determinant, `inverse` the inverse (as fractions such as `3/2`, or an error if the matrix is singular), `transpose`, `rank`, `rref` (reduced row echelon form) and `power` (the `--power` power, 2 by default, of a square matrix) work the same way, and `show` just prints the matrix tidily.
- `halcyon nonogram-solve [<file> | -] [--quiet]` solves a nonogram printed by `halcyon nonogram` (column clues above a `+---` line, row clues before each `|`; the cells themselves are ignored): it works out which cells every arrangement of a row or column agrees on, guessing only when that stalls, and prints the puzzle with the picture filled in, so `halcyon nonogram --seed 3 | halcyon nonogram-solve` works. It warns on standard error when the puzzle has more than one solution (silenced by `--quiet`), exits 1 when there is none, and reports a usage error for text that is not a nonogram or whose row and column clues disagree.
- `halcyon queens [--size <n>] [--solution <k>] [--count]` solves the n-queens puzzle (place n queens on an n-by-n board so that none attacks another; 1 to 12, 8 by default): it draws the first solution, or the `--solution`-th one (`. Q . .` rows), or with `--count` reports how many solutions exist (`92 solutions for 8 queens`). It exits 1 when there is no such solution (a 3 by 3 board has none).
- `halcyon odds <expression> [--width <chars>] [--at-least]` shows how likely every total of a dice expression (the same syntax as `halcyon dice`, such as `2d6+3` or `4d6k3`) is: the average and range, then a row per total with its percentage and a bar chart (`--width` characters for the tallest bar, 40 by default). `--at-least` shows the chance of rolling at least each total instead. Figures are exact, except keep-highest/lowest groups with more than two million outcomes (such as `10d20k3`), which are estimated from a fixed sample and labelled `(estimated)`.
- `halcyon life-fate [<pattern-file> | -] [--limit <generations>]` follows a Game of Life pattern (the same `#`/`.` grids `halcyon life` reads and prints, wrapping at the edges) until it dies out or repeats and says which: `extinct`, `still life from generation g`, or `repeats every p generations from generation g` (a glider on a small grid is such a repeat), with the population. It tries up to `--limit` generations (500 by default, at most 5000) and exits 1 when the fate is still undecided. `halcyon life --seed 3 --generations 0 | halcyon life-fate` follows a random start.
- `halcyon maze-solve [<file> | -]` marks the shortest route through a text maze with `.`: `#` is wall, anything else is floor, and the way in and out are the first and last gaps in the outer wall, so `halcyon maze --seed 1 | halcyon maze-solve` works (the same route as `halcyon maze --solve`). It exits 1 when the gaps are not connected, and a maze with fewer than two gaps is a usage error.
- `halcyon sudoku-solve [<file> | -] [--quiet]` solves a Sudoku read from a file or standard input: digits 1 to 9 are clues and `.`, `0`, `_` or `?` are empty cells, read row by row (spaces, line breaks and the `|`, `-` and `+` of a drawn grid are ignored, so `halcyon sudoku --seed 1 | halcyon sudoku-solve` works). It prints the solved grid, warns on standard error when the puzzle has more than one solution (silenced by `--quiet`), and exits 1 when there is none. Clues that clash in a row, column or box are a usage error.
- `halcyon bingo [--cards <n>] [--seed <n>] [--calls <n>]` prints American 75-ball bingo cards (1 to 50, one by default): five columns B, I, N, G and O holding five different numbers from their own range of fifteen, with a `FREE` centre. `--calls` adds that many calls of a shuffled order of all 75 balls (`O64 N33 B14 ...`, up to 75), and the seed makes the cards and calls repeatable.
- `halcyon minesweeper [--width <n>] [--height <n>] [--mines <n>] [--seed <n>] [--reveal]` lays out a Minesweeper board (3 to 40 a side, 9 by 9 with 10 mines by default; the mines are placed by the seed). It prints the opening move: the region that opening a random empty square would clear, with `#` for squares still closed, `.` for empty ones and digits for mine counts. `--reveal` prints every square instead, mines as `*`.
- `halcyon hanoi [--disks <n>] [--moves | --step <k>]` solves the Towers of Hanoi (1 to 16 disks, 3 by default): it draws the starting position (disks as bars of `=` on pegs A, B and C), or with `--step` the position after `k` moves of the shortest solution, or with `--moves` lists every move (`1: disk 1 A -> C`). The full tower always travels from A to C.
- `halcyon lightsout [--size <n> [--seed <n>] | --board <rows>] [--solve]` makes a Lights Out puzzle (2 to 12 square, 5 by default; `#` is a light, pressing a cell flips it and its four neighbours) or reads one with `--board '#../.#./..#'`. With `--solve` it finds the fewest presses over GF(2) by Gaussian elimination, marking the cells to press with `X`, or reports `no solution` (exit 1) for boards that cannot be cleared.
- `halcyon slide [--size <2-4> [--shuffle <n>] [--seed <n>] | --board <tiles>] [--solve [--steps]]` scrambles a sliding-tile puzzle (the 8-puzzle by default, or 3 tiles to the 15-puzzle) with `--shuffle` random slides of the blank, or reads one like `--board '1 2 3/4 5 6/0 7 8'` (`0` or `_` is the blank). With `--solve` it finds a shortest solution by IDA* with the Manhattan distance and prints the blank's directions (`U`, `D`, `L`, `R`); `--steps` also draws every position. Unreachable boards (found by inversion parity) report `no solution` with exit 1, as does a search that exceeds its node limit.
- `halcyon peg [--board english|triangle] [--hole <cell>] [--solve [--steps]]` draws a peg-solitaire board (the 33-hole English cross by default, or the 15-hole triangle; `o` is a peg and `.` the empty hole, which starts at the centre or top unless `--hole D4` says otherwise). With `--solve` it searches depth-first, remembering dead-end positions, for jumps that leave a single peg and lists them (`D2-D4, B3-D3, …`); `--steps` also draws the board after every jump.
- `halcyon mastermind [--colors <2-6>] [--length <2-4>] [--secret <code> | --seed <n>] [--guess <code>]... [--solve]` plays the code-breaking game Mastermind (codes are letters from `A`, six colours and four pegs by default). Alone it prints a random secret; each `--guess` is scored against the secret (`AABB  1 exact, 1 misplaced`); and `--solve` plays the whole game with Knuth's minimax strategy (opening `AABB`, at most five guesses for the classic game), printing every guess with its score.
- `halcyon knight [--size <n>] [--start <square>]` finds a knight's tour: a route that visits every square of an n-by-n chess board exactly once (1 to 16, 8 by default). The squares are printed as a grid of move numbers, starting from `--start` (a letter and number such as `c3`; a1 is the bottom-left, and the default is a1). It uses Warnsdorff's rule with backtracking, and exits 1 when no tour is found (4 by 4 has none, and 5 by 5 only from some squares).
- `halcyon kwic --word <word> [<file> | -] [--width <chars>] [--ignore-case]` prints a keyword-in-context concordance: every whole-word occurrence of the word, with `--width` characters (30 by default) of surrounding text on each side and the keywords lined up in a column. Line breaks count as spaces. It exits 1 when the word does not occur.
- `halcyon compare <file-a> <file-b>` measures how alike two texts are (one may be `-` for standard input): the edit similarity (1 minus the edit distance over the longer length), the word overlap (shared words over all distinct words, ignoring case and punctuation) with the number of shared words, the cosine similarity of the word counts and the longest run of text both contain. The character measures are skipped (`n/a`) for texts over 5000 characters.
- `halcyon readability [<file> | -]` scores how hard English text is to read: it counts words, sentences and an estimated number of syllables, then prints the Flesch reading ease (with a plain verdict from "very easy" to "very difficult"), the Flesch-Kincaid grade level, the Automated Readability Index and the Coleman-Liau index (the last three are US school grades). Text without any words is a usage error.
- `halcyon cryptogram [<file> | -] [--seed <n>] [--key <26 letters>] [--show-key] [--decode]` turns text into a substitution-cipher puzzle: every letter is replaced by another through a random key (seeded by `--seed`; no letter ever stands for itself), the output is in capitals and punctuation is kept. `--show-key` prints the key on standard error; `--key` uses a key you give (a permutation of the alphabet, the first letter replacing A and so on), and `--decode` with `--key` turns a cryptogram back into text. A bad key, or `--decode` without a key, is a usage error.
- `halcyon barcode <text> [--height <lines>] [--scale <columns>] [--ascii] [--label]` draws text as a Code 39 barcode in text characters (digits, letters, and `- . space $ / + %`): the start and stop marks are added for you, `--height` sets the lines of bars (5 by default), `--scale` the columns a narrow bar takes (1 to 4), `--ascii` draws bars with `#` instead of `█` and `--label` prints the text underneath. Anything that cannot be encoded is a usage error.
- `halcyon barcode-read [<file> | -]` reads the text back out of a drawn Code 39 barcode: any character that is not a space counts as a bar, the narrowest bar sets the scale, only the first line with bars is read (a `--label` under it is ignored) and the start and stop marks are checked, so `halcyon barcode "HELLO 42" | halcyon barcode-read` gives `HELLO 42` back. A drawing that is not a well-formed Code 39 barcode is a usage error.
- `halcyon palindrome [<file> | -] [--min <letters>] [--top <n>]` finds the longest palindromes hidden in text, ignoring case, spaces and punctuation ("A man, a plan, a canal: Panama"). Each line is the number of letters and the passage as written; only passages that cannot be extended are listed, longest first, at least `--min` letters (5 by default), at most `--top` of them (5). It exits 1 when there are none.
- `halcyon align <first> <second> [--match <n>] [--mismatch <n>] [--gap <n>] [--ignore-case] [--score]` aligns two sequences letter by letter with the Needleman-Wunsch algorithm (sequences up to 2000 characters): it prints both with `-` for gaps, a line between them marking matches (`|`) and mismatches (`.`), and the total score. The scores default to +1 for a match and -1 for a mismatch or gap (each -100 to 100); `--score` prints only the score.
- `halcyon rpn <expression>... [--eval] [--steps]` converts ordinary arithmetic (numbers, `+ - * / % ^`, a unary minus and parentheses; `^` is right-associative and binds tighter than a unary minus) to reverse Polish notation by the shunting-yard algorithm: `halcyon rpn "3 + 4 * 2"` prints `3 4 2 * +` (a unary minus is `neg`). `--steps` also evaluates it, showing the stack after each token and the result; `--eval` takes postfix as its input and evaluates it. A malformed expression, a missing operand or a division by zero is a usage error. An expression cannot start with `-` because the argument parser would read it as an option.
- `halcyon base <number>... [--from <base>] [--to <base>] [--bits]` converts whole numbers of any size between bases 2 to 36 (a negative one such as `-5` goes after a bare `--`, which ends option parsing for every subcommand: `halcyon base -- -5`). By default each number prints in binary, octal, decimal and hex; `--to` prints it in just that base, `--from` says which base the digits are in (otherwise a `0x`, `0b` or `0o` prefix chooses it, and no prefix means decimal; `_` may separate digits), and `--bits` draws the number's bits in nibbles under a ruler of bit positions. A digit that does not belong to the base is a usage error.
- `halcyon coins <amount>... [--with <values>] [--ways]` makes change with the fewest coins by dynamic programming (default coins 1,5,10,25; amounts up to 1,000,000): `halcyon coins 63` prints `63: 25 25 10 1 1 1 (6 coins)`. With odd coin sets it shows where the greedy method does worse or gets stuck (`halcyon coins 6 --with 1,3,4`), says when an amount is impossible, and `--ways` counts the distinct ways to pay (242 for 100 with the defaults).
- `halcyon gcd <number> <number>... [--steps]` prints the greatest common divisor and least common multiple of two or more positive whole numbers of any size (`halcyon gcd 12 18 30` gives `gcd 6`, `lcm 180`); with exactly two numbers `--steps` also shows each line of the Euclidean algorithm and Bézout's identity (`240 × (-9) + 46 × 47 = 2`).
- `halcyon permute <word>... [--choose <k>] [--combinations] [--limit <n>] [--join <text>]` lists every ordering of the words given (`halcyon permute a b c` prints six lines), or with `--choose` the ordered arrangements of `k` of them, or with `--combinations` the unordered selections. Output is lazy and in input order, stops after `--limit` lines (default 100, at most 10000), and ends with the exact total (`(2 of 3628800 shown)`); `--join` sets the text between items.
- `halcyon subset <number>... --target <sum> [--limit <n>]` finds which of the positive whole numbers given add up to the target (`halcyon subset 3 34 4 12 5 2 --target 9` prints `3 + 4 + 2 = 9` and `4 + 5 = 9`) and ends with the exact count of selections, counting equal numbers at different positions separately; `--limit` (default 20) caps the lines listed.
- `halcyon magic [--order <n>]` builds a magic square of order 3 to 31 (default 3), by the Siamese method for odd orders, the complement pattern for multiples of four and Strachey's method for the rest, and prints it with the number every row, column and diagonal adds up to (`halcyon magic` prints the 3×3 Lo Shu, whose lines sum to 15).
- `halcyon lcs <text> <text> [--ignore-case]` finds the longest common subsequence of two texts (characters in both, in the same order, not necessarily adjacent; up to 2000 characters each) and prints it with each text underlined by `^` under the characters that belong to it (`halcyon lcs AGGTAB GXTXAYB` gives `GTAB`).
- `halcyon knapsack <name:weight:value>... --capacity <weight>` picks the most valuable set of items that fits in a weight limit by dynamic programming (`halcyon knapsack a:1:1 b:3:4 c:4:5 d:5:7 --capacity 7` takes `b` and `c` for a value of 9), printing each chosen item and the totals; weights are whole numbers from 1, values from 0, with up to 100 items and a capacity up to 100000.
- `halcyon tsp <name:x:y>... [--open]` finds a short tour through named points on a plane (the travelling salesman problem), starting at the first one and returning to it unless `--open`: `halcyon tsp a:0:0 b:2:2 c:2:0 d:0:2` prints `a -> d -> b -> c -> a` and its length. Up to 12 points are solved exactly (and said to be provably shortest); up to 200 use nearest neighbour with 2-opt improvement and are labelled as not proven shortest.
- `halcyon sorting <number>... [--algorithm bubble|insertion|selection]` sorts up to 100 whole numbers with a textbook algorithm (bubble by default) and shows the list after every pass that changed it, with a note of what the pass did and the total comparisons and swaps (`halcyon sorting 5 2 4 1` takes three passes, 6 comparisons and 5 swaps); negative numbers are typed after `--`.
- `halcyon tictactoe [<board>]` analyses a noughts-and-crosses position given as nine squares of `X`, `O` and `.` (`halcyon tictactoe XO.X..O..`, or three rows as separate arguments; no board means a new game). It says whose move it is, scores every legal move as a win, draw or loss under perfect play by exhaustive minimax, stars the best ones, and reports finished games; positions that could not arise in play are refused.
- `halcyon nim <heap>... [--misere]` analyses a game of Nim from the heap sizes (up to 20 heaps of up to 10^9): it prints the nim-sum, says whether the player to move wins with perfect play, and lists every winning move (`halcyon nim 3 4 5` finds `take 2 from heap 1 (3 -> 1)`). `--misere` plays the variant where taking the last object loses, with its special endgame.
- `halcyon hull <x:y>... [--plot]` finds the convex hull of points with whole-number coordinates (Andrew's monotone chain, up to 10000 points): the corners counter-clockwise from the leftmost-lowest one (`halcyon hull 0:0 4:0 4:4 0:4 2:2` gives the square's four corners), its area and perimeter, and with `--plot` a grid with `H` at hull corners and `*` at other points (at most 78 by 30). Negative coordinates are typed after `--`.
- `halcyon crt <remainder:modulus>...` solves a system of congruences with the Chinese remainder theorem, for moduli of any size (up to 20 congruences): `halcyon crt 2:3 3:5 2:7` prints each `x ≡ r (mod m)` and the combined answer `x ≡ 23 (mod 105)`. Moduli that share factors are handled too (`1:4 3:6` gives `x ≡ 9 (mod 12)`), and a contradictory system (`1:2 0:4`) is reported as having no solution.
- `halcyon modpow <base> <exponent> <modulus> [--steps]` computes a power modulo a number for whole numbers of any size by square-and-multiply (`halcyon modpow 4 13 497` gives `4^13 mod 497 = 445`); `--steps` shows the exponent in binary and, for each bit, the squaring and the multiplication by the base. Exponents may have up to 4096 bits.
- `halcyon rsa <prime> <prime> [--exponent <e>] [--encrypt <number> | --decrypt <number>]` builds a toy RSA key pair from two different primes up to 10^12 and prints the modulus, totient and the public and private keys (`halcyon rsa 61 53 --exponent 17` gives the textbook keys `(17, 3233)` and `(2753, 3233)`), optionally encrypting or decrypting a whole number smaller than the modulus (`--encrypt 65` gives `2790`). It uses the same gcd and modular-power code as `gcd` and `modpow`, and is for learning only: it is not secure.
- `halcyon prime <number>... [--neighbours]` tests whole numbers up to about 3.3 × 10^24 for primality with the deterministic Miller-Rabin test (a proof, not a probability, in that range): `halcyon prime 2305843009213693951` says prime, a composite names its smallest factor when one under a million exists, and `--neighbours` adds the previous and next prime. Where `factor` stops at 10^12, this reaches far larger numbers.
- `halcyon ulam [--size <n>] [--start <number>]` draws the Ulam spiral: the whole numbers written in a square spiral outwards from the centre (1 by default, or `--start`), with primes drawn as `#` and everything else as `.`, which makes the primes line up in surprising diagonals (`halcyon ulam --size 9` draws a 9 by 9 spiral; sizes 3 to 99, default 31). It uses the same primality test as `halcyon prime`.
- `halcyon josephus [--people <n> | --names <a,b,c>] [--skip <k>]` plays the Josephus problem: people stand in a circle and every k-th one is eliminated until a single survivor remains (default 7 people, every 3rd; `halcyon josephus --people 41` finds the famous survivor in seat 31). It prints the elimination order and the survivor, and `--names` uses real names instead of seat numbers. Up to 10000 people.
- `halcyon sat [<file> | -] [--all [--limit <n>] | --count]` solves a propositional formula in conjunctive normal form, one clause per line (`a -b c` means a or not b or c; `-`, `!` or `~` negates; `#` starts a comment; up to 200 variables). By DPLL search with unit propagation it prints `SAT` and a model (false variables prefixed with `-`), or `UNSAT` with exit 1; `--all` lists up to `--limit` models (20 by default) and `--count` counts every model (`2 models`), including the variables the clauses leave free.
- `halcyon cfrac <number|a/b>... [--sqrt | --egyptian] [--terms <n>]` expands numbers into continued fractions and their convergents, the best rational approximations: `halcyon cfrac 3.14159265` finds `22/7` and `355/113`, `halcyon cfrac 415/93` gives `[4; 2, 6, 7]`, and `--sqrt 2` shows the repeating period `[1; (2)]` with convergents `3/2, 7/5, 17/12…`. `--egyptian` instead splits a fraction into distinct unit fractions (`4/13 = 1/4 + 1/18 + 1/468`) with the greedy method. Exact big-number arithmetic throughout.
- `halcyon aliquot <number>... [--steps <n>]` follows aliquot sequences, where each term is the sum of the previous term's proper divisors, and says how each ends: perfect numbers (`6 → 6`), amicable pairs (`220 → 284 → 220`), sociable cycles (`12496` has a cycle of 5), sequences that fall into a cycle or reach 0, and open ones such as 276 that are still growing when the step limit (default 50, up to 1000) is hit. Numbers up to 10^12.
- `halcyon pell <n>... [--count <k>]` solves Pell's equation x² − n·y² = 1 exactly for any non-square n up to 10^6, using the continued fraction of √n (the same code as `cfrac`): `halcyon pell 61` gives the notoriously large x = 1766319049, y = 226153980, and `--count` (up to 50) lists further solutions generated from the first.
- `halcyon partition <n>... [--distinct] [--largest <k>] [--limit <m>]` counts and lists the integer partitions of a number, the ways to write it as a sum of positive whole numbers ignoring order: `halcyon partition 5` lists all 7 (`5`, `4 + 1`, `3 + 2`, …), and `halcyon partition 100 --limit 0` just counts 190569292 of them. `--distinct` requires every part to differ, `--largest` caps the biggest part, and `--limit` (default 20) caps how many are listed. Numbers up to 1000, counted exactly.
- `halcyon stirling <n>... [--kind second|first|bell]` prints row n of the Stirling numbers, exact for n up to 200: the default second kind counts the ways to split n items into k non-empty groups (`halcyon stirling 5` gives `0 1 15 25 10 1`), `--kind first` counts permutations with k cycles (`0 24 50 35 10 1`), and `--kind bell` gives the Bell number, the ways to partition n items any way at all (`B(10) = 115975`).
- `halcyon dyck <pairs>... [--draw] [--limit <m> | --index <k>]` counts and lists the balanced strings of n pairs of parentheses, whose number is the Catalan number (`halcyon dyck 3` lists `((()))`, `(()())`, `(())()`, `()(())`, `()()()`). `--draw` shows each one as a mountain range of `/` and `\`, `--limit` caps the listing (default 20; `0` only counts, exactly, up to 200 pairs), and `--index` jumps straight to the k-th string in dictionary order without listing the ones before it.
- `halcyon gray <number>... [--decode]` converts whole numbers of any size to reflected binary Gray code, where neighbouring numbers differ in a single bit (`halcyon gray 5` gives `101 → 111`), and `--decode` converts back. `halcyon gray <bits> --table` lists every code of that width (1 to 12 bits) next to its ordinary binary, so the one-bit-at-a-time walk is visible.
- `halcyon zeckendorf <number>... [--code]` writes positive whole numbers (up to 300 digits) as the unique sum of non-consecutive Fibonacci numbers, Zeckendorf's theorem: `halcyon zeckendorf 100` gives `100 = 89 + 8 + 3`, and `--code` prints the 0/1 Fibonacci-base digits instead (`1000010100`), which never contain two adjacent 1s.
- `halcyon checkdigit <digits>... [--scheme luhn|isbn13|isbn10|verhoeff|damm] [--validate]` appends the check digit that guards an identifier against typing mistakes, or with `--validate` verifies a number that already has one (printing the expected digit when it is wrong, and exiting with status 1 if any number is invalid so it works in scripts). `halcyon checkdigit 7992739871` gives the Luhn number `79927398713` used by payment cards, `--scheme isbn13` and `isbn10` handle book numbers (including the `X`; hyphens and spaces are ignored), and `verhoeff` and `damm` are the two schemes that catch every single-digit error and every swap of neighbouring digits.
- `halcyon prng [--algorithm splitmix64|pcg32|xorshift32|ansic|randu|middle-square] [--seed <n>] [--count <n>] [--scatter]` runs small pseudo-random number generators from a seed and prints their raw output, repeatably (`halcyon prng --algorithm randu --count 3` gives IBM's notorious `65539 393225 1769499`). The strong generators (SplitMix64, PCG32, xorshift32) reproduce their published reference vectors, while `middle-square` (von Neumann's 1946 method) soon collapses to zero. `--scatter` plots 3000 consecutive pairs (x, next x) on a grid, which can expose the lattice structure of weak linear generators such as `randu` and `ansic` (their pairs lie on a small set of straight lines) while a good generator looks like uniform noise.
- `halcyon digits <pi|e|sqrt2|phi> [--count <n>] [--group <n>] [--find <digits>]` prints the decimals of a constant, computed exactly with big integers (up to 5000, default 50), in groups of `--group` (default 10, 0 for none), and with `--find` says where a digit string such as a birthday first appears (`halcyon digits pi --count 1000 --find 999999` finds the Feynman point at decimal 762).
- `halcyon factor <number>... [--divisors] [--totient] [--ascii]` splits whole numbers from 2 to 10^12 into prime factors (`360: 2^3 × 3^2 × 5`, or `97: prime`), one line per number. `--divisors` also lists every divisor, `--totient` the count of numbers up to it that share no factor with it, and `--ascii` writes `*` instead of `×`.
- `halcyon lua (-e <code> | <file> | -)` runs a Lua script that generates text (code from the command line, a file, or
  standard input with `-`). `print` writes a line; the `halcyon` table offers `halcyon.lorem_words(n [, seed])`,
  `halcyon.lorem_sentences(n [, seed])`, `halcyon.lorem_paragraphs(n [, seed])`, `halcyon.markov(sample, words [, seed [, order]])`, `halcyon.pattern(pattern [, seed])`, `halcyon.banner(text)`, `halcyon.cipher(method, text [, shift-or-key [, decode]])`, `halcyon.madlib(story [, seed])`, `halcyon.words(text)`, `halcyon.sentences(text)`, `halcyon.table(csv)`, `halcyon.maze(width, height [, seed [, solve]])`, `halcyon.wordsearch(words, size [, seed])` (words separated by spaces), `halcyon.diff(before, after)`, `halcyon.grammar(grammar [, start [, seed]])`, `halcyon.lsystem(axiom [, rules [, generations]])` (rules written `A=AB,B=A`), `halcyon.terrain(width, height [, seed])`, `halcyon.automaton(rule, width, generations [, seed])` (a random start row when a seed is given), `halcyon.dice(expression [, seed])` (the total), `halcyon.calendar(year, month)`, `halcyon.tree(outline [, ascii])`, `halcyon.json(json [, path])` (the value as text), `halcyon.replace(text, regex, replacement)`, `halcyon.wrap(text, width)`, `halcyon.frame(text [, style [, padding [, title]]])`, `halcyon.rotate(text [, quarter_turns [, flip_horizontal [, flip_vertical]]])`, `halcyon.spiral(text [, anticlockwise])`, `halcyon.codec(format, text [, decode])`, `halcyon.rle(text [, decode])`, `halcyon.bwt(text [, decode])` (the `row:text` Burrows–Wheeler form), `halcyon.mtf(text [, decode])` (space-separated move-to-front numbers), `halcyon.lzw(text [, decode])` (space-separated LZW codes), `halcyon.hamming(text [, decode [, damage [, seed]]])` (7-bit Hamming words; decoding repairs them), `halcyon.scramble(text [, mode [, seed]])`, `halcyon.typo(text [, percent [, seed]])`, `halcyon.paint(text [, scheme [, by]])`, `halcyon.grep(text, regex [, invert [, context]])`, `halcyon.hash(text [, algorithm])`, `halcyon.crc(text [, algorithm [, upper]])` (a checksum such as `crc32`, as hex), `halcyon.soundex(word [, algorithm])` (the phonetic code, `soundex` or `refined`), `halcyon.soundex_groups(text [, algorithm])` (one `code: words` line per group of sound-alikes), `halcyon.trie(text [, prefix [, limit]])` (the words that start with the prefix, one per line, alphabetically), `halcyon.bloom(text, word [, bits [, hashes]])` (`true` if a Bloom filter of the text says the word is probably present), `halcyon.freq(text [, by [, top [, ignore_case]]])`, `halcyon.match(preferences [, second_proposes])` (the stable pairs, one `first-second` per line) and `halcyon.match_stable(preferences [, second_proposes])` (whether the matching has no blocking pair), `halcyon.classify(training, text)` (the most likely label of `text` after learning from `label: text` lines), `halcyon.classify_probability(training, text, label)` (that label's probability, 0 to 1) and `halcyon.classify_accuracy(training)` (leave-one-out accuracy), `halcyon.pca(table [, standardise])` (one `PCn share% loadings...` line per principal component) and `halcyon.pca_share(table [, component [, standardise]])` (that component's share of the variance, 0 to 1), `halcyon.viterbi(model, observations)` (the most likely hidden states, space separated, for a hidden Markov model written as for `halcyon viterbi` and space-separated observations, with `halcyon.viterbi_probability(...)` for that path's probability and `halcyon.viterbi_likelihood(...)` for the total probability of the observations), `halcyon.separate(points [, method])` (the picture of the line learned between two labelled groups of `x y label` lines, `method` being `logistic` or `perceptron`), `halcyon.separate_accuracy(points [, method])` (the share of points on the right side, 0 to 1) and `halcyon.separate_side(points, x, y [, method])` (the label on the side of the line a new point falls), `halcyon.id3(table)` (the decision tree learned from a table with a header of feature names then the label, drawn as indented text), `halcyon.id3_predict(table, values)` (the label for space-separated feature values) and `halcyon.id3_accuracy(table)` (the share of training rows labelled correctly, 0 to 1), `halcyon.density(points, radius [, min])` (the DBSCAN cluster sizes, comma separated, in discovery order) with `halcyon.density_noise(...)` (how many points belong to no cluster), `halcyon.knn(training, x, y [, k])` (the label a vote among the `k` nearest `x y label` training points gives the point) and `halcyon.knn_accuracy(training [, k])` (its leave-one-out accuracy, 0 to 1), `halcyon.cluster(points [, k [, seed]])` (k-means plot of `x y` lines, with `halcyon.cluster_sizes(...)` giving the sorted cluster sizes and `halcyon.cluster_elbow(points [, most_k [, seed]])` the sums of squares for k = 1 up), `halcyon.entropy(text [, by [, order]])` (bits per symbol as a number, `by` being `"characters"`, `"letters"` or `"words"`) and `halcyon.entropy_report(text [, by [, highest]])` (the same lines as the subcommand), `halcyon.inspect(text)`, `halcyon.anagram(text [, letters [, partial]])`, `halcyon.calc(expression)` (the number), `halcyon.plot(functions [, from [, to [, width [, height [, ymin [, ymax]]]]]])` (functions of `x` one per line), `halcyon.roots(f [, from [, to]])` (one root per line), `halcyon.integral(f, from, to)`, `halcyon.derivative(f, x)`, `halcyon.extremum(f [, from [, to [, maximize]]])` (`x value`) (limits may be numbers or expressions such as `"2*pi"`), `halcyon.fit(points [, degree [, digits]])` (points one `x y` pair per line; the equation, then the `R²` line), `halcyon.scatter(points [, degree [, width [, height]]])` (a text scatter plot, with the fitted curve when a degree is given), `halcyon.abtest_p(conv_a, visitors_a, conv_b, visitors_b)` (the two-sided p-value of the z-test comparing two conversion rates, with `halcyon.abtest_lift(...)` for B's relative lift over A and `halcyon.abtest_chance(... [, seed])` for the Bayesian probability that B is really better), `halcyon.sampsize(baseline, lift [, alpha [, power]])` (the visitors needed per group to detect a relative lift in a conversion rate), `halcyon.normal_cdf(z)` and `halcyon.normal_quantile(p)` (the standard normal distribution and its inverse), `halcyon.changepoints(series [, min_size [, sensitivity]])` (the indices where the series' level shifts, space separated, empty when steady), `halcyon.survival_median(observations)` (the Kaplan–Meier median survival time of `time [event]` lines, or `nil` when not reached), `halcyon.anova_p(groups)` (the one-way ANOVA p-value for one line of numbers per group), `halcyon.histogram(series [, bins])` (the bin counts, space separated), `halcyon.forecast(series [, ahead [, period]])` (the next values of a series, space separated, by Holt–Winters smoothing), `halcyon.outliers(series [, method [, threshold]])` (the indices of the outliers, space separated, `method` being `"tukey"`, `"zscore"` or `"mad"`), `halcyon.interpolate(points, x [, method])` (the value at `x` between `x y` points, `method` being `"spline"` (the default), `"linear"`, `"lagrange"` or `"nearest"`), `halcyon.correlate(points [, "spearman"])` (the Pearson or Spearman coefficient of `x y` lines), `halcyon.lp(program)` (the optimal values of a linear program written as for `halcyon lp`, space separated, or `nil` when it is infeasible or unbounded) and `halcyon.lp_value(program)` (its optimal objective, or `nil`), `halcyon.truth(expression)` (the truth table with its verdict), `halcyon.signal(tones [, samples [, rate [, seed [, shape [, offset [, noise]]]]]])` (tones written `"5:3 12:1.5"`; one sample per line) and `halcyon.spectrum(samples [, rate [, top [, window]]])` (the peak report, with `window` `"hann"` or `"rectangular"`), `halcyon.filter(series [, method [, window [, alpha]]])` (`method` one of `"moving-average"` (the default), `"moving-median"`, `"exponential"`, `"difference"`, `"cumulative-sum"`, `"z-score"` or `"min-max"`; one value per line) and `halcyon.autocorrelate(series [, maxLag])` (the series' period in samples, or `nil`), `halcyon.equivalent(first, second)` (`equivalent`, or `not equivalent: they differ when a=0, b=1`), `halcyon.ode(f, y0, x1 [, x0 [, steps [, "euler"|"heun"|"rk4"]]])` (the solution's value at `x1` of `dy/dx = f(x, y)`, as a number), `halcyon.lorenz([steps [, "xz"|"xy"|"yz" [, width [, height]]]])` and `halcyon.logistic([from [, to [, width [, height]]]])` (the attractor and bifurcation drawings), `halcyon.logistic_period(rate)` (the cycle length, 0 in chaos), `halcyon.epidemic(beta, gamma [, initial [, vaccinated [, days]]])` (the three-line SIR report), `halcyon.orbit([planets [, eccentricity [, orbits [, seed [, width [, height]]]]]])` and `halcyon.flock([boids [, steps [, seed [, width [, height]]]]])` (the drawings), `halcyon.pendulum(first, second [, seconds [, twin]])` (the path, with the twin overlaid when given), `halcyon.ising(size, temperature, sweeps [, seed [, ordered]])` and `halcyon.schelling(size, vacancy, tolerance, rounds [, seed])` (the drawings) with `halcyon.ising_magnetisation(...)` and `halcyon.schelling_segregation(...)` (the same arguments, returning the number a script can sweep over: the magnetisation per spin, and the average share of like neighbours), `halcyon.percolate(size, p [, seed])` and `halcyon.walk([steps [, selfAvoiding [, seed [, width [, height]]]]])` (the drawings), `halcyon.percolate_chance(size, p [, trials [, seed]])` (the share of grids the water crosses) and `halcyon.walk_spread([steps [, walks [, selfAvoiding [, seed]]]])` (the root-mean-square end distance), `halcyon.heat(size, spots, steps [, edge [, seed]])` (the plate drawn after `steps`, `edge` being `"insulated"` or `"cold"`) with `halcyon.heat_peak(...)` and `halcyon.heat_total(...)` (the same arguments, returning the hottest temperature and the total heat), `halcyon.morphogen(feed, kill [, steps [, seed [, width [, height]]]])` (Gray-Scott pattern as text) and `halcyon.morphogen_coverage(...)` (the same arguments, returning the fraction of the field that is pattern), `halcyon.ant([rule [, steps [, width [, height]]]])` (Langton's ant trail as text), `halcyon.ant_colours(...)` (the same arguments, returning the cell count of each colour, comma separated) and `halcyon.kuramoto([coupling [, spread [, time [, oscillators [, seed]]]]])` (the final synchrony r, 0 to 1), `halcyon.pendulum_divergence(first, second, seconds, twin [, distance])` (the seconds until the twin drifted that far apart, or `nil`), `halcyon.queue_wait(arrival [, service [, servers [, customers [, seed]]]])` (simulated mean wait, with `halcyon.queue_utilisation(...)` for how busy the servers were and `halcyon.queue_theory(arrival [, service [, servers]])` for the exact Erlang C wait, `nil` when unbounded), `halcyon.newton([degree [, relaxation [, width [, height [, real [, imaginary [, zoom]]]]]]])` (the Newton fractal as text, with `halcyon.newton_shares(...)` giving each root's share of the picture, comma separated), `halcyon.bandit(chances [, pulls [, seed]])` (one `strategy wins regret` line per strategy, for `chances` such as `'0.2 0.5 0.7'`) and `halcyon.bandit_regret(chances [, strategy [, pulls [, seed]]])` (the regret of `random`, `epsilon-greedy`, `ucb1` or `thompson`, the default), `halcyon.bezier(points [, width [, height]])` (points written `"0,0 1,3 4,3 5,0"`) and `halcyon.bezier_at(points, t)` (`"x,y"`), `halcyon.sat(clauses [, "solve"|"all"|"count" [, limit]])` (a model such as `a -b c`, or `nil` when unsatisfiable; `all` lists models, `count` gives their number), `halcyon.digest(text [, sentences])`, `halcyon.fuzzy(text, query [, within [, ignore_case]])`, `halcyon.simhash(text [, shingle])` (the 64-bit SimHash fingerprint as 16 hex digits) and `halcyon.simhash_distance(first, second [, shingle])` (how many of the 64 bits differ; small means near-duplicates), `halcyon.ladder(words, from, to)` (`a -> b -> c`), `halcyon.markdown(text [, format])` (`html` or `text`), `halcyon.cards([hands [, size [, seed [, ascii]]]])`, `halcyon.sandpile(size, grains)`, `halcyon.nonogram(width, height [, seed [, solution]])`, `halcyon.bracket(names [, shuffle_seed])` (names one per line), `halcyon.queens(size [, solution])`, `halcyon.mastermind(secret [, colors])` (Knuth's solution, one `guess exact misplaced` line per turn), `halcyon.mastermind_score(secret, guess)` (`exact misplaced`), `halcyon.voronoi([width [, height [, sites [, seed [, metric [, borders]]]]]])`, `halcyon.dla([width [, height [, particles [, stickiness [, seed [, plain]]]]]])`, `halcyon.chaos([sides [, ratio [, points [, width [, height [, seed [, no_repeat]]]]]]])`, `halcyon.tfidf(text [, "lines"|"paragraphs" [, top [, query]]])` (one line per document: its heaviest terms, or with a query the ranking), `halcyon.turing(rules [, tape [, max_steps]])` (the final tape; an error when the machine gets stuck or hits the limit), `halcyon.lightsout(board)` (the Lights Out board with `X` over the cells to press for the fewest presses, or `nil` when unsolvable), `halcyon.slide(tiles)` (a shortest solution of a sliding-tile puzzle as `U`/`D`/`L`/`R` blank moves, or `nil` when unreachable), `halcyon.roundrobin(names [, double])`, `halcyon.critical(tasks)` (the critical path of `name duration : dependency` lines, as `a -> b -> c`) with `halcyon.critical_length(tasks)` (the shortest project time) and `halcyon.critical_slack(tasks, name)` (how far that task can slip), `halcyon.chain(graph [, from [, steps]])` (a Markov chain over a weighted graph: one `node share` line per node, the long-run shares or, with `from`, the shares after `steps` moves) and `halcyon.chain_walk(graph, from [, length [, seed]])` (a random walk, space separated), `halcyon.graph(text [, mode [, from, to [, undirected]]])` (modes `sort`, `path`, `components`, `color`, plus `rank` with an optional damping as the third argument, `mst`, and `flow` with `from, to` as the third and fourth), `halcyon.elect(ballots [, method])`, `halcyon.rate(results [, method [, k]])` (one `player rating` line per player, best first, from `winner loser` lines; `method` `"elo"` or `"bradleyterry"`) and `halcyon.rate_odds(rating, opponent)` (the Elo chance the first beats the second, 0 to 1), `halcyon.matrix(text [, operation [, power]])`, `halcyon.huffman(text)`, `halcyon.hanoi([disks [, step]])`, `halcyon.knight([size])`, `halcyon.kwic(text, word [, width [, ignore_case]])`, `halcyon.align(first, second [, match [, mismatch [, gap [, ignore_case]]]])`, `halcyon.factor(number [, divisors])`, `halcyon.palindrome(text [, min [, top]])`, `halcyon.odds(expression [, width [, at_least]])`, `halcyon.life_fate(pattern [, limit])`, `halcyon.sudoku_solve(grid)`, `halcyon.maze_solve(maze)`, `halcyon.base(number [, to [, from]])`, `halcyon.digits(constant [, count])`, `halcyon.digit_find(constant, digits [, count])` (a position, or `nil`), `halcyon.gcd(a, b)` (the gcd with Bézout's coefficients), `halcyon.lcm(a, b)`, `halcyon.josephus(people [, skip])` (the elimination order, survivor last), `halcyon.cfrac(number)` (continued fraction terms, e.g. `"415/93"` gives `4 2 6 7`), `halcyon.egyptian(number)` (a sum of unit fractions), `halcyon.aliquot(n [, steps])` (the aliquot sequence), `halcyon.pell(n [, count])` (one `x y` solution per line), `halcyon.partitions(n [, largest [, distinct [, limit]]])` (one partition per line), `halcyon.partition_count(n [, largest [, distinct]])`, `halcyon.gray(n [, decode])` (Gray code of a number, or back with `true`), `halcyon.zeckendorf(n)` (its non-consecutive Fibonacci terms), `halcyon.stirling(n [, "first"])` (a Stirling row), `halcyon.bell(n)`, `halcyon.dyck(pairs [, limit])` (balanced parentheses, one per line), `halcyon.dyck_at(pairs, index)`, `halcyon.checkdigit(digits [, scheme])` (the check digit to append; schemes `luhn`, `isbn13`, `isbn10`, `verhoeff`, `damm`), `halcyon.check_valid(number [, scheme])` (true when the last digit is right), `halcyon.prng([algorithm [, seed [, count]]])` (one raw output per line; algorithms such as `splitmix64`, `pcg32` and `middle-square`), `halcyon.permute(words [, k [, combinations [, limit]]])`, `halcyon.magic([order])`, `halcyon.subset(numbers, target [, limit])`, `halcyon.lcs(a, b [, ignoreCase])`, `halcyon.assign(table [, maximize])` (the column given to each row of a cost table, 1-based and space separated, `0` for a row left out) with `halcyon.assign_total(table [, maximize])` (the total cost, or gain with `true`), `halcyon.knapsack("name:weight:value ...", capacity)` (the names chosen, one per line), `halcyon.ulam([size [, start]])` (the spiral with primes as `#`), `halcyon.montecarlo(experiment [, trials [, seed [, size]]])` (the final estimate and the exact value, space-separated; experiments `pi`, `buffon`, `birthday`, `monty`, `coupon`), `halcyon.is_prime(n)`, `halcyon.next_prime(n)`, `halcyon.prev_prime(n)` (numbers or digit strings up to about 3.3e24; `prev_prime` gives `nil` below 3, the others a boolean or text), `halcyon.rsa(p, q [, e [, message]])` (the line `e d n`, and the encrypted message on a second line when given; toy keys, not secure), `halcyon.modpow(base, exponent, modulus)` (numbers or digit strings, so big values keep every digit; returns the result as text), `halcyon.crt("r:m ...")` (the smallest solution and its modulus, or `nil` when contradictory), `halcyon.hull("x:y ...")` (the hull corners, then the area on the next line), `halcyon.tsp("name:x:y ..." [, open])` (the order, then the length on the next line), `halcyon.sorting(numbers [, algorithm])` (the list after each pass, then the comparison and swap counts), `halcyon.tictactoe(board)` (one `cell outcome` line per legal move, such as `5 win`), `halcyon.nim(heaps [, misere])` (the winning moves, one `take N from heap H` line each, empty when the position is lost), `halcyon.coins(amount [, "1,5,10,25"])` (the fewest coins, or `nil`), `halcyon.coin_ways(amount [, values])`, `halcyon.bingo([cards [, seed [, calls]]])`, `halcyon.nonogram_solve(puzzle)`, `halcyon.barcode(text [, scale [, height [, ascii]]])`, `halcyon.barcode_read(drawing)`, `halcyon.readability(text)`, `halcyon.minesweeper([width [, height [, mines [, seed [, reveal]]]]])`, `halcyon.cryptogram(text [, key-or-seed [, decode]])` (a string is a 26-letter key, a number a seed for a random key), `halcyon.sequence([kind [, count [, start]]])`, `halcyon.brainfuck(program [, input [, max_steps]])`, `halcyon.brainfuck_emit(text)`, `halcyon.crack(text [, method])` (the decoded text), `halcyon.wordle(words, clues)` (clues written `crane=bybbg slate=ggbbg`), `halcyon.wordle_score(guess, answer)`, `halcyon.boggle(board, words [, min_length])`, `halcyon.spell(text, dictionary [, suggestions])`,
  `halcyon.case(case, text)` and `halcyon.greeting([language])`. Scripts run in a sandbox with no file, operating-system or
  module access; a script error prints its message and exits with code 1.
  `halcyon lua -e 'for i = 1, 3 do print(halcyon.case("upper", halcyon.lorem_words(2, i))) end'`

### Greetings (the root command)

Halcyon prints a greeting to standard output: `Hello, World!` by default. Use
`--name` to greet someone else and `--salutation` to change the opening word:

```sh
dotnet run --project src/Halcyon -- --name Ada                      # Hello, Ada!
dotnet run --project src/Halcyon -- --salutation Howdy --name Ada   # Howdy, Ada!
dotnet run --project src/Halcyon -- --style excited                 # Hello, World!!!
dotnet run --project src/Halcyon -- --repeat 3                       # three lines
```

`--name` takes several names separated by commas and greets them together:
`--name Ada,Grace,Linus` prints `Hello, Ada, Grace and Linus!`.

`--time-of-day morning|afternoon|evening|night|auto` opens with "Good morning" and
so on; `auto` picks the part of the day from the local clock (morning 5-11,
afternoon 12-16, evening 17-20, night otherwise). `--at <hour>` (0 to 23, or 1 to 12 with `am`/`pm`) picks the same words from an hour you choose
(`--at 14` or `--at 2pm` says `Good afternoon`) and beats `--time-of-day` (so it can override a default from a config file or the environment). It beats `--language`'s plain
opening, but when the language has day-part greetings of its own (`spanish`, `french`, `german`, `italian`,
`portuguese`, `dutch`, `swedish`, `norwegian`, `finnish`, `czech`, `russian`, `indonesian`, `turkish`, `hungarian`, `danish`, `romanian`, `icelandic`, `catalan`, `slovak`, `bulgarian`, `lithuanian`, `estonian`, `latvian`, `croatian`, `slovenian`, `serbian`, `afrikaans`, `welsh`, `basque`, `esperanto`, `georgian`, `uzbek`, `kazakh`, `bengali`, `malay`, `tagalog`, `telugu`, `marathi`, `kannada`, `gujarati`, `punjabi`, `malayalam`, `sinhala`, `khmer` and `burmese`) the two combine: `--language french --time-of-day evening` says `Bonsoir`. Other languages fall back to the English
words. An explicit `--salutation` beats it.

`--on <day>` opens for a day of the week (`--on friday` says `Happy Friday`, or `Bon vendredi` with `--language french` — `spanish`, `french`, `german`, `italian`, `portuguese`, `dutch`, `swedish`, `hungarian`, `danish`, `catalan`, `slovak`, `icelandic`, `bulgarian`, `croatian`, `czech`, `norwegian`, `slovenian`, `russian`, `serbian`, `afrikaans`, `tagalog`, `galician`, `persian`, `esperanto`, `malay`, `telugu`, `marathi`, `kannada`, `gujarati`, `punjabi`, `malayalam`, `khmer` and `burmese` have day greetings of their own, other languages say the English ones, and `--on-for` and `--on-cycle` follow the language too; `--on auto` uses today's day; `--on 2026-12-25` uses the day of that date; `--list days` shows them). It beats
`--time-of-day`, `--at` and `--language` for the opening words, and an explicit `--salutation` beats it.

`--separator <text>` and `--terminator <text>` replace the punctuation a style
supplies (`--separator " - " --terminator "?"` prints `Hello - World?`); either
may be empty.

`--align left|center|right` places each line within a width (`--width <n>`, 1 to
200, default 80) by padding on the left, so no line ends in trailing spaces:
`--align right --width 20 --name Ada` prints `         Hello, Ada!`.

`--prefix <text>` and `--suffix <text>` put text before and after every line (a
bullet, a quote mark); `--prefix "* "` prints `* Hello, World!`. They sit inside
`--align`, which pads the whole framed line.

`--timestamp time|seconds|date|datetime|iso|long` puts the current time in front of every
line (`[14:05] Hello, World!`; `iso` gives `2026-12-14T14:05:07`, `long` gives
`Monday 14 December 2026, 14:05`); it stands for a `--prefix`, so the two cannot be
given together.

`--width auto` uses the number in the `COLUMNS` variable (kept between 1 and 200),
or 80 when it is missing or not a number.

`--stream stdout|stderr` sends greetings shown on the screen to standard output
(the default) or standard error, so they stay out of a pipe; it cannot be combined
with `--output` (unless `--dry-run` is given).

`--echo <n>` (1 to 10) says each greeting n times in a row where it stands (`--echo 2 --name Ada,Grace --group each`
prints Ada twice, then Grace twice), whereas `--repeat` repeats the whole set.

`--title-cycle Dr,Prof` hands titles out to the people greeted in turn (`Dr Ada`, `Prof Grace`, `Dr Linus`, ...); it needs
`--group each`, and people named in `--title-for` keep their own title without using up a turn.

`--title-for Ada=Dr,G*=Prof` puts a title before particular people's names (`Dr Ada`); it needs `--group each`,
takes patterns, and the title is written in `--case` but not in `--name-case` or `--case-for`.

`--echo-cycle 1,2,3` hands counts out to the people greeted in turn (Ada once, Grace twice, Linus three times, Ken once, ...);
it needs `--group each`, beats `--echo`, and people named in `--echo-for` keep their own count without using up a turn.

`--echo-for Ada=3,B*=2` gives particular people a count of their own (names may be patterns, the later entry wins,
and it needs `--group each`); everyone else keeps `--echo`.

`--skip-last <n>` leaves out the last n names (after `--skip`, before `--every`; leaving out everyone is an error).

`--prioritise Grace,A*` greets those people first, in that order (entries may be patterns, each name goes under
the first entry that picks it out, everyone else follows in their usual order); it runs after `--order` and
`--shuffle` and before `--skip`, `--every` and `--limit`, so `--prioritise Grace --limit 1` greets Grace.

`--tidy` collapses runs of white space inside names to one space (`Ada   Lovelace` becomes `Ada Lovelace`),
before every other name option so `--surname-first` and `--initials` see single spaces.

`--ascii-only` is a flag that leaves out names with any character outside plain ASCII (after `--unaccent`, so
`--unaccent --ascii-only` keeps `José` as `Jose` but drops `李雷`); leaving out everyone is an error.
`--unaccent` writes names without accents (`José Ångström` becomes `Jose Angstrom`, `ß` becomes `ss`); it
runs after `--rename` and before the length filters, so `--max-length` sees the plain spelling.

`--surname-first` writes each name surname first (`Ada Lovelace` becomes `Lovelace, Ada`), after
`--order` and before `--first-names`, `--last-names` and `--initials`. `--reverse-words` writes the words of each name
the other way round without a comma (`Ada Lovelace` becomes `Lovelace Ada`); it cannot be combined with `--surname-first`.

`--template-for 'Ada={name}, welcome back!;G*=Dear {name}'` (pairs are separated by semicolons, since templates use commas) writes particular people's lines from templates of their own (the
same placeholders as `--template`; names may be patterns, the later entry wins; it needs `--group each`),
while everyone else keeps the usual line. Names are matched as they are greeted, so after `--title-for` a
title is part of the name.

`--style-for 'Ada=shout,G*=question'` punctuates particular people's lines in styles of their own (names may be
patterns, the later entry wins); everyone else keeps the usual style. It needs `--group each`, cannot be combined with
`--format`, and `--template-for` beats it for the people it names.

`--mark-for 'Ada=*,G*=>>'` puts a mark and a space before particular people's lines (names may be patterns, the later
entry wins), for example `* Hello, Ada!`. The mark goes inside any `--prefix` or `--number` and works with every
`--style`, `--template` and `--format`; it needs `--group each`.

`--tag-for 'Ada=(vip),G*=<-'` puts a space and a tag after particular people's lines (names may be patterns, the later
entry wins), for example `Hello, Ada! (vip)`. The tag goes inside any `--suffix` and combines with `--mark-for`; it needs
`--group each`.

`--tag-cycle '(a),(b)'` hands tags out after the lines of the people greeted in turn (`Hello, Ada! (a)`, `Hello, Grace! (b)`, ...),
starting over after the last; it needs `--group each`, and `--tag-for` beats it for the people it names (who use up no turn).

`--mark-cycle '*,+,-'` hands marks out to the people greeted in turn (`* Hello, Ada!`, `+ Hello, Grace!`, ...), starting
over after the last; it needs `--group each`, and `--mark-for` beats it for the people it names (who use up no turn).

`--style-cycle classic,shout,question` punctuates people's lines in the named styles in turn
(`Hello, Ada!`, `Hello, Grace!!`, `Hello, Linus?`, ...); it needs `--group each` and cannot be combined with
`--style`, `--separator`, `--terminator`, `--format`, `--template` or `--template-cycle`, but `--template-for`
beats it for the people it names.

`--template-cycle 'Hi, {name};Dear {name}'` hands templates out to the people greeted in turn (`Hi, Ada`,
`Dear Grace`, `Hi, Linus`, ...), starting over after the last; entries are separated by semicolons, it needs
`--group each`, cannot be combined with `--style`, `--separator`, `--terminator` or `--format`, `--template-for`
beats it (people with a template of their own do not use up a turn), and it beats `--template`. With `--repeat` the rotation carries on across rounds.

`--header <text>` and `--footer <text>` write one line before the first greeting
and after the last (a footer only after a successful run), to the screen or the
`--output` file; either may be empty for a blank line, and neither is counted by
`--summary`. They can count what is printed: `{count}` (greetings in a round), `{rounds}` (the
`--repeat` count), `{total}`, and the people greeted, `{first}` and `{last}`, everyone greeted, `{names}`, the same list in capitals, `{upper}`, the same list alphabetically, `{sorted}`, their initials run together, `{initials}` (`AGL`), the number of characters in all the names, `{letters}`, the number of words in all the names, `{words}`, and the longest and shortest names, `{longest}` and `{shortest}` (the first of equal length), the names that come first and last alphabetically, `{earliest}` and `{latest}`, the number of different names ignoring case, `{distinct}`, the number of names that read the same backwards, `{palindromes}` (`Ada`), the one in the middle of the list, `{middle}` (the earlier of two), everyone greeted from last to first, `{reversed}`, and the number of vowels (a, e, i, o, u) in all the names, `{vowels}`, the number of other letters, `{consonants}`, and the average name length to one decimal, `{average}` (`4.3`) (one comma-separated list with `--group each`; the single phrased line otherwise); `{date}` (`2026-12-14`), `{time}` (`09:30`), `{year}` (`2026`), `{weekday}` (`Monday`), `{month}` (`December`) and `{day}` (`14`) give the moment of the run;
`--round-header <text>` writes a line before each round of a `--repeat`, and `{round}` in it is the number of the
round (`--repeat 2 --round-header "Round {round} of {rounds}"` gives `Round 1 of 2` before the first round and `Round 2 of 2`
before the second); `--round-footer <text>` does the same after each round; `--round-order same|rotate|alternate` changes the order of the names from round to round of a `--repeat`
(`rotate` starts each round one name later, `A B C` then `B C A`; `alternate` reverses every second round; lines are numbered
by place in each round); `--round-divider <text>` writes a line between the rounds only (after any
`--round-gap` blank lines), where `{round}` is the number of the round that follows; the other placeholders work as in `--header`, and
`{round}` is refused in `--header` and `--footer`.
`--footer "Greeted {count}"` prints `Greeted 3` after three
names with `--group each`, and `{{` and `}}` write braces (any other brace is an error).

`--indent <n>` (0 to 40) puts that many spaces before every line, outside the
number, prefix and alignment (`   1. Hello, Ada!`).

`--clip <n>` (3 to 200) cuts each finished line to n visible characters, ending a cut
line with `...` (`--clip 8 --name Ada` prints `Hello...`). It counts the number, prefix,
indent and padding too, and leaves shorter lines alone.

`--fill <char>` pads an aligned line with that one character instead of spaces
(`--align right --width 20 --fill .` gives `.........Hello, Ada!`); it needs `--align`.

`--number dot|paren|bracket|roman|letter|hash|colon|upper-roman|upper-letter|padded|dash|slash|arrow|pipe|star|plus|equals|tilde|caret|percent|at|dollar|bang` numbers the lines of each round (`1. Hello, Ada!`,
`2) Hello, Grace!`, `[3] Hello, Linus!`, `iv. Hello, Alan!`, letters: `c. Hello, Ada!`, `#5 Hello, Ada!` or `6: Hello, Ada!`; `padded` gives `07. Hello, Ada!`, `dash` gives `3 - Hello, Ada!`, `slash` gives `3/ Hello, Ada!`, `arrow` gives `3> Hello, Ada!`, `pipe` gives `3| Hello, Ada!`, `star` gives `3* Hello, Ada!`, `plus` gives `3+ Hello, Ada!`, `equals` gives `3= Hello, Ada!`, `tilde` gives `3~ Hello, Ada!`, `caret` gives `3^ Hello, Ada!`, `percent` gives `3% Hello, Ada!`, `at` gives `3@ Hello, Ada!`, `dollar` gives `3$ Hello, Ada!`, `bang` gives `3! Hello, Ada!`, `upper-roman` and `upper-letter` give `XIV.` and `C.`); the number comes before any `--prefix`, and a `--repeat`
starts counting again each round. `--number-from <n>` (1 to 1000) starts the count
at n instead of 1, and `--number-step <n>` (1 to 100) counts in steps of n
(`--number-from 10 --number-step 10` gives 10, 20, 30...); `--number-width <n>` (1 to 6) pads numbers
with zeros to n digits (`--number-width 3` gives `001.`, `002.`; Roman numerals and letters are not padded); `--number-restart <n>` (1 to 1000) starts the
count over after every n lines (`--number-restart 2` gives 1, 2, 1, 2, 1...); the flag `--number-down` numbers the lines from
the last to the first, so the first line carries the highest number (3., 2., 1.), and works
within each block when combined with `--number-restart`.

`--format xml` writes `<greeting salutation="Hello" recipient="Ada">Hello, Ada!</greeting>`
(reserved characters escaped). `--format html` writes `<li>Hello, Ada!</li>` (escaped), ready to paste into a `<ul>`. `--format yaml` writes each greeting as a YAML list item,
`- {salutation: "Hello", recipient: "Ada", text: "Hello, Ada!"}`, so a run is a YAML list.
`--format csv` writes `Hello,Ada,"Hello, Ada!"` (salutation, recipient, sentence;
quoted as RFC 4180 says). `--format json` writes each greeting as one line of JSON for other programs to
read: `{"salutation":"Hello","recipient":"Ada","text":"Hello, Ada!"}` (non-ASCII
text is escaped, so the line is plain ASCII). `--style`, `--separator` and
`--terminator` do nothing to it and are refused alongside it; `--prefix`,
`--number` and `--align` still apply.

`--config <file>` reads options from a file of `name=value` lines (`style = formal`;
blank lines and `#` comments are skipped). Any option but `--list` can be set
this way, written without its dashes. Precedence, highest first: arguments,
the config file, environment variables, the defaults. A file that cannot be
read, a line that is not `name=value`, or a bad value (which is blamed on the
file) is a usage error with exit code 2.

`--output <file>` writes the greetings to a file (replacing it) instead of the
screen; `-` means the screen. If the file cannot be written, `halcyon` says why
on standard error and exits with code 1. `--output-mode append` adds to the
file instead of replacing it (`replace` is the default). `--dry-run` is a flag
(it takes no value and cannot be set in a config file): the greetings are shown
on the screen and nothing is written, and when `--output` was given `halcyon`
says on standard error that nothing was written to that file.

`--group initial` greets the names that start with the same letter together, one line
per letter (`--name Ada,Grace,Anna --group initial` prints `Hello, Ada and Anna!` then
`Hello, Grace!`; the letters keep the order they first appear in, after any `--order`).
`--group surname` does the same for people who share a last word (`Ada Lovelace and Bo
Lovelace`, then `Grace Hopper`).
`--group each` greets every name on a line of its own instead of together:
`--name :user` (alone or in a list, `--name :user,Ada`) greets the person running
the program, from `USER` (or `USERNAME`), and `:host` greets the computer, from
`HOSTNAME` (or `COMPUTERNAME`); it is a usage error when none of those is set.

`--name @guests.txt` reads the names from a file, one per line (like `--name -`
for standard input); a file that cannot be read is a usage error. `--only Ada,Grace` keeps just those names (before `--exclude`; the typed order
stays), and takes `@file` too. `--exclude
@blocked.txt` reads the names to leave out from a file the same way (an empty
file excludes nobody).

`--per-line <n>` greets n names on each line, in between: `--name Ada,Grace,Linus --per-line 2`
prints `Hello, Ada and Grace!` then `Hello, Linus!` (`--conjunction` and `--oxford-comma` apply
to each line; it cannot be combined with `--group each`, which is `--per-line 1`).
`--name Ada,Grace --group each` prints `Hello, Ada!` then `Hello, Grace!`.
`--order ascending` or `descending` sorts several names (ignoring case) before
they are greeted; `reversed` flips the typed order without sorting; `shortest` and `longest` order
by length (ties keep the typed order); `surname` sorts by the last word of each name; `length-alpha` sorts by length and then alphabetically; `short-long` alternates the shortest name with the longest, then the next shortest with the next longest (`Al Bobby Cy Dorothy` becomes `Al Dorothy Cy Bobby`); `distinct-letters` puts the names using the most different letters first (`Anna Grace` becomes `Grace Anna`; ties keep the typed order); `last-letter` sorts by the last letter of each name, ignoring case (`Bo Ada Cy` becomes `Ada Bo Cy`); `palindromes` greets the names that read the same backwards (`Ada`, `Anna`) before the rest, each group in the typed order; `consonants` puts the names with the most consonants first (ties keep the typed order); `rotated` moves the first name to the end (`A B C D` becomes `B C D A`); `middle-out` starts with the middle name and works outwards, the opposite of `outside-in` (`A B C D E` becomes `C D B E A`); `vowels` puts the names with the most vowels first (ties keep the typed order); `interleaved` weaves the first half of the typed order with the second (`A B C D E F` becomes `A D B E C F`); `outside-in` alternates between the two ends of the typed order (`A B C D` becomes `A D B C`); `given`
keeps the typed order (the default). `--unique` is a
flag that greets each name once, ignoring case and keeping the first spelling:
`--name Ada,ada,Grace --unique` greets `Ada and Grace`. `--limit <n>` (1 to 1000)
greets only the first n names, after `--unique` and `--order` have been applied.
`--exclude Ada,Bob` leaves those names out (ignoring case) before ordering and
limiting; leaving out everyone is a usage error. `--skip <n>` drops the first n
names (after ordering, before `--limit`), so `--skip 1 --limit 2` picks a window. `--title <text>` puts a title in front of every name once the other options have
shaped it (`--title Dr --name Ada,Grace` greets `Dr Ada and Dr Grace`).
`--tail <n>` keeps only the last n names (after `--limit`), so `--order ascending
--tail 1` greets the name that sorts last. `--shuffle <seed>` mixes up the names; the same seed (0 up to 2147483647) and names
always give the same order, so a run can be repeated (it runs after `--order`).
`--only`, `--exclude` and the old names of `--rename` may be patterns, with `*` for any run of characters and `?` for
one (`--only 'A*'`, `--exclude '*son'`, `--rename 'Rob*=Bob'`), the same patterns the per-person options use.
`--rename <pairs>` swaps names for others: comma-separated `old=new` pairs matched
ignoring case (`--rename Bob=Robert,Liz=Elizabeth`), applied after `--only` and
`--exclude`. `--min-length <n>` leaves out names shorter than n characters (after `--exclude`;
leaving out everyone is a usage error). `--max-length <n>` is the mirror image and leaves out names longer than n, so
`--min-length 3 --max-length 6` keeps names of 3 to 6 characters. `--min-words <n>` and `--max-words <n>` do the same for
the number of words, so `--max-words 1` keeps only single-word names and `--min-words 2` only full names. `--contains <text>` keeps only names containing the text, ignoring case
(`--contains an` keeps `Ana` and `Grant`); `--not-contains <text>` is the opposite and leaves them out (`--not-contains an` keeps `Bo`). `--starts-with <text>` keeps only names that begin with the text, ignoring case
(`--starts-with g` keeps `Grace`). `--initial-in <letters>` keeps only names whose first letter is one of the letters (`--initial-in AEIOU`
keeps `Ada` and `Ola`). `--not-starts-with <text>` and `--not-ends-with <text>` leave out the names that begin or end with the text
(`--not-starts-with g` drops `Grace`). `--ends-with <text>` keeps only names that end with the text (`--ends-with ce`
keeps `Grace`). `--every <n>` keeps every nth name, starting
with the first (after `--skip`, before `--limit`), so `--every 2` greets the 1st,
3rd, 5th… name.
`--truncate <n>` cuts each name longer than n characters and adds `...`:
`--name Alexander --truncate 4` greets `Alex...`.

`--conjunction <word>` changes the word before the last of several names greeted
together: `--name Ada,Grace,Linus --conjunction "&"` greets `Ada, Grace & Linus`. The flag `--oxford-comma` adds a comma before it
for three or more names: `Ada, Grace, and Linus`.

`--round-gap <n>` (0 to 10) puts that many blank lines between the rounds of
`--repeat` (not after the last); the blank lines go wherever the greetings go.

`--check` is a flag that only validates: the arguments, config file, environment
and names file are read and checked as usual, but nothing is printed or written.
It exits 0 when everything is valid and 2 with the usual message when not, so
scripts can test a command line first.

`--first-names` is a flag that greets each name by its first word (`Ada Lovelace`
becomes `Ada`), before `--initials` and `--truncate`.

`--last-names` is the same for the last word (`Ada Lovelace` becomes `Lovelace`);
it cannot be combined with `--first-names`.

`--initials` is a flag that greets each name by its initials (`Ada Lovelace`
becomes `A.L.`), before `--truncate` is applied.

`--summary` is a flag: after a successful run it says on standard error how many
lines were printed, for how many different people and, when `--repeat` is used, how many rounds
(`halcyon: printed 4 lines (2 people, 2 rounds).`; a single line is just `printed 1 line.`), whether they went
to the screen or a file.

`--name -` reads the names from standard input, one per line, so
`printf 'Ada\nGrace\n' | dotnet run --project src/Halcyon -- --name -` prints
`Hello, Ada and Grace!`.

`--language` opens the greeting in another language: `english` (default),
`spanish`, `french`, `german`, `italian`, `portuguese`, `chinese`, `vietnamese`,
`korean`, `lao`, `japanese`, `russian`, `hindi`, `dutch`, `swedish`, `polish`,
`turkish`, `swahili`, `greek`, `arabic`, `thai`, `hebrew`, `indonesian`, `czech`, `finnish`, `norwegian`, `hungarian`, `danish`, `romanian`, `icelandic`, `catalan`, `slovak`, `bulgarian`, `lithuanian`, `estonian`, `latvian`, `croatian`, `slovenian`, `serbian`, `afrikaans`, `tagalog`, `welsh`, `maltese`, `basque`, `galician`, `persian`, `esperanto`, `albanian`, `georgian`, `armenian`, `mongolian`, `uzbek`, `nepali`, `kazakh`, `bengali`, `tamil`, `urdu`, `malay` or `amharic`, `telugu`, `marathi`, `kannada`, `gujarati`, `punjabi`, `malayalam`, `sinhala`, `khmer`, `burmese` (`Hola, Ada!`). Each language may
also be given by its two-letter code (`--language fr`; `--list codes` shows them). With several names,
`--language` also chooses the word that joins the last two (`--language french --name Ada,Grace,Linus`
greets `Ada, Grace et Linus`) unless `--conjunction` says otherwise.

`--language-for Ada=french,Grace=german` greets those people in their own language
(with `--group each`; names match ignoring case, and naming someone who is not being
greeted is an error; languages may be given by code too, `--language-for Ada=ja`); everyone else keeps `--language`. An explicit `--salutation` overrides it. `--language auto` uses the language of
your locale (`LC_ALL`, `LC_MESSAGES` or `LANG`, such as `fr_FR.UTF-8` for
`french`), and `english` when it names none that is known; `HALCYON_LANGUAGE=auto` does the
same when no `--language` is given.

`--salutation-for Ada=Howdy,Grace=Ahoy` gives those people opening words of their own (it needs
`--group each`, beats `--language-for` for the same person, and is written in `--salutation-case`
and `--case`); naming someone who is not greeted is an error.

`--time-for Ada=night,Grace=2pm` opens for those people with the words of a part of the day, named or
given as an hour (`9`, `2pm`), whatever `--at` or `--time-of-day` says for everyone else (in the `--language`'s own day-part words when it has them, so `--language french --time-for Ada=evening` says `Bonsoir`); it needs
`--group each`. For the same person it beats `--language-for`, and `--salutation-for` beats it.

`--on-for Ada=friday,Grace=2026-12-25` opens for those people with the words of a day of the week, named or
given as a date, whatever `--on` says for everyone else; it needs `--group each`. For the same person it beats
`--time-for`, and `--salutation-for` beats it.

`--salutation-cycle Hi,Yo,Hey` does the same with opening words of your own (`Hi, Ada!`, `Yo, Grace!`, `Hey, Linus!`);
`auto` works inside the per-person day and time options too (`--on-for Ada=auto`, `--on-cycle monday,auto`,
`--time-for Ada=auto,Grace=night`, `--time-cycle auto,night`): it means today, or the part of the day it is now.

`--on-cycle monday,friday,2026-12-25` hands out days of the week (or dates) the same way (`Happy Monday, Ada!`,
`Happy Friday, Grace!`, ...). `--time-cycle morning,2pm,night` hands out parts of the day (or hours) the same way. Only one of the four cycle
options may be used at a time.

`--language-cycle french,german,spanish` hands the languages out to the people greeted in turn,
starting over after the last (Ada in French, Grace in German, Linus in Spanish, Ken in French); it needs
`--group each`, and people named in `--language-for` or `--salutation-for` keep their own opening without
using up a turn.

The names in `--language-for`, `--time-for`, `--on-for`, `--salutation-for` and `--case-for` may be patterns: `*` stands
for any run of characters and `?` for exactly one, so `A*=Ahoy` greets everyone whose name starts with A and
`*son=Hej` everyone whose name ends in son (quote them so the shell leaves the `*` alone). When several entries
match a person the later one wins, and a pattern that matches nobody is an error like any unknown name.

`--case-cycle upper,lower` writes the names of the people greeted in those cases in turn (`ADA`, `grace`, `LINUS`, ...), starting
over after the last; it needs `--group each`, and people named in `--case-for` keep their own case without using up a turn.

`--case-for Ada=upper,Grace=title` writes those people's names in their own case, the way
`--language-for` gives them their own language; it needs `--group each`, matches names without
regard to case, and naming someone who is not greeted is an error. Everyone else keeps `--name-case`.

`--salutation-case <case>` is the mirror image: it rewrites only the opening words, including
those from `--language-for` (`--salutation-case upper --name Ada` prints `HELLO, Ada!`), before `--case`.

`--name-case <case>` takes the same names but rewrites only the people's names, leaving the
opening words alone (`--name-case upper --name Ada` prints `Hello, ADA!`); with `--case` too, the name
case is applied first.

`--case upper|lower|title|swap|mocking|snake|kebab|camel|pascal|reverse|sentence|train|constant|dot|spaced|slash|cobol|flat|pascal-snake|pipe|upper-dot|colon` rewrites the letter case of the greeting's
words (`HELLO, ADA!`); `swap` flips each letter's case and `mocking` alternates
lower and upper (`hElLo, aDa!`); `snake` and `kebab` lower-case words and join them
with `_` or `-` (`good_morning, ada!`); `camel` and `pascal` run the words together with capital
letters (`goodMorning` or `GoodMorning`); `sentence` capitalises only the first letter of each part (`Good day, Ada!` rather than title case's `Good Day`); `constant` upper-cases the words and joins them with underscores (`GOOD_MORNING`); `dot` lower-cases them and joins them with full stops (`good.morning`); `flat` lower-cases the words and runs them together (`goodmorning`); `cobol` upper-cases them and joins them with hyphens (`GOOD-MORNING`); `pascal-snake` capitalises them and joins them with underscores (`Good_Morning`); `upper-dot` upper-cases them and joins them with full stops (`GOOD.MORNING`); `pipe` lower-cases them and joins them with vertical bars (`good|morning`); `colon` does the same with colons (`good:morning`); `slash` lower-cases them and joins them with slashes (`good/morning`); `spaced` puts a space between every character (`H e l l o`); `reverse` writes each word back to front (`olleH, adA!`); `train` capitalises each word and joins with hyphens (`Good-Day`).

`--repeat <times>` prints the greeting that many times (1 to 100).

`--examples` prints worked examples (each is checked by the tests to be a valid
command line) and exits.

`--list styles|cases|languages|times|days|groups|orders|alignments|output-modes|numberings|formats|options|timestamps|variables|placeholders|modifiers|codes|round-orders|per-person` prints the valid choices for an option (`options` lists every option, `variables` every environment variable, `placeholders` and `modifiers` what a `--template` can use, `codes` the two-letter language codes as `fr = french`, `per-person` the options that take `name=value` pairs), one
per line.

These options can also be set with an environment variable named
after them (`HALCYON_NAME`, `HALCYON_SALUTATION`, `HALCYON_STYLE`, `HALCYON_REPEAT`,
`HALCYON_CASE`, `HALCYON_LANGUAGE`, `HALCYON_GROUP`, `HALCYON_ORDER`,
`HALCYON_NUMBER`, `HALCYON_FORMAT`, `HALCYON_TIME_OF_DAY` and `HALCYON_ON` (both of which may be `auto`),
`HALCYON_ALIGN`, `HALCYON_WIDTH`, `HALCYON_PREFIX`, `HALCYON_SUFFIX`,
`HALCYON_SEPARATOR`, `HALCYON_TERMINATOR`); an argument on the command line overrides
the variable, and a blank variable is ignored.

`--help` (or `-h`) lists the options and `--version` prints the version
(`halcyon 1.0.0`); both exit successfully without greeting anyone.

`--template <text>` writes each line from your own template: `{salutation}` and `{name}`
are filled in (a colon and a `--case` name rewrites a part: `{name:upper}`) and
`{{`/`}}` write braces, so `--template "{salutation}, dear {name}!"`
prints `Hello, dear Ada!`. It must contain `{name}`, and cannot be combined with
`--style`, `--separator`, `--terminator` or `--format`; `--case`, `--prefix`, `--align`
and the other line options still apply.

`--style` picks the punctuation: `classic` (`Hello, World!`, the default),
`formal` (`Hello, World.`), `excited` (`Hello, World!!!`), `casual`
(`Hello World`), `question` (`Hello, World?`), `dramatic` (`Hello, World...`) or
`dash` (`Hello - World`), `colon` (`Hello: World`), `shout` (`Hello, World!!`), `surprised` (`Hello, World?!`), `cheerful` (`Hello, World! :)`), `wavy` (`Hello, World~`), `sparkle` (`Hello, World! *`), `hearty` (`Hello, World! <3`), `grin` (`Hello, World! :D`), `wink` (`Hello, World! ;)`) or `kiss` (`Hello, World! xo`).

An unknown option or style, a missing or blank value, or an option given twice prints the problem and a usage
line on standard error and exits with code 2.

## Testing

```sh
dotnet test
```

The same tests run on every push to `main` and on every pull request via
GitHub Actions (`.github/workflows/test.yml`).

## Project layout

- `src/Halcyon.Domain`: a separate project holding the domain model. It references nothing else, so the compiler enforces
  that the domain stays independent. Its numeric code is grouped by theme: `Calculation` (expressions, fractions, calculus, fitting, ODEs), `Calculation/NumberTheory`, `Calculation/Combinatorics`, `Calculation/Statistics` (distributions, significance tests, correlation, survival, resampling, histograms and outlier detection) and `Calculation/Signals` (number series: synthesis, filtering, spectra and autocorrelation).
- `src/Halcyon.Output`: a separate project for rendering and writing
  text (it depends only on the domain).
- `src/Halcyon.Application`: a separate project for running the application and
  reporting the outcome (it depends on the domain and output projects).

  Each project groups its types into namespaces that match its folders:

  | Project | Namespaces |
  | --- | --- |
  | `Halcyon.Domain` | `Sources`, `Construction`, `Rendering`, `Patterns` |
  | `Halcyon.Output` | `Writers`, `Sinks`, `Formatting`, `Terminals`, `Concurrency` |
  | `Halcyon.Application` | `Delivery`, `Commands`, `ExitCodes`, `Failures` |

- `src/Halcyon.Scripting`: a separate project that wraps the Lua interpreter (MoonSharp) in a sandboxed
  `LuaEngine`; nothing else references the Lua library.
- `src/Halcyon`: the executable, holding `Composition` (wiring it all
  together: `Hosting` runs the application, `Cli` parses the command line and
  `Cli/Choices` holds the named choices behind `--style`, `--case` and the rest, `Cli/Options` reads each group of options, and `Subcommands` holds the shared subcommand machinery (`ISubcommand`, the catalogue, argument and input handling) with the commands in three folders: `Generators`, split into `Prose` (`lorem`, `markov`, `pattern`, `banner`, `madlib`, `grammar`, `acrostic`), `Games` (`nim`, `tictactoe`, `cards`, `bingo`, `dice`, `odds`), `Puzzles` (`wordsearch`, `maze`, `maze-solve`, `sudoku`, `sudoku-solve`, `nonogram`, `nonogram-solve`, `queens`, `minesweeper`, `hanoi`, `lightsout`, `slide`, `peg`, `mastermind`, `magic`, `knight`), `Simulations` (`life`, `life-fate`, `mandelbrot`, `ulam`, `pascal`, `terrain`, `automaton`, `lsystem`, `sandpile`, `montecarlo`, `voronoi`, `dla`, `chaos`, `lorenz`, `logistic`, `epidemic`, `orbit`, `flock`, `pendulum`, `ising`, `schelling`, `percolate`, `walk`, `heat`, `morphogen`) `Mathematics` (`calc`, `truth`, `plot`, `numeric`, `ode`, `bezier`, `signal`, `rpn`, `sequence`), `NumberTheory` (`base`, `factor`, `prime`, `gcd`, `crt`, `modpow`, `rsa`, `digits`, `cfrac`, `pell`, `aliquot`, `gray`, `zeckendorf`, `checkdigit`, `prng`), `Combinatorics` (`coins`, `permute`, `partition`, `stirling`, `dyck`, `subset`, `knapsack`, `tsp`, `hull`, `sorting`, `josephus`, `sat`) and `Utilities` (`calendar`, `uuid`, `cron`, `brainfuck`, `turing`), `Transforms`, split into `Layout` (`frame`, `spiral`, `rotate`, `wrap`, `columns`, `table`, `chart`, `bracket`, `tree`, `paint`, `roundrobin`, `markdown`), `Analysis` (`stats`, `freq`, `inspect`, `hash`, `tfidf`, `fit`, `spectrum`, `filter`, `entropy`, `autocorrelate`, `grep`, `diff`, `fuzzy`, `kwic`, `compare`, `readability`, `palindrome`, `align`, `spell`, `digest`, `anagram`, `json`, `ladder`, `graph`, `matrix`, `elect`, `boggle`, `wordle`), `Encoding` (`cipher`, `cryptogram`, `barcode`, `barcode-read`, `crack`, `huffman`, `codec`, `rle`, `bwt`, `mtf`, `scramble`, `typo`, `passphrase`) and `Editing` (`lines`, `replace`, `template`, `haiku`) and `Scripting` (`lua`, `pipe`), `Cli/Assembly` combines those readers into the request: what is said, how a line looks and how it is delivered) In the domain, `Analysis` holds the text and frequency analysers and its `Learning` folder holds the trainable models (`KMeansClustering`, `NaiveBayesClassifier`, `HiddenMarkovModel`).
  and the entry point.
- `tests/Halcyon.Tests`: unit tests, mirroring the same folders.

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md), the [Code of Conduct](CODE_OF_CONDUCT.md) and
[GOVERNANCE.md](GOVERNANCE.md). To report a vulnerability, see [SECURITY.md](SECURITY.md);
for help, see [SUPPORT.md](SUPPORT.md); for behaviour changes between commits, see
[UPGRADING.md](UPGRADING.md); credits are in [ACKNOWLEDGEMENTS.md](ACKNOWLEDGEMENTS.md).

## License

[MIT](LICENSE).
