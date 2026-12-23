using System;

class Program
{
    static unsafe string Run(bool isShown, string text)
    {
        /*|*/if (isShown && int.TryParse(text, out var number))
        {
            var alias = &number;
            (*alias)++;
            return number.ToString();
        }

        return "none";
    }

    static void Main()
    {
        Check(Run(true, "1") + Run(false, "1"), "2none");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
