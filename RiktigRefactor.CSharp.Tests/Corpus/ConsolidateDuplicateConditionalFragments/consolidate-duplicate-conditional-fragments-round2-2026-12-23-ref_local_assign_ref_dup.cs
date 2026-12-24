// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static void Run(bool c)
    {
        int n = 0;
        int a = 1, b = 2; ref int r = ref a;
        
        /*@a*/if (c)
        {
            r = 5;
            r = ref b;
        }
        else
        {
            r = 6;
            r = ref b;
        }
        
        r = 9; Console.WriteLine(a + " " + b);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
