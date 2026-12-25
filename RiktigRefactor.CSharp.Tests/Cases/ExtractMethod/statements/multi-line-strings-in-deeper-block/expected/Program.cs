using System;

class Program
{
    static string Text = "";

    static void Main()
    {
        foreach (var number in new[] { 1 })
        {
            if (number == 1)
            {
                Extracted();
            }
        }

        if (Text.ReplaceLineEndings("|") != "Dear|  readerHello|                Ada,")
        {
            throw new Exception(Text);
        }
    }

    private static void Extracted()
    {
        var name = "Ada";
        var raw = """
                    Dear
                      reader
                    """;
        var letter = $@"Hello
                {name},";
        if (raw.Length > 0)
        {
            Text = raw + letter;
        }
    }
}
