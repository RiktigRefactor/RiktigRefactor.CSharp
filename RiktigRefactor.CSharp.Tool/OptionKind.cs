namespace RiktigRefactor.CSharp.Tool;

/// <summary>The kind of value that an option of a request has.</summary>
public enum OptionKind
{
    Boolean,
    Text,

    /// <summary>Text that can have several lines and can be empty. The command line reads it from stdin for <c>-</c>, since not every shell can give such an argument.</summary>
    LongText,
    TextList,
    Location,
    LocationList,

    /// <summary>New names by old names.</summary>
    Names,
}
