Commits should have detailed commit messages explaining what you did and why.
Commits must end with a Co-Authored-By trailer for Claude: `Co-Authored-By: Claude Sonnet 5.5 <noreply@anthropic.com>`.
All application code (`src/`) must be well documented with XML doc comments: every type, constructor, method, property, and other member that can carry one (including `private` fields and `interface` members) gets a `<summary>`, plus `<param>`, `<returns>`, and `<exception>` tags wherever they apply. Keep docs up to date when changing code.
All changes must be tested: every new behaviour, bug fix, or refactor must come with tests that cover it (add or update tests in `tests/`), and `dotnet test` must pass before a change is committed.
