using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Extraction;

namespace RiktigRefactor.CSharp.ExtractIife;

public static class IifeWriter
{
    const string ThisParameterName = "@this";
    const string IndentStep = "    ";

    /// <param name="expressionTypeFallback">The type to return when the selected expression has none; only the naive implementation passes one.</param>
    /// <returns>Null when the delegate would need more parameters than <c>Func</c> and <c>Action</c> allow.</returns>
    public static ExtractedText? Write(SemanticModel model, SourceText text, ExtractionPlan plan, ITypeSymbol? expressionTypeFallback = null)
    {
        var selection = plan.Selection;
        var position = selection.Span.Start;
        var compilation = model.Compilation;

        var parameterTypes = new List<ITypeSymbol>();
        var parameterNames = new List<string>();
        var arguments = new List<string>();
        if (plan.InstanceType is { } instanceType)
        {
            parameterTypes.Add(instanceType);
            parameterNames.Add(ThisParameterName);
            arguments.Add("this");
        }

        foreach (var variable in plan.VariablesPassedIn)
        {
            parameterTypes.Add(plan.ParameterTypes.GetValueOrDefault(variable) ?? ExtractionPlan.TypeOf(variable));
            parameterNames.Add(ExtractedCodeText.Escape(variable.Name));
            arguments.Add(ExtractedCodeText.Escape(variable.Name));
        }

        string Display(ITypeSymbol type) => type.ToMinimalDisplayString(model, position, ExtractedCodeText.TypeFormat);

        var returnedType = selection.IsExpression
            ? plan.ExpressionType ?? expressionTypeFallback
            : ExtractedCodeText.ReturnedType(compilation, plan);
        var resultType = ExtractedCodeText.DeclaredReturnType(compilation, plan, returnedType);
        var delegateType = DelegateType(compilation, parameterTypes, resultType);
        if (delegateType is null)
        {
            return null;
        }

        var (awaitCall, afterCall) = ExtractedCodeText.AroundCall(plan);
        var modifiers = plan.Awaits is null ? "static" : "static async";
        var header = $"{awaitCall}(({Display(delegateType)})({modifiers} ({string.Join(", ", parameterNames)}) =>";
        var callSuffix = $"))({string.Join(", ", arguments)}){afterCall}";
        var selectedText = text.ToString(selection.Span);

        if (selection.IsExpression)
        {
            var bodyStart = selection.Span.Start + header.Length + 1;
            var body = Apply(selectedText, plan.ThisRewrites, selection.Span.Start);
            var declarations = TextSpan.FromBounds(selection.Span.Start, bodyStart);
            return new ExtractedText(selection.Span, $"{header} {body}{callSuffix}", new TextSpan(selection.Span.Start, 0), declarations, bodyStart, Relative(plan.ThisRewrites, selection.Span.Start));
        }

        return WriteStatements(text, plan, Display, header, callSuffix, selectedText);
    }

    static ExtractedText WriteStatements(SourceText text, ExtractionPlan plan, Func<ITypeSymbol, string> display, string header, string callSuffix, string selectedText)
    {
        var selection = plan.Selection;
        var newLine = ExtractedCodeText.NewLineAt(text, selection.Span.Start);
        var indent = ExtractedCodeText.IndentationAt(text, selection.Span.Start);
        var bodyIndent = indent + IndentStep;

        var edits = Relative(plan.ThisRewrites, selection.Span.Start).ToList();
        if (!ExtractedCodeText.HasMultiLineLiteral(plan))
        {
            edits.AddRange(ExtractedCodeText.LineStartsAfterTheFirst(selectedText).Select(start => new SelectionEdit(start, 0, IndentStep)));
        }

        edits.Sort((left, right) => left.Start.CompareTo(right.Start));

        var beforeCall = ExtractedCodeText.BeforeCall(plan, display);
        var prefix = $"{beforeCall}{header}{newLine}{indent}{{{newLine}";
        var localDeclarations = string.Concat(plan.VariablesDeclaredInLambda.Select(variable =>
            $"{bodyIndent}{display(ExtractionPlan.TypeOf(variable))} {ExtractedCodeText.Escape(variable.Name)};{newLine}"));
        var declarationsEnd = selection.Span.Start + prefix.Length + localDeclarations.Length;
        var returnStatement = ExtractedCodeText.ReturnStatement(plan) is { } returned ? $"{newLine}{bodyIndent}{returned}" : string.Empty;
        var body = ExtractedCodeText.ApplyRelative(selectedText, edits);
        var newText = $"{prefix}{localDeclarations}{bodyIndent}{body}{returnStatement}{newLine}{indent}}}{callSuffix};{ExtractedCodeText.AfterCall(text, plan)}";
        var declarations = TextSpan.FromBounds(selection.Span.Start + beforeCall.Length, declarationsEnd);
        var callSiteDeclarations = new TextSpan(selection.Span.Start, beforeCall.Length);
        return new ExtractedText(selection.Span, newText, callSiteDeclarations, declarations, declarationsEnd + bodyIndent.Length, edits);
    }

    static INamedTypeSymbol? DelegateType(Compilation compilation, List<ITypeSymbol> parameterTypes, ITypeSymbol? resultType)
    {
        var typeArguments = resultType is null ? parameterTypes : [.. parameterTypes, resultType];
        var genericName = resultType is null ? "System.Action" : "System.Func";
        var metadataName = typeArguments.Count == 0 ? genericName : $"{genericName}`{typeArguments.Count}";
        var definition = compilation.GetTypeByMetadataName(metadataName);
        if (definition is null || typeArguments.Count == 0)
        {
            return definition;
        }

        return definition.Construct([.. typeArguments], [.. typeArguments.Select(type => type.NullableAnnotation)]);
    }

    static string Apply(string selectedText, IReadOnlyList<SelectionEdit> rewrites, int selectionStart)
        => ExtractedCodeText.ApplyRelative(selectedText, Relative(rewrites, selectionStart));

    static IReadOnlyList<SelectionEdit> Relative(IReadOnlyList<SelectionEdit> rewrites, int selectionStart)
        => [.. rewrites.Select(rewrite => rewrite with { Start = rewrite.Start - selectionStart })];
}
