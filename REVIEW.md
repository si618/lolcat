# Review instructions

This file adds review-only guidance to [AGENTS.md](AGENTS.md), which holds every other rule.

## What Important means here

Reserve Important for these. Everything else is a Nit at most.

- **A correctness bug** in the library, a demo, a benchmark, or a workflow. Give the input or state that fails, and what happens.
- **A security problem:** a committed secret, a vulnerability, or a workflow that expands untrusted text, such as a pull request title, inside a script.
- **An undeclared breaking change:** a public signature or behaviour that changes without a new major version, or without a commit or pull request title that marks the break.
- **A console left broken:** an animation that can exit, throw, or be cancelled without restoring the cursor.
- **A workflow hazard:** an action not pinned to a commit SHA, a permission wider than the job needs, or a change that breaks the trusted publishing `publish.yml` describes.
- **A test that can't fail,** because its assertion holds whatever the code does.
- **An unexplained departure** that the change adds, from a rule in AGENTS.md or an opinion it points to. Cite the rule.

## Severity in a Heelr review

Use `must` for an Important finding, `should` for a comment or document the change makes wrong, `consider` for a Nit, and `note` for something the engineer needs to know but nobody changes here.

## Nits

Report at most five, counting `consider` and `note` together. Don't count a `should`: report every one.

## Don't report

- Anything the build or CI already fails on, such as formatting, analyzer warnings, or a missing `PublicAPI` entry.
- Style in the generated `Resources.Designer.cs` files.
- A problem the change didn't introduce or make worse.
- The title or commit messages of a Renovate pull request, which `.github/renovate.json` controls, or its version numbers, unless one breaks something.

## Evidence

Cite `file:line` for each finding, and read the code before you say what it does.
