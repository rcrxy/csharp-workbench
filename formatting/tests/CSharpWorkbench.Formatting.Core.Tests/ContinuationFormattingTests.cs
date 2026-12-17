using CSharpWorkbench.Formatting.Core.CSharp.Options;
using CSharpWorkbench.Formatting.Core.CSharp.Roslyn;
using Xunit;

namespace CSharpWorkbench.Formatting.Core.Tests;

public sealed class ContinuationFormattingTests
{
    [Fact]
    public async Task AlignsNestedCollectionInitializersBeforeChainedCalls()
    {
        const string expected = """
            class View {
                private ListBox BuildVideoList() =>
                    new ListBox() {
                        Styles = {
                            new Style(x => x.OfType<ListBoxItem>()) {
                                Setters = {
                                    new Setter(
                                        ListBoxItem.HorizontalContentAlignmentProperty,
                                        HorizontalAlignment.Stretch
                                    )
                                }
                            }
                        }
                    }
                        .ItemsSource(VM, e => e.VideoList);
            }
            """;
        var options = new CSharpFormattingOptions();
        options.CSharpNewLines.BeforeOpenBrace = CSharpOpenBraceMode.None;
        var source = expected.Replace("            new Style", "                        new Style");
        await CheckAsync(source, expected, options);
    }

    [Theory]
    [InlineData("var videosPath = files\n      .Where(path => SupportVideoExtension.Contains(Path.GetExtension(path)))\n .ToList();",
        "var videosPath = files\n   .Where(path => SupportVideoExtension.Contains(Path.GetExtension(path)))\n   .ToList();")]
    [InlineData("var x =\n F(\n a,\n G(\n b,\n c)\n );", "var x =\n   F(\n      a,\n      G(\n         b,\n         c)\n   );")]
    [InlineData("x =\n a +\n b\n + c;", "x =\n   a +\n      b\n      + c;")]
    [InlineData("var x = items\n .Select(i =>\n i.Ok\n ? i.Children\n .Select(c =>\n c.Name)\n : fallback)\n .ToList();",
        "var x = items\n   .Select(i =>\n      i.Ok\n         ? i.Children\n            .Select(c =>\n               c.Name)\n         : fallback)\n   .ToList();")]
    [InlineData("void F(\n int a,\n int b) =>\n Print(a, b);", "void F(\n   int a,\n   int b) =>\n   Print(a, b);")]
    [InlineData("var x = files\n ?.Where(p => p.Ok)\n .ToList();", "var x = files\n   ?.Where(p => p.Ok)\n   .ToList();")]
    [InlineData("var x = items\n .Select(i => {\n return i.Name;\n })\n .ToList();",
        "var x = items\n   .Select(i => {\n      return i.Name;\n   })\n   .ToList();")]
    [InlineData("var s = \"\"\"\n .ToList()\n \"\"\";\nvar x = files // keep\n .ToList();",
        "var s = \"\"\"\n .ToList()\n \"\"\";\nvar x = files // keep\n   .ToList();")]
    public async Task NormalizesExistingBreaks(string source, string expected)
    {
        var options = new CSharpFormattingOptions();
        options.CSharpNewLines.BeforeOpenBrace = CSharpOpenBraceMode.None;
        options.Indentation.Size = 3;
        await CheckAsync(source, expected, options);
    }

    [Theory]
    [InlineData(true, true, "using System.IO;\n\nusing A.B;\nusing A.C;\n\nusing Z;")]
    [InlineData(false, false, "using A.B;\nusing A.C;\nusing System.IO;\nusing Z;")]
    public async Task UsesConfiguredImportOrdering(bool systemFirst, bool groups, string expected)
    {
        var options = CSharpFormattingOptionsResolver.Resolve(new Dictionary<string, string>
        {
            ["dotnet_sort_system_directives_first"] = systemFirst.ToString(),
            ["dotnet_separate_import_directive_groups"] = groups.ToString(),
        });
        await CheckAsync("using Z;\nusing A.C;\nusing System.IO;\nusing A.B;", expected, options);
    }

    [Fact]
    public async Task WrapsAdditionalArgumentsAtTheExistingDepth()
    {
        var options = new CSharpFormattingOptions { MaxLineLength = 22 };
        await CheckAsync("Call(\n firstArgument, secondArgument);", "Call(\n    firstArgument,\n    secondArgument);", options);
    }

    [Fact]
    public async Task PreservesImportBoundaries()
    {
        var options = new CSharpFormattingOptions { SortSystemDirectivesFirst = true };
        await CheckAsync("global using Z;\nusing B; // keep\nusing System;\n#if DEBUG\nusing C;\n#endif",
            "global using Z;\nusing System;\nusing B; // keep\n#if DEBUG\nusing C;\n#endif", options);
    }

    [Fact]
    public async Task LimitsTabIndentationToSelectedStatement()
    {
        const string prefix = "using Z;\nusing A;\nvar other = a\n .B();\n";
        const string statement = "var x = files\n .Where(p => p.Ok)\n      .ToList();";
        var options = new CSharpFormattingOptions { SortSystemDirectivesFirst = true };
        options.Indentation.Style = CSharpIndentationStyle.Tab;
        var result = await new CSharpRoslynFormatter().FormatAsync(new CSharpFormattingRequest(
            prefix + statement, CSharpFormattingKind.Range, options, new CSharpTextSpan(prefix.Length, statement.Length)));
        var change = Assert.Single(result.Changes);
        Assert.Equal(prefix.Length, change.Span.Start);
        Assert.Equal("var x = files\n\t.Where(p => p.Ok)\n\t.ToList();", change.NewText);
    }

    private static async Task CheckAsync(string source, string expected, CSharpFormattingOptions options)
    {
        var formatter = new CSharpRoslynFormatter();
        var result = await formatter.FormatAsync(new CSharpFormattingRequest(source, CSharpFormattingKind.Document, options));
        Assert.Equal(expected, result.Changes.SingleOrDefault()?.NewText ?? source);
        var second = await formatter.FormatAsync(new CSharpFormattingRequest(expected, CSharpFormattingKind.Document, options));
        Assert.Empty(second.Changes);
    }
}
