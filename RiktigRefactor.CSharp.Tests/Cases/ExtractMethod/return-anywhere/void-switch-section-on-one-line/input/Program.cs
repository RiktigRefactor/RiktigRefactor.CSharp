using System;

class Program
{
    static string log = "";

    static void Send(int kind)
    {
        switch (kind)
        {
            case 1: /*[*/log += "one "; return;/*]*/
            case 2: log += "two "; break;
        }

        log += "end ";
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
