using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>Intercepts every call of the method that an additional file `NAME.interceptor` is named after with the method that the file declares.</summary>
/// <remarks>Only loaded into test workspaces, never into a real compiler, so the analyzer packaging rules don't apply.</remarks>
#pragma warning disable RS1036, RS1038, RS1041
[Generator]
public class InterceptingSourceGenerator : IIncrementalGenerator
#pragma warning restore RS1036, RS1038, RS1041
{
    public const string Extension = ".interceptor";

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var calls = context.SyntaxProvider.CreateSyntaxProvider(
            (node, _) => node is InvocationExpressionSyntax,
            (call, cancellationToken) => (Name: NameOf((InvocationExpressionSyntax)call.Node), Attribute: call.SemanticModel.GetInterceptableLocation((InvocationExpressionSyntax)call.Node, cancellationToken)?.GetInterceptsLocationAttributeSyntax()));
        var interceptors = context.AdditionalTextsProvider.Where(file => file.Path.EndsWith(Extension, StringComparison.Ordinal));
        context.RegisterSourceOutput(interceptors.Combine(calls.Collect()), (output, pair) =>
        {
            var name = Path.GetFileNameWithoutExtension(pair.Left.Path);
            var attributes = string.Join('\n', pair.Right.Where(call => call.Name == name).Select(call => call.Attribute));
            output.AddSource(name + ".g.cs", $$"""
                namespace System.Runtime.CompilerServices
                {
                    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
                    file class InterceptsLocationAttribute(int version, string data) : Attribute { public int Version => version; public string Data => data; }
                }
                namespace Intercepting
                {
                    static class Interceptors
                    {
                        {{attributes}}
                        {{pair.Left.GetText()}}
                    }
                }
                """);
        });
    }

    static string? NameOf(InvocationExpressionSyntax call) => call.Expression switch
    {
        IdentifierNameSyntax name => name.Identifier.ValueText,
        MemberAccessExpressionSyntax access => access.Name.Identifier.ValueText,
        _ => null,
    };
}
