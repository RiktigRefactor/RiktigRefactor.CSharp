using System.Reflection.Metadata;

namespace RiktigRefactor.CSharp.CompiledCode;

/// <param name="Definition">The declaration in the workspace, also when the type is an instantiation of it.</param>
public record DescribedType(string Text, (CompiledProject Project, TypeDefinitionHandle Type)? Definition = null);
