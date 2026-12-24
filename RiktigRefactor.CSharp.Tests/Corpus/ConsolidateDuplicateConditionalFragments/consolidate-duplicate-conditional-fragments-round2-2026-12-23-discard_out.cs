// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static void M(out int a) { a = 5; }
    static void M(out string a) { a = "s"; Console.WriteLine("str"); }
    static void Run(bool c)
    {
        Func<object> g;
        /*@a*/if (c)
        {
            string _ = "q";
            g = () => _;
            M(out _);
        }
        else
        {
            int _ = 2;
            g = () => _;
            M(out _);
        }
        Console.WriteLine(g());
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
