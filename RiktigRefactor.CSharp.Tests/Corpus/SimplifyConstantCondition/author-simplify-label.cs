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
        /*@a*/if (true)
        {
            top: i++;
            if (i < 3) goto top;
            goto end;
        }
        Console.WriteLine("skipped");
        end: Console.WriteLine(i);
        i = 0;
        /*@b*/if (false) { }
        else { more: i++; if (i < 4) goto more; }
        Console.WriteLine(i);
    }
}
