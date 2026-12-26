using System;

class Program
{
    static string log = "";

    static void Send(int amount, bool isOpen)
    {
        if (isOpen)
            /*[*/if (amount > 0)
            {
                log += "a";
                return;
            }
            else
            {
                log += "b";
                return;
            }/*]*/

        log += "c";
    }

    static string Run()
    {
        Send(1, true);
        Send(0, true);
        Send(1, false);
        return log;
    }

    static void Main()
    {
        Check(Run(), "abc");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
