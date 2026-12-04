using System.Globalization;
using System.Reflection.Metadata;

namespace RiktigRefactor.CSharp.CompiledCode;

/// <summary>
/// Names the types and members that the compiler makes for lambdas, local functions, iterators, `async` methods and the like, by the order in which a method uses them.
/// Their own names contain those of the declarations around them, and numbers that depend on the rest of the type.
/// </summary>
public class CompilerMadeNames
{
    readonly Dictionary<(CompiledProject Project, EntityHandle Entity), string> _names = [];

    /// <summary>Methods that were named and not yet described: their code belongs to that of the method that uses them.</summary>
    public Queue<(CompiledProject Project, MethodDefinitionHandle Method)> Methods { get; } = new();

    public string Describe(CompiledProject project, EntityHandle entity)
    {
        if (this._names.TryGetValue((project, entity), out var known))
        {
            return known;
        }

        var name = string.Create(CultureInfo.InvariantCulture, $"made {this._names.Count}");
        this._names[(project, entity)] = name;
        if (entity.Kind == HandleKind.MethodDefinition)
        {
            Methods.Enqueue((project, (MethodDefinitionHandle)entity));
        }
        else if (entity.Kind == HandleKind.TypeDefinition && IsStateMachine(project, (TypeDefinitionHandle)entity))
        {
            // The runtime and the library call the methods of a state machine through its interfaces.
            foreach (var method in project.Reader.GetTypeDefinition((TypeDefinitionHandle)entity).GetMethods())
            {
                Describe(project, method);
            }
        }

        return name;
    }

    static bool IsStateMachine(CompiledProject project, TypeDefinitionHandle type)
        => project.Reader.GetString(project.Reader.GetTypeDefinition(type).Name).Contains(">d", StringComparison.Ordinal);
}
