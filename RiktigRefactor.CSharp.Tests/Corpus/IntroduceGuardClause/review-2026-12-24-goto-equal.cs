// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static void Main()
    {
        var list = new List<Func<int>>();
        var i = 0;
        top:
        i++;
        /*@a*/if (i < 4)
        {
            var x = 5;
            list.Add(() => x);
            if (i < 3)
            {
                goto top;
            }
            Console.WriteLine(list[0] == list[1]);
        }
    }
}
