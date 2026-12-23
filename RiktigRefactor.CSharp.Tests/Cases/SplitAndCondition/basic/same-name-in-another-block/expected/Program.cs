using System;

class Program
{
    static string Describe(object first, object second)
    {
        var result = "";
        {
            if (first != null)
            {
                if (first is string text)
                {
                    result += text;
                }
            }
        }

        {
            var text = "2";
            result += text + second;
        }

        return result;
    }

    static void Main()
    {
        Check(Describe("a", "b"), "a2b");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
