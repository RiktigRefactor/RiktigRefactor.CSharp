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
            unsafe
            {
                n++;
                Console.WriteLine(sizeof(int*) > 0 ? n : 0);
            }
        else
            unsafe
            {
                n--;
                Console.WriteLine(sizeof(int*) > 0 ? n : 0);
            }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
