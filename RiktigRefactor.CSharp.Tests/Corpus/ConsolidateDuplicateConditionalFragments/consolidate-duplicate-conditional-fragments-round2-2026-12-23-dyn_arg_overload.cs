// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static void M(int a) => Console.WriteLine("int");
    static void M(string a) => Console.WriteLine("string");
    static void Run(bool c)
    {
        dynamic d = c ? 1 : "s";
        /*@a*/if (c)
        {
            d = "x";
            M(d);
        }
        else
        {
            d = 2;
            M(d);
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
