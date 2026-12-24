using System;

class Program
{
    static Func<int, bool> isAbove = _ => false;

    static int Limit
    {
        set
        {
            /*[*/isAbove = number => number > value;/*]*/
        }
    }

    static void Main()
    {
        Limit = 3;
        if (!isAbove(4) || isAbove(3))
        {
            throw new Exception("Expected the limit to be 3.");
        }
    }
}
