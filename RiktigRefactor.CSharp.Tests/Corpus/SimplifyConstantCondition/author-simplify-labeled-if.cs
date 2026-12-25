// ATTACK a -
// ATTACK b -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void Main()
    {
        int i = 0;
        top: /*@a*/if (false) { Console.WriteLine("no"); }
        i++;
        if (i < 3) goto top;
        Console.WriteLine(i);
        two: /*@b*/if (true) { i++; Console.WriteLine(i); }
        if (i < 6) goto two;
    }
}
