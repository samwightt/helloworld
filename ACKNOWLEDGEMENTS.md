# Acknowledgements

Halcyon is released under the [MIT License](LICENSE), copyright (c) 2026
Sam Wight.

## People

- **Sam Wight** ([@samwightt](https://github.com/samwightt)): author and
  maintainer.
- Everyone who files issues, suggests features or sends pull requests; see the
  [contributor graph](https://github.com/samwightt/helloworld/graphs/contributors).
- Much of the code and its tests were written with the help of Claude (Anthropic),
  and is credited in commits through `Co-Authored-By` trailers.

## Software

Halcyon is built with, and depends only on, freely available tools:

- [.NET](https://dotnet.microsoft.com/) (the SDK version is pinned in `mise.toml`),
  used under the MIT License.
- [xUnit.net](https://xunit.net/) (Apache-2.0), with
  [Microsoft.NET.Test.Sdk](https://github.com/microsoft/vstest) (MIT) and
  [coverlet](https://github.com/coverlet-coverage/coverlet) (MIT), for the tests.
- [mise](https://mise.jdx.dev/) for pinning tool versions, and
  [GitHub Actions](https://github.com/features/actions) for continuous
  integration.

The application itself has no third-party runtime dependencies.

## Standards and conventions

- The [Contributor Covenant](https://www.contributor-covenant.org/) is the basis of the
  [Code of Conduct](CODE_OF_CONDUCT.md).
- Language choices use the ISO 639-1 two-letter language codes.
- [Keep a Changelog](https://keepachangelog.com/)-style notes are used in
  [UPGRADING.md](UPGRADING.md).
