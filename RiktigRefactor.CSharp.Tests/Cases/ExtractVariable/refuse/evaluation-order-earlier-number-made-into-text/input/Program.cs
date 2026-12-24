using System;
using System.Globalization;

static class Program
{
    static void Expect(string expected, string actual)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected}, but got {actual}.");
        }
    }

    static string UseGerman()
    {
        CultureInfo.CurrentCulture = new CultureInfo("de-DE");
        return " EUR";
    }

    static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        double price = 1.5;
        string text = price + /*[*/UseGerman()/*]*/;
        Expect("1.5 EUR", text);
    }
}
