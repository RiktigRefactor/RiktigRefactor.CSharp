// ATTACK a -
using System;
class P
{
    static void T(int v)
    {
        /*@a*/if (v == 1) { Console.WriteLine("first"); }
        // c

        if (v == 2) { Console.WriteLine("second"); }
    }
    static void Main() { T(1); T(2); }
}
