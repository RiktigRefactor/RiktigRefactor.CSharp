using System;

class Program
{
    static string Run(int points)
    {
        if (points > 3)
        {
            if (points < 9)
            {
                var verbatim = @"one
        two";
                var raw = """
                three
                  four
                """;
                var interpolated = $@"{points}
    {points}
        six";
                /* a comment
                of two lines */
                return verbatim + raw + interpolated;
            }
        }

        return "none";
    }

    static void Main()
    {
        Check(Run(5).Replace("\r\n", "\n"), "one\n        twothree\n  four5\n    5\n        six");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
