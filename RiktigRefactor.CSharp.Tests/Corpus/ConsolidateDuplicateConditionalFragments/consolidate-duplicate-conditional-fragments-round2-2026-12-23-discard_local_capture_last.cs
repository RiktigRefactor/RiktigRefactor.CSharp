// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F() => 42;
    static void Run(bool c)
    {
        Func<int> g;
        /*@a*/if (c)
        {
            g = () => 0;
            _ = F();
        }
        else
        {
            int _ = 1;
            g = () => _;
            _ = F();
        }
        Console.WriteLine(g());
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
