using System;

class Program
{
    static string Run(int kind, object value)
    {
        var result = "none";
        switch (kind)
        {
            case 1:
                if (value != null)
                {
                    if (value is string text)
                    {
                        result = text;
                    }
                }

                break;
            case 2:
                result = "two";
                break;
        }

        return result;
    }

    static void Main()
    {
        Check(Run(1, "x") + Run(1, 5) + Run(2, "x"), "xnonetwo");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
