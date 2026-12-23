using System;

class Program
{
    static string Double(bool isShown, string text)
    {
        /*|*/if (isShown)
        {
            if (int.TryParse(text, out var number))
            {
                number *= 2;
                return number.ToString();
            }
        }

        return "none";
    }

    static void Main()
    {
        Check(Double(true, "21") + Double(true, "x") + Double(false, "21"), "42nonenone");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
