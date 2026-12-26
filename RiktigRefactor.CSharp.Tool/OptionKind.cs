namespace RiktigRefactor.CSharp.Tool;

/// <summary>The kind of value that an option of a request has.</summary>
public enum OptionKind
{
    Boolean,
    Text,
    TextList,
    Location,
    LocationList,

    /// <summary>New names by old names.</summary>
    Names,
}
