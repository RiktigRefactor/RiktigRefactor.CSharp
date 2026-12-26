using System;

class Program
{
    static int Run(bool isOpen)
    {
        var total = 0;
        var round = 0;
        Func<int> first = null;
        again:
        total += 0;
        /*|*/if (round == 2)
        {
            return first() + total;
        }
        else
        {
            var number = round * 10;
            first ??= () => number;
        }

        round++;
        if (isOpen || !isOpen)
        {
            goto again;
        }

        return 0;
    }

    static void Main()
    {
        Check(Run(true), 0);
        Check(Run(false), 0);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
