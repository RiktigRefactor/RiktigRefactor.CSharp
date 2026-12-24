// ATTACK a -
using System;
class P
{
    static void Main()
    {
        var v = 1;
        /*@a*/if (v == 1) { Console.WriteLine("one"); }
        void L() { if (v == 2) { Console.WriteLine("two"); } }
        if (v == 2) { Console.WriteLine("two"); }
        L();
    }
}
