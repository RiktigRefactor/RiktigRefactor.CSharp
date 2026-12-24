// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{

    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n += 1;
            if (n > 0) goto Q;
            n += 100;
            Q: ;
            Console.WriteLine("S" + n);
        }
        else
        {
            n += 2;
            if (n > 0) goto Q;
            n += 100;
            Q: ;
            Console.WriteLine("S" + n);
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
