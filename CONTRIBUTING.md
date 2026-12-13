# Contributing to Halcyon

Thanks for taking the time to contribute! This guide explains how to get a
change into the project.

By participating you agree to follow the [Code of Conduct](CODE_OF_CONDUCT.md).
To report a security problem, see [SECURITY.md](SECURITY.md) and **do not**
open a public issue.

## Getting set up

You need the .NET SDK 10.0 (the exact version is pinned in `mise.toml`; with
[mise](https://mise.jdx.dev/) just run `mise install`).

```sh
git clone https://github.com/samwightt/helloworld.git
cd helloworld
dotnet run --project src/Halcyon   # runs the application
dotnet test                        # runs the whole test suite
```

## Making a change

1. Open an issue first for anything bigger than a small fix, so we can agree on
   the approach.
2. Create a branch and make your change.
3. Run `dotnet test`. All tests must pass, and warnings are treated as errors.
4. Open a pull request against `main` describing what you changed and why.

## Guidelines

- **Test everything.** Every new behaviour, bug fix, or refactor needs tests in
  `tests/`, mirroring the folder of the code it covers.
- **Document everything.** All code in `src/` carries XML doc comments on every
  type and member (with `param`, `returns`, and `exception` tags where they
  apply).
- **Keep it organized.** Domain, output and application code live in their own
  `Halcyon.Domain`, `Halcyon.Output` and `Halcyon.Application`
  projects; wiring lives in the `Composition` folder of `Halcyon`. Dependencies point inward
  (`Composition` -> `Application` -> `Output` -> `Domain`).
- **Namespaces match folders.** Within each project, put a type in the folder (and
  namespace) for its concern, e.g. `Halcyon.Output/Sinks`; tests mirror the same
  folders under `tests/Halcyon.Tests`.
- **Prefer small, focused objects** that depend on interfaces and receive their
  collaborators through their constructors.
- **Commit messages** should explain what changed and why, not just what.
- **Keep the docs current.** If you change how the project runs or what it
  does, update the [README](README.md).

## Licensing

By contributing, you agree that your contributions are licensed under the
[MIT License](LICENSE).
