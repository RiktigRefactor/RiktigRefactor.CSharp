// ATTACK a -
// ATTACK b -
using System;
class P
{
    static void Main()
    {
        var v = 1;
        {
            /*@a*/if (v == 1) { Console.WriteLine("one"); }
        }
        if (v == 2) { Console.WriteLine("two"); }
        /*@b*/if (v == 1) { Console.WriteLine("one"); }
    }
}
