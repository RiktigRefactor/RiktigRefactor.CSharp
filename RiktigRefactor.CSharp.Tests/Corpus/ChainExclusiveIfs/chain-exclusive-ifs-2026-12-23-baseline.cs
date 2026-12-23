// ATTACK a -
// ATTACK b -
using System;
class P
{
    static void M(int count)
    {
        /*@a*/if (count == 1)
        {
            Console.WriteLine("one");
        }
        if (count == 2)
        {
            Console.WriteLine("two");
        }
    }
    static void N(int count)
    {
        /*@b*/if (count == 1)
        {
            Console.WriteLine("one");
            count = 2;
        }
        if (count == 2)
        {
            Console.WriteLine("two");
        }
    }
    static void Main()
    {
        for (var i = 0; i < 4; i++) { M(i); N(i); }
    }
}
