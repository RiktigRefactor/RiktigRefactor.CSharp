namespace RiktigRefactor.CSharp.Tool;

/// <summary>Instructions that let an AI agent install a stub skill, its own way, that sends it to <c>riktig-cs skill</c>.</summary>
public static class InstallInstructions
{
    public static string From(string skill)
    {
        var lines = skill.ReplaceLineEndings("\n").Split('\n');
        var frontMatterEnd = Array.IndexOf(lines, "---", 1);
        var frontMatter = string.Join('\n', lines[..(frontMatterEnd + 1)]);
        return $"""
            # Install the riktig-cs skill

            1. Ask the user: install it for this directory only, or globally?
            1. Install a skill named `riktig-cs`, the way you (the AI agent) do it.
               Use everything below the line as its contents.

            ---

            {frontMatter}

            Run `riktig-cs skill` and follow what it prints.

            """;
    }
}
