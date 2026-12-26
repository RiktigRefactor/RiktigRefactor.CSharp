using System;

class Program
{
    static string log = "";

    class Resource : IDisposable
    {
        public void Dispose() => log += "disposed ";
    }

    static int Read(int number)
    {
        using var resource = new Resource();
        return number;
    }

    static string Run()
    {
        var value = /*|*/Read(1);
        log += "after " + value;
        return log;
    }

    static void Main()
    {
        Check(Run(), "disposed after 1");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
