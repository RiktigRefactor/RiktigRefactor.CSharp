// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static void S(int n) => Console.WriteLine("S" + n);
    static void Run(bool c)
    {
        int n = 0; bool q = n == 0;
#if NOPE
        Act(() => {
#else
        {
#endif
        /*@a*/if (c)
        {
            n++;
            S(n);
        }
        else
        {
            n--;
            S(n);
        }
#if NOPE
        });
#else
        }
#endif
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
