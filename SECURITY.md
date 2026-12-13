# Security Policy

## Supported versions

HelloWorld has no versioned releases. Only the latest commit on the `main`
branch receives security fixes.

| Version                  | Supported |
| ------------------------ | --------- |
| Latest commit on `main`  | Yes       |
| Anything older           | No        |

## Reporting a vulnerability

**Please do not report security vulnerabilities through public GitHub issues,
discussions, or pull requests.**

Instead, use GitHub's private vulnerability reporting:

1. Go to the [Security tab](https://github.com/samwightt/helloworld/security) of the repository.
2. Choose **Report a vulnerability**, or open the
   [advisory form](https://github.com/samwightt/helloworld/security/advisories/new) directly.
3. Fill in the details below.

Please include as much of the following as you can:

- A description of the vulnerability and its type (for example, injection or
  denial of service).
- The affected file(s), commit, and the .NET SDK version you used.
- Step-by-step instructions to reproduce it, ideally with a proof of concept.
- The impact you expect, including how an attacker could exploit it.

## What to expect

| Step                          | Target time                |
| ----------------------------- | -------------------------- |
| Acknowledgement of the report | Within 7 days              |
| Initial assessment            | Within 14 days             |
| Fix or mitigation             | Depends on severity; we aim for 90 days at most |

We will keep you updated on progress, tell you when the issue is fixed, and
credit you in the advisory if you would like to be credited. We ask that you
give us reasonable time to fix the issue before disclosing it publicly
(coordinated disclosure).

## Scope

This policy covers the code in this repository, including the application in
`src/` and the GitHub Actions workflows in `.github/workflows/`.

It does not cover vulnerabilities in third-party dependencies or in the .NET
runtime and SDK themselves. Please report those to their respective
maintainers. If a dependency problem affects this project, we still welcome a
report so we can update or work around it.

## Safe harbor

We consider good-faith security research that follows this policy to be
authorized. We will not pursue legal action against researchers who make a
good-faith effort to avoid privacy violations, data destruction, and service
disruption, and who report their findings to us privately.
