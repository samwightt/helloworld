# Governance

Halcyon is a small project with a single maintainer. This document says how
decisions are made so contributors know what to expect.

## Roles

- **Maintainer** ([@samwightt](https://github.com/samwightt), see
  [`.github/CODEOWNERS`](.github/CODEOWNERS)): owns the repository, reviews and
  merges changes, cuts any releases, and handles security reports.
- **Contributors**: anyone who opens an issue, discussion or pull request. They
  follow the [Code of Conduct](CODE_OF_CONDUCT.md) and
  [CONTRIBUTING.md](CONTRIBUTING.md).

## How decisions are made

- Day-to-day changes are decided by the maintainer in code review. A change is
  merged when its tests pass (`dotnet test`, with warnings as errors) and it
  fits the design described in the [README](README.md).
- Larger changes (new options, new layers or projects, changes to precedence
  rules) should start as an issue so the approach can be agreed first.
- Discussion aims for consensus; where there is none, the maintainer decides and
  explains why.
- Existing features are not removed lightly. Changing or removing a documented
  option is a breaking change and is recorded in [UPGRADING.md](UPGRADING.md).

## Becoming a maintainer

Contributors who have made sustained, high-quality contributions may be invited
by the maintainer to become co-maintainers. Co-maintainers are added to
`.github/CODEOWNERS` and this document is updated.

## Conduct and security

Conduct problems are handled as described in the
[Code of Conduct](CODE_OF_CONDUCT.md). Vulnerabilities are handled privately as
described in [SECURITY.md](SECURITY.md).

## Changing this document

Changes to governance are proposed by pull request and decided by the
maintainer after discussion.
