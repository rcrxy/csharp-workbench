# C# Workbench

C# Workbench adds project-aware file creation and C#, Razor, and CSHTML formatting to VS Code.

[Configuration reference](SUPPORTED_CONFIGURATIONS.md) | [简体中文配置参考](SUPPORTED_CONFIGURATIONS.zh-cn.md)

## Formatting

Use **Format Document** or **Format Selection**. If you have multiple formatters installed, choose
**Format Document With…** and select **C# Workbench**.

- **C#** — Configure indentation, spacing, braces, and line breaks. Multiline call chains align at the same
  depth. Enable `using` sorting or grouping for whole documents through EditorConfig.
- **Razor and CSHTML** — Format tags, attributes, control blocks, and embedded C#. Configure blank lines,
  self-closing tags, and whitespace-sensitive elements with ReSharper/Rider-compatible HTML properties.

Set formatting preferences in your project's `.editorconfig`. For example, this configuration uses three
spaces per level, sorts System imports first, and wraps Razor attributes when the opening tag exceeds 120 columns.

```ini
[*.{cs,razor,cshtml}]
indent_style = space
indent_size = 3
max_line_length = 120

[*.cs]
dotnet_sort_system_directives_first = true

[*.{razor,cshtml}]
html_attribute_wrap = normal
html_attribute_style = first_attribute_on_single_line
```

At the line limit, C# Workbench puts each argument, parameter or initializer element on its own line.
Turn off `csharpWorkbench.formatting.wrapEntireList` in VS Code to wrap only as needed.

See the [configuration reference](SUPPORTED_CONFIGURATIONS.md) for supported values, defaults, aliases,
and VS Code fallback settings.

## Project-Aware File Creation

Set `csharpWorkbench.fileCreation.enabled` to `true` to enable the Explorer submenu and file creation commands.
The setting is off by default and takes effect immediately.

- Create classes, interfaces, records, structs, enums, abstract classes, and static classes.
- Create a Razor component with optional code-behind and scoped CSS files.

Templates use the nearest C# project's root namespace, target framework, and language version.
The selected directory determines the namespace and Razor route.

## Platform Support

The VSIX includes a self-contained formatter. Formatting requires no separate .NET installation.
Choose the package for the machine running the workspace extension host.

| Workspace host | VSIX target |
| --- | --- |
| Windows x64 | `win32-x64` |
| Linux x64 with glibc, including compatible WSL distributions | `linux-x64` |

For WSL, Remote SSH, and Dev Containers, use the remote host's platform and architecture. The extension reads
`.editorconfig` from the remote workspace. macOS, ARM, musl-based Linux distributions such as Alpine, and
virtual workspaces are unsupported.

## Diagnostics

Set `csharpworkbench.logging.enabled` to `true` to open the **C# Workbench** output channel.
It reports the host platform and architecture, formatter executable, runtime mode, formatter and protocol
versions, and supported languages. Logging is off by default.

## Development

Run `npm ci` from the repository root. Press **F5** in VS Code to build the Release formatter, start the
TypeScript watcher, and launch the Extension Development Host. Restart the debug session after C# changes.

- `npm run compile` builds the TypeScript extension once.
- `npm run watch` watches TypeScript files.
- `npm run pretest` compiles the extension and runs lint, unit, formatter, and client integration tests.

See the [formatter guide](formatting/README.md) for the .NET projects and test commands.

The [release guide](.github/RELEASING.md) covers automatic GitHub and VS Code Marketplace publishing on version tags.
