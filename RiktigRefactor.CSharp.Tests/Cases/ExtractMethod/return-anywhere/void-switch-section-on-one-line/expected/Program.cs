using System;

class Program
{
    static string log = "";

    static void Send(int kind)
    {
        switch (kind)
        {
            case 1: Extracted(); return;
            case 2: log += "two "; break;
        }

        log += "end ";
    }

    private static void Extracted()
    {
        log += "one "; return;
    }

    static string Run()
    {
        Send(1);
        Send(2);
        return log;
    }

    static void Main()
    {
        Check(Run(), "one two end ");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
