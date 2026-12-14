# Upgrading

Halcyon has no versioned releases: `main` is the only supported line (see
[SECURITY.md](SECURITY.md)). This guide therefore lists notable behaviour changes
by topic, newest first, so you can tell whether updating to a newer commit
affects your command lines, config files or `HALCYON_*` variables.

To upgrade, pull the latest `main`, run `dotnet test`, and re-run your commands.
Existing options are never removed; they may only be extended.

## Behaviour changes

### `*` and `?` in names are patterns

In `--only`, `--exclude` and the old names of `--rename` (and in the names of the per-person options such as
`--language-for`), `*` and `?` now stand for any run of characters and for one character. A name that really
contains one of those characters is no longer matched literally.

### `--header` and `--footer` treat braces specially

`{count}`, `{rounds}` and `{total}` are now filled in with numbers, and `{{`/`}}` write braces. Any
other `{` or `}` in a header or footer is an error, so text that used braces must double them.

### Name filters count visible characters

`--min-length`, `--max-length`, `--truncate` and similar options now count
visible characters (Unicode text elements) rather than UTF-16 code units, so an
accented letter or emoji counts as one. Names that are only ASCII are unaffected.

### Bad option values are reported before any name step runs

When an option value is invalid (for example `--limit abc`) it is reported
immediately, before names are filtered. Previously an earlier step that emptied
the list could hide the problem.

### `--at` accepts 12-hour times

`--at 2pm`, `--at 12am` and so on are now valid in addition to `0` to `23`. The
error message for a bad hour mentions the new form; scripts that matched the old
text should be updated.

### `--language` accepts two-letter codes

`--language fr` is the same as `--language french`, and `--language-for` accepts
codes too. The "Unknown language" message still lists names only.

### `--case` gains `sentence` and `train`

New names were added to the `--case` list, so the "Unknown case" message and
`--list cases` output are longer. Existing cases behave as before. Note that
`reverse` and `sentence` apply to each part (word) of the greeting.

### Output guard refuses control characters

Lines containing control characters, including tabs, are refused, so options such
as `--prefix`, `--separator` and `--template` cannot introduce tabs. `--format`
offers `text`, `json`, `csv`, `xml` and `yaml`.

## Day parts in other languages

`--time-of-day` and `--at` used to replace the `--language` word with English
("Good evening") whatever the language. For `spanish`, `french`, `german`, `italian`, `portuguese`, `dutch`, `swedish`,
`norwegian`, `finnish`, `czech`, `russian`, `indonesian` and `turkish` they now combine: `--language french --time-of-day evening` says `Bonsoir`.
Other languages still get the English words. Pass `--salutation` to pin exact words.

The same goes for days of the week: `--language french --on friday` (and `--on-for`, `--on-cycle`) now says
`Bon vendredi` instead of `Happy Friday` for `spanish`, `french`, `german`, `italian` and `portuguese`.

## `--summary` wording

`--summary` used to say only `halcyon: printed 4 lines.` Runs of more than one line
now add the number of different people and, with `--repeat`, the rounds:
`halcyon: printed 4 lines (2 people, 2 rounds).` A single line is unchanged
(`printed 1 line.`). Scripts that match the whole message should match the
`printed N line(s)` start instead.

## Configuration precedence

Arguments beat a `--config` file, which beats `HALCYON_*` environment variables,
which beat defaults. This order has not changed. Two known gaps: an environment
default such as `HALCYON_GROUP=each` clashes with an explicit `--per-line`, and
`--timestamp` together with a config problem does not blame the config file.

## Reporting upgrade problems

If an update breaks something that is not listed here, please open an issue (see
[SUPPORT.md](SUPPORT.md)); undocumented breaking changes are bugs.
