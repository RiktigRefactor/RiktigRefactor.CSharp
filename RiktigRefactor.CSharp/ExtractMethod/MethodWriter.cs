using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Extraction;

namespace RiktigRefactor.CSharp.ExtractMethod;

/// <summary>Writes the call that replaces the selection, and the private method declared after the enclosing member.</summary>
public static class MethodWriter
{
    /// <param name="expressionTypeFallback">The type to return when the selected expression has none; only the naive implementation passes one.</param>
    public static ExtractedText Write(SemanticModel model, SourceText text, ExtractionPlan plan, MethodHome home, string name, ITypeSymbol? expressionTypeFallback = null)
    {
        var selection = plan.Selection;
        var position = selection.Span.Start;
        string Display(ITypeSymbol type) => type.ToMinimalDisplayString(model, position, ExtractedCodeText.TypeFormat);

        var variableNames = plan.VariablesPassedIn.Select(variable => ExtractedCodeText.Escape(variable.Name)).ToList();
        var typeArguments = TypeArgumentList(home);
        var beforeCall = selection.IsExpression ? string.Empty : ExtractedCodeText.BeforeCall(plan, Display);
        var (awaitCall, afterCall) = ExtractedCodeText.AroundCall(plan);
        var call = $"{beforeCall}{awaitCall}{name}{typeArguments}({string.Join(", ", variableNames)}){afterCall}{(selection.IsExpression ? string.Empty : ";" + ExtractedCodeText.AfterCall(text, plan))}";

        var returnedType = selection.IsExpression ? plan.ExpressionType ?? expressionTypeFallback : ExtractedCodeText.ReturnedType(model.Compilation, plan);
        var returnType = ExtractedCodeText.DeclaredReturnType(model.Compilation, plan, returnedType);
        var newLine = ExtractedCodeText.NewLineAt(text, position);
        var indent = ExtractedCodeText.IndentationAt(text, home.Member.GetFirstToken().SpanStart);
        var bodyIndent = indent + (indent.Contains('\t', StringComparison.Ordinal) ? "\t" : "    ");
        var functionStart = home.InsertionPosition + call.Length - selection.Span.Length;

        var function = new StringBuilder();
        function.Append(newLine).Append(newLine).Append(indent).Append(Modifiers(home)).Append(plan.Awaits is null ? string.Empty : "async ");
        function.Append(returnType is null ? "void" : Display(returnType)).Append(' ').Append(name);
        var declarationsStart = functionStart + function.Length;
        Dictionary<int, int>? repeated = AppendTypeParameters(home, function, functionStart);
        var parameters = plan.VariablesPassedIn.Zip(variableNames, (variable, variableName) => $"{Display(plan.ParameterTypes.GetValueOrDefault(variable) ?? ExtractionPlan.TypeOf(variable))} {variableName}");
        function.Append('(').AppendJoin(", ", parameters).Append(')');
        foreach (var constraints in home.TypeParameters.Select(parameter => MethodTypeParameters.Constraints(parameter, Display)).Where(constraints => constraints.Count > 0))
        {
            function.Append(constraints.Text);
        }

        var selectedText = text.ToString(selection.Span);
        if (selection.IsExpression)
        {
            function.Append(" => ");
            var expressionStart = functionStart + function.Length;
            function.Append(selectedText).Append(';');
            return new ExtractedText(selection.Span, call, new TextSpan(position, 0), TextSpan.FromBounds(declarationsStart, expressionStart), expressionStart, [])
            {
                InsertedFunction = (home.InsertionPosition, function.ToString()),
                DeclarationsRepeatedInFunction = repeated,
            };
        }

        function.Append(newLine).Append(indent).Append('{').Append(newLine);
        foreach (var variable in plan.VariablesDeclaredInLambda)
        {
            function.Append(bodyIndent).Append(Display(ExtractionPlan.TypeOf(variable))).Append(' ').Append(ExtractedCodeText.Escape(variable.Name)).Append(';').Append(newLine);
        }

        var declarationsEnd = functionStart + function.Length;
        var edits = Reindent(text, plan, selectedText, bodyIndent);
        function.Append(bodyIndent).Append(ExtractedCodeText.ApplyRelative(selectedText, edits));
        if (ExtractedCodeText.ReturnStatement(plan) is { } returned)
        {
            function.Append(newLine).Append(bodyIndent).Append(returned);
        }

        function.Append(newLine).Append(indent).Append('}');
        return new ExtractedText(selection.Span, call, new TextSpan(position, beforeCall.Length), TextSpan.FromBounds(declarationsStart, declarationsEnd), declarationsEnd + bodyIndent.Length, edits)
        {
            InsertedFunction = (home.InsertionPosition, function.ToString()),
            DeclarationsRepeatedInFunction = repeated,
        };
    }

    private static Dictionary<int, int> AppendTypeParameters(MethodHome home, StringBuilder function, int functionStart)
    {
        var repeated = new Dictionary<int, int>();
        for (var index = 0; index < home.TypeParameters.Count; index++)
        {
            function.Append(index == 0 ? "<" : ", ");
            repeated[home.TypeParameters[index].Locations[0].SourceSpan.Start] = functionStart + function.Length;
            function.Append(ExtractedCodeText.Escape(home.TypeParameters[index].Name));
        }

        function.Append(home.TypeParameters.Count == 0 ? string.Empty : ">");
        return repeated;
    }

    static string TypeArgumentList(MethodHome home) => home.TypeParameters.Count == 0 ? string.Empty : $"<{string.Join(", ", home.TypeParameters.Select(parameter => ExtractedCodeText.Escape(parameter.Name)))}>";

    static string Modifiers(MethodHome home)
    {
        var isReadOnly = home.IsStructInstanceMethod && home.EnclosingMethod.IsReadOnly && !home.Type.IsReadOnly;
        return $"private {(home.IsStatic ? "static " : string.Empty)}{(isReadOnly ? "readonly " : string.Empty)}{(home.IsUnsafe ? "unsafe " : string.Empty)}";
    }

    /// <summary>Gives each line after the first the method body's indentation in place of the selection's, except the lines that begin inside a string.</summary>
    static List<SelectionEdit> Reindent(SourceText text, ExtractionPlan plan, string selectedText, string bodyIndent)
    {
        var selectionIndent = ExtractedCodeText.IndentationAt(text, plan.Selection.Span.Start);
        if (selectionIndent == bodyIndent)
        {
            return [];
        }

        return [.. ExtractedCodeText.LineStartsAfterTheFirst(selectedText)
            .Where(start => selectedText.AsSpan(start).StartsWith(selectionIndent, StringComparison.Ordinal) && !ExtractedCodeText.IsInLiteral(plan, start))
            .Select(start => new SelectionEdit(start, selectionIndent.Length, bodyIndent))];
    }
}
