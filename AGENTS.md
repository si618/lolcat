# Agent instructions

lolcat is a .NET library that writes rainbow text to the console, published to nuget.org as `lolcat`. [README.md](README.md) covers installing it, the demos, and publishing. When you review a change, follow [REVIEW.md](REVIEW.md) too.

## Layout

- **`src/Lolcat`:** The library, and the only project that packs.
- **`src/Lolcat.Demo` and `src/Lolcat.Demo.Animated`:** The static and animated demos.
- **`tests/Lolcat.Tests`:** The xUnit v3 tests.
- **`tests/Lolcat.Benchmarks`:** The BenchmarkDotNet benchmarks, which CI runs on each push to `main`.

## Build and check

Run these from the root, in this order, before you finish a change. They're the checks in [workflow.yml](.github/workflows/workflow.yml), which also passes reporting options to the tests.

```sh
dotnet restore
dotnet build --no-restore --configuration Release -warnaserror
dotnet test --no-build --configuration Release
dotnet format --verify-no-changes --no-restore
dotnet pack src/Lolcat --no-build --configuration Release
```

## Conventions

- **Follow [Conventional Commits 1.0.0](https://www.conventionalcommits.org/en/v1.0.0/) in commit messages and pull request titles.** A squash merge makes the title the commit subject on `main`.
- **Follow the [awesome-humans .NET opinions](https://awesome-humans.net/dotnet/), with the [`simon-mckenna` house profile](https://awesome-humans.net/dotnet/llms-simon-mckenna.txt), for code, project structure, and tooling.** Read the ones that cover your change, from the site or [their repository](https://github.com/awesome-humans/dotnet). If existing code departs from one, report it, and change it only when your task covers it.
- **Keep prose short and plain,** in documents, comments, commit messages, and pull requests. Lead with what matters, use active voice, and cut anything that doesn't add a fact.

## Rules for this repository

- **List each new public symbol in `src/Lolcat/PublicAPI.Unshipped.txt`.** The build fails without it. `PublicAPI.Shipped.txt` holds the released API, so removing or changing a line there is a breaking change.
- **Put package versions in `Directory.Packages.props`.** Restore fails on a `Version` in a `PackageReference`.
- **Never set a version in a project file.** Nerdbank.GitVersioning takes the major and minor from `version.json` and the patch from the number of commits since those last changed, so commit types don't affect it. It needs full history: a shallow clone fails to build.
- **Raise the major in `version.json` for a breaking change,** unless it's already above the last release's.
- **Fix a warning, don't suppress it.** Every warning fails the build. A suppression you can't avoid needs a comment that says why.
- **Don't rename a benchmark method.** Its name is the key to its history in the published charts.
