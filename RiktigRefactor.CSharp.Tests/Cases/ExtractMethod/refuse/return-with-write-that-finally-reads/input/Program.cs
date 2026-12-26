using System;

class Program
{
    static string log = "";

    static int Run(int amount)
    {
        var step = "start";
        try
        {
            if (amount > 0)
            {
                /*[*/step = "paid";
                return amount;/*]*/
            }
        }
        finally
        {
            log += step;
        }

        return 0;
    }

    static void Main()
    {
        Check(Run(5), 5);
        Check(log, "paid");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
