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
        int n = 3;
        /*@a*/if (c)
        {
            n++;
            unsafe { int* p = &n; *p += 2; }
        }
        else
        {
            n--;
            unsafe { int* p = &n; *p += 2; }
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
