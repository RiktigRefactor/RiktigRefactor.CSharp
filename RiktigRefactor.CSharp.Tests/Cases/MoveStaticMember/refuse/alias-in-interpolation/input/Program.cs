using System;

class Rates
{
}

class Program
{
    public const int /*|*/Rate = 5;

    static void Main()
    {
        var Rates = "x";
        var global = 1;
        var text = $"{Program.Rate} {global}{Rates}";
        if (text != "5 1x")
        {
            throw new Exception(text);
        }
    }
}
