# C# Workbench Formatter

The [VS Code extension](../src/features/formatting) sends source text, matching EditorConfig properties,
and editor fallback values to the formatter. Each request specifies a language and an optional selection.
The formatter returns text edits for the requested document or range.

## Projects

| Project | Responsibility |
| --- | --- |
| [Formatting.Core](src/CSharpWorkbench.Formatting.Core) | Resolves options and formats C#, Razor, and CSHTML documents and selections. Targets `netstandard2.0`. |
| [Formatter](src/CSharpWorkbench.Formatter) | Hosts the formatting engine and handles the request and response protocol over standard input and output. Targets `net10.0`. |
| [Formatting.Core.Tests](tests/CSharpWorkbench.Formatting.Core.Tests) | Tests formatting rules, selections, and embedded C# snippets. |
| [Formatter.Tests](tests/CSharpWorkbench.Formatter.Tests) | Tests process behavior and protocol framing. |

The C# formatter uses Roslyn for syntax analysis, formatting, and import organization. Workbench handles
continuation indentation and line wrapping. The Razor formatter identifies markup and embedded C# regions
and delegates C# snippets to the same formatter.

See the [configuration reference](../SUPPORTED_CONFIGURATIONS.md) for supported properties and defaults.

## Build and test

Run these commands from the repository root with the .NET 10 SDK or a compatible SDK.

```shell
dotnet build formatting/src/CSharpWorkbench.Formatter/CSharpWorkbench.Formatter.csproj --configuration Release
dotnet test formatting/CSharpWorkbench.Formatting.slnx --configuration Release
```

To run only the formatting engine tests, use `dotnet test formatting/tests/CSharpWorkbench.Formatting.Core.Tests`.
