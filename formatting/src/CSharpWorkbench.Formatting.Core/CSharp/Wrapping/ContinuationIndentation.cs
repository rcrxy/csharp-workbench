using CSharpWorkbench.Formatting.Core.CSharp.Options;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace CSharpWorkbench.Formatting.Core.CSharp.Wrapping;

internal static class ContinuationIndentation
{
    public static SourceText Apply(SyntaxNode root, SourceText text, CSharpFormattingOptions formatting,
        TextSpan? range, CancellationToken cancellationToken)
    {
        var options = formatting.Indentation;
        var lines = text.Lines;
        var targets = new SortedDictionary<int, (int Anchor, int Depth)>();

        void Align(SyntaxNode owner, int position, int depth = 1)
        {
            var anchor = lines.IndexOf(owner.SpanStart);
            var line = lines.GetLineFromPosition(position);
            if (line.LineNumber <= anchor || range is { } span && (line.Start < span.Start || position >= span.End))
                return;
            for (var i = line.Start; i < position; i++)
                if (text[i] is not (' ' or '\t'))
                    return;
            targets[line.LineNumber] = (anchor, depth);
        }

        foreach (var node in root.DescendantNodes(n => n is not InterpolatedStringExpressionSyntax))
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (node.ContainsDiagnostics)
                continue;
            switch (node)
            {
                case MemberAccessExpressionSyntax member:
                    var receiver = ChainStart(member);
                    Align(receiver, member.OperatorToken.SpanStart);
                    Align(receiver, member.Name.SpanStart);
                    break;
                case ConditionalAccessExpressionSyntax access:
                    Align(ChainStart(access), access.OperatorToken.SpanStart);
                    break;
                case InitializerExpressionSyntax initializer:
                    foreach (var expression in initializer.Expressions)
                        Align(initializer, expression.SpanStart);
                    Align(initializer, initializer.CloseBraceToken.SpanStart, 0);
                    break;
                case BaseArgumentListSyntax or BaseParameterListSyntax:
                    foreach (var item in node.ChildNodes())
                        Align(node, item.SpanStart);
                    Align(node, node.GetLastToken().SpanStart, 0);
                    break;
                case EqualsValueClauseSyntax value:
                    Align(value, value.Value.SpanStart);
                    break;
                case AssignmentExpressionSyntax assignment:
                    Align(assignment, assignment.OperatorToken.SpanStart);
                    Align(assignment, assignment.Right.SpanStart);
                    break;
                case BinaryExpressionSyntax binary:
                    Align(binary, binary.OperatorToken.SpanStart);
                    Align(binary, binary.Right.SpanStart);
                    break;
                case ConditionalExpressionSyntax conditional:
                    Align(conditional, conditional.QuestionToken.SpanStart);
                    Align(conditional, conditional.ColonToken.SpanStart);
                    Align(conditional, conditional.WhenTrue.SpanStart);
                    Align(conditional, conditional.WhenFalse.SpanStart);
                    break;
                case LambdaExpressionSyntax { ExpressionBody: { } body } lambda:
                    Align(lambda, body.SpanStart);
                    break;
                case BlockSyntax { Parent: LambdaExpressionSyntax blockLambda } block:
                    var braces = formatting.CSharpIndentation.IndentBraces ? 1 : 0;
                    Align(blockLambda, block.OpenBraceToken.SpanStart, braces);
                    Align(blockLambda, block.CloseBraceToken.SpanStart, braces);
                    foreach (var statement in block.Statements)
                        Align(blockLambda, statement.SpanStart, formatting.CSharpIndentation.IndentBlockContents ? 1 : 0);
                    break;
                case ArrowExpressionClauseSyntax arrow:
                    Align(arrow.Parent ?? arrow, arrow.Expression.SpanStart);
                    break;
            }
        }

        // Earlier anchors may themselves be continuations, e.g. an invocation inside a lambda.
        var widths = new Dictionary<int, int>();
        var edits = new List<TextChange>();
        foreach (var entry in targets)
        {
            var (anchor, depth) = entry.Value;
            if (!widths.TryGetValue(anchor, out var width))
            {
                var start = lines[anchor];
                for (var i = start.Start; i < start.End && text[i] is ' ' or '\t'; i++)
                    width += text[i] == '\t' ? options.TabWidth - width % options.TabWidth : 1;
            }
            width += depth * options.Size;
            widths[entry.Key] = width;
            var line = lines[entry.Key];
            var end = line.Start;
            while (end < line.End && text[end] is ' ' or '\t')
                end++;
            var prefix = TextSpan.FromBounds(line.Start, end);
            var indent = options.Style == CSharpIndentationStyle.Tab
                ? new string('\t', width / options.TabWidth) + new string(' ', width % options.TabWidth)
                : new string(' ', width);
            if (text.ToString(prefix) != indent)
                edits.Add(new TextChange(prefix, indent));
        }
        return edits.Count == 0 ? text : text.WithChanges(edits);
    }

    private static SyntaxNode ChainStart(ExpressionSyntax node)
    {
        // Roslyn nests the rest of a ?. chain inside WhenNotNull.
        if (node.GetFirstToken().Text is not ("." or "["))
            return node;
        while (node.Parent is ExpressionSyntax parent &&
            parent is InvocationExpressionSyntax or ElementAccessExpressionSyntax or
                MemberAccessExpressionSyntax or ConditionalAccessExpressionSyntax)
            node = parent;
        return node;
    }
}
