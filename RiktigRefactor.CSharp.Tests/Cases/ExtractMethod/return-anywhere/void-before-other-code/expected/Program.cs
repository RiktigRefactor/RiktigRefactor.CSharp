using System;

class Program
{
    static string log = "";

    static void Send(int amount)
    {
        if (amount < 0)
        {
            Extracted(amount);
            return;
        }

        log += amount + " ";
    }

    private static void Extracted(int amount)
    {
        if (amount < -10)
        {
            log += "far ";
            return;
        }

        log += "near ";
        return;
    }

    static string Run()
    {
        Send(-20);
        Send(-1);
        Send(3);
        return log;
    }

    static void Main()
    {
        Check(Run(), "far near 3 ");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
