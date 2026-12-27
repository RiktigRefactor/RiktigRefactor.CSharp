using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>The full name of a type or namespace, as texts write it for reflection.</summary>
/// <param name="Dotted">With a dot also before a nested type, and without the number of type parameters.</param>
/// <param name="Assembly">The assembly of a type.</param>
/// <param name="Members">For a namespace, the names of the types and namespaces in it.</param>
public record FullName(string Dotted, string? Assembly, IReadOnlyCollection<string> Members)
{
    static readonly Regex Arity = new(@"`\d+", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
    static readonly Regex DottedNames = new(@"\w+(?:\.\w+)*", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    bool IsOneWord => !Dotted.Contains('.', StringComparison.Ordinal);

    string FirstPart => Dotted.Split('.')[0];

    /// <summary>The full name of <paramref name="symbol"/>, or the one that it gets when <paramref name="newName"/> is its own name.</summary>
    public static FullName Of(INamespaceOrTypeSymbol symbol, string? newName = null)
    {
        var parts = new Stack<string>();
        parts.Push(newName ?? symbol.Name);
        for (var container = symbol.ContainingSymbol; container is INamespaceOrTypeSymbol and not INamespaceSymbol { IsGlobalNamespace: true }; container = container.ContainingSymbol)
        {
            parts.Push(container.Name);
        }

        IReadOnlyCollection<string> members = symbol is INamespaceSymbol space ? space.GetMembers().Select(member => member.Name).ToHashSet(StringComparer.Ordinal) : Array.Empty<string>();
        return new FullName(string.Join('.', parts), symbol is INamedTypeSymbol ? symbol.ContainingAssembly?.Name : null, members);
    }

    /// <summary>Whether the text has the name, or a longer one that starts with it, such as that of a nested type.</summary>
    public bool IsIn(string text, StringComparison comparison)
    {
        if (!text.Contains(FirstPart, comparison))
        {
            return false;
        }

        return IsOneWord ? IsWordNaming(text, comparison) : NamesIn(text).Any(name => StartsWith(name, Dotted, comparison));
    }

    /// <summary>Whether the text has the name itself, or that of <paramref name="member"/> after it.</summary>
    public bool IsOwnerIn(string text, string member, StringComparison comparison)
        => (IsOneWord && IsWordNaming(text, comparison))
            || NamesIn(text).Any(name => (!IsOneWord && name.Equals(Dotted, comparison)) || StartsWith(name, $"{Dotted}.{member}", comparison));

    /// <summary>One word is also an ordinary one, so it has to be the whole text, or have something next to it that only the name of a type has.</summary>
    bool IsWordNaming(string text, StringComparison comparison)
    {
        if (text.Equals(Dotted, comparison))
        {
            return true;
        }

        if (Members.Count > 0)
        {
            return NamesIn(text).Any(name => Members.Any(member => StartsWith(name, $"{Dotted}.{member}", comparison)));
        }

        var options = comparison == StringComparison.OrdinalIgnoreCase ? RegexOptions.IgnoreCase : RegexOptions.None;
        var word = Regex.Escape(Dotted);
        var assembly = Regex.Escape(Assembly ?? "");
        return Regex.IsMatch(text, $@"(?<![\w.+]){word}(?:`\d|\+\w|\s*,\s*{assembly}(?!\w))|(?<=`\d+.*\[){word}(?=[\],\[])|^{word}(?:\[[,*]*\]|[*&])+$", options | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
    }

    static IEnumerable<string> NamesIn(string text) => DottedNames.Matches(Arity.Replace(text, "").Replace('+', '.')).Select(match => match.Value);

    static bool StartsWith(string name, string start, StringComparison comparison)
        => name.StartsWith(start, comparison) && (name.Length == start.Length || name[start.Length] == '.');
}
