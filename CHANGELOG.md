# Changelog

## [Unreleased]

- Align multiline C# call chains, argument and parameter lists, expressions, and lambdas.
- Support EditorConfig sorting and grouping of C# `using` directives in whole documents.

## [0.2.0]

- Bundle a self-contained formatter for Windows x64 and glibc-based Linux x64. Document and selection
  formatting no longer require a separate .NET installation.
- Report workspace host and formatter runtime details in the output channel.
- Mark virtual workspaces as unsupported.

## [0.1.0] - 2026-09-04

- Wrap Razor and HTML attributes when `html_attribute_wrap = normal` and the opening tag exceeds `max_line_length`.
- Apply `html_attribute_style` and `html_attribute_indent` to multiline tags.
- Preserve `do_not_touch` layouts, collapse tags that fit on one line, and account for tab width.

## [0.0.2]

- Read project EditorConfig settings and use editor indentation preferences as fallbacks.
- Format markup in Razor documents.

## [0.0.1] - 2026-08-30

- Add C# file templates and single-file and three-file Razor templates.
- Generate code using the project's namespace and language version.
