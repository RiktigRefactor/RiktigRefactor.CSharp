using System;

interface IPrinter
{
    string Print(int count, string text) => "default";
}

class Printer : IPrinter
{
    public string /*|*/Print(string text, int count) => $"printer {text} {count}";
}

class Program
{
    static void Main()
    {
        IPrinter printer = new Printer();
        Check(printer.Print(1, "a"), "default");
        Check(new Printer().Print("a", 1), "printer a 1");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
