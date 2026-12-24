using System;

class Program
{
    static int balance = 100;

    static int Withdraw() => balance -= 30;

    static int Difference(in int before)
    {
        return before - /*[*/Withdraw()/*]*/;
    }

    static void Main()
    {
        var difference = Difference(in balance);
        if (difference != 30)
        {
            throw new Exception("difference " + difference);
        }
    }
}
