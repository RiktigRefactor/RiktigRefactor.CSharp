using System;

class Program
{
    static string Run(bool isLong)
    {
        var result = "";
        /*|*/if (isLong)
        {
            result += "long";
            foreach (var letter in "ab")
            {
                result += letter + @"
        verbatim" + """
                    raw
                      text
                    """;
            }
        }
        else
        {
                result += "short";
                foreach (var letter in "ab")
                {
                    result += letter + @"
        verbatim" + """
                    raw
                      text
                    """;
                }
        }

        return result.Replace("\r\n", "\n");
    }

    static void Main()
    {
        const string Loop = "a\n        verbatimraw\n  textb\n        verbatimraw\n  text";
        if (Run(true) != "long" + Loop || Run(false) != "short" + Loop)
        {
            throw new Exception(Run(true) + Run(false));
        }
    }
}
