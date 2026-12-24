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
        if (n == 0) goto M;
        L:
        /*@a*/if (c)
        {
            n += 1;
            Console.WriteLine("S" + n);
        }
        else
        {
            n += 2;
            Console.WriteLine("S" + n);
        }
        M: n += 3; Console.WriteLine("m" + n);
        if (n < 9) goto L;
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
