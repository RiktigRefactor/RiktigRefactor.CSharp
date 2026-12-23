using System;

class Program
{
    static string Run(bool isLong)
    {
        var result = "";
        if (isLong)
        {
            result += "long";
            foreach (var letter in "ab")
            {
                var text = letter
                    .ToString();
                result += text + @"
        verbatim" + $"""
                    raw {letter}
                      text
                    """;
            }
        }
        else
        {
                result += "short";
                foreach (var letter in "ab")
                {
                    var text = letter
                        .ToString();
                    result += text + @"
        verbatim" + $"""
                    raw {letter}
                      text
                    """;
                }
        }

        return result.Replace("\r\n", "\n");
    }

    static void Main()
    {
        const string Loop = "a\n        verbatimraw a\n  textb\n        verbatimraw b\n  text";
        if (Run(true) != "long" + Loop || Run(false) != "short" + Loop)
        {
            throw new Exception(Run(true) + Run(false));
        }
    }
}
