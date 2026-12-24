// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static void M(ref int a) { a += 10; }
    static void M(out int a, int b = 0) { a = 0; }
    static void Run(bool c)
    {
        int x = 1;
        /*@a*/if (c)
        {
            x++;
            M(ref x);
        }
        else
        {
            x--;
            M(out x, 0);
        }
        Console.WriteLine(x);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
