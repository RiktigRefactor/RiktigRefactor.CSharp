// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void Main()
    {
        for (int n = 0; n < 4; n++)
            switch (n)
            {
                case 0:
                    /*@a*/if (true) { Console.WriteLine("zero"); break; }
                    else { goto case 1; }
                case 1:
                    /*@b*/if (false) { int q = 1; Console.WriteLine(q); }
                    Console.WriteLine("one");
                    break;
                case 2:
                    /*@c*/if (true) { int r = 2; Console.WriteLine(r); }
                    goto case 1;
                default:
                    /*@d*/if (false) break; else return;
            }
    }
}
