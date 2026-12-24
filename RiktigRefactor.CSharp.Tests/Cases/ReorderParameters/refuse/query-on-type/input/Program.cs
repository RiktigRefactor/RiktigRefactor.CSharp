using System;

static class Source
{
    public static string /*|*/Select(Func<int, int>? selector = null, int unused = 0) => $"{selector!(2)} {unused}";
}

class Program
{
    static void Main()
    {
        Check(from x in Source select x + 1, "3 0");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
