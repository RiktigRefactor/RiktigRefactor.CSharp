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
        Action<int> a = q => {
        /*@a*/if (c)
        {
            n += q;
            Console.WriteLine(q);
        }
        else
        {
            n--;
            Console.WriteLine(q);
        }
        }; a(5);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
