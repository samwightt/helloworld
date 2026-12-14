# Getting support

Halcyon is maintained by one person in their spare time, so support is
best-effort and there is no guaranteed response time.

## Before you ask

1. Run `dotnet run --project src/Halcyon -- --help` (or `--examples`) to see
   every option, and `--list options` for a compact list.
2. Read the [README](README.md); it documents each option and the order in which
   arguments, a `--config` file, `HALCYON_*` environment variables and defaults
   are applied.
3. Check [UPGRADING.md](UPGRADING.md) if something stopped working after you
   updated.
4. Search the [existing issues](https://github.com/samwightt/helloworld/issues).

## Where to go

| You want to...                         | Go to                                                                 |
| -------------------------------------- | --------------------------------------------------------------------- |
| Report a bug or ask a usage question   | [Open an issue](https://github.com/samwightt/helloworld/issues/new)   |
| Propose a feature                      | An issue, before writing code (see [CONTRIBUTING.md](CONTRIBUTING.md)) |
| Report a security vulnerability        | **Privately**, as described in [SECURITY.md](SECURITY.md)             |
| Report a conduct problem               | As described in [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md)              |

## What to include in a bug report

- The exact command line you ran (and any `--config` file or `HALCYON_*`
  variables in effect).
- What you expected and what happened, including the full error message.
- The output of `dotnet --version` and your operating system.
- The commit you are on (`git rev-parse HEAD`), since there are no versioned
  releases.

## Supported versions

Only the latest commit on `main` is supported; see [SECURITY.md](SECURITY.md).
