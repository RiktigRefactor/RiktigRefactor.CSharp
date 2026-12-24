// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static string? Get(bool c) => c ? "x" : null;
    static void Run(bool c)
    {
        string? s = Get(c);
        /*@a*/if (s != null)
        {
            Console.WriteLine("nn");
            Console.WriteLine(s?.Length ?? -1);
        }
        else
        {
            s = "zz";
            Console.WriteLine(s?.Length ?? -1);
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
