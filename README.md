# HelloWorld

A tiny C# console application that prints a greeting.

## What it does

Run it and it writes one line to the terminal:

```
Hello, World!
```

It takes no input and has no options.

## Running

You need the [.NET SDK](https://dotnet.microsoft.com/download) 10.0 (the exact
version is pinned in `mise.toml`; if you use [mise](https://mise.jdx.dev/),
`mise install` sets it up for you).

```sh
dotnet run --project src/HelloWorld
```

## Testing

```sh
dotnet test
```

The same tests run on every push to `main` and on every pull request via
GitHub Actions (`.github/workflows/test.yml`).

## Project layout

- `src/HelloWorld.Domain`: a separate project holding the domain (greetings
  and who they are for). It references nothing else, so the compiler enforces
  that the domain stays independent.
- `src/HelloWorld.Output`: a separate project for rendering and writing
  text (it depends only on the domain).
- `src/HelloWorld.Application`: a separate project for running greetings and
  reporting the outcome (it depends on the domain and output projects).
- `src/HelloWorld`: the executable, holding `Composition` (wiring it all
  together) and the entry point.
- `tests/HelloWorld.Tests`: unit tests, mirroring the same folders.

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md) and the [Code of Conduct](CODE_OF_CONDUCT.md).
To report a vulnerability, see [SECURITY.md](SECURITY.md).

## License

[MIT](LICENSE).
