using System;

class Program
{
    static string Describe(int code)
    {
        var text = "";
        switch (code)
        {
            case 1:
                (text, string? name) = Extracted(text);
                break;
            case 2:
                name = "two";
                text = name;
                break;
        }

        return text;
    }

    private static (string, string) Extracted(string text)
    {
        var name = "one";
        text = name.ToUpperInvariant();
        return (text, name);
    }

    static void Main()
    {
        if (Describe(1) != "ONE" || Describe(2) != "two" || Describe(3) != "")
        {
            throw new Exception($"Expected ONE, two and nothing, but got {Describe(1)}, {Describe(2)} and {Describe(3)}.");
        }
    }
}
