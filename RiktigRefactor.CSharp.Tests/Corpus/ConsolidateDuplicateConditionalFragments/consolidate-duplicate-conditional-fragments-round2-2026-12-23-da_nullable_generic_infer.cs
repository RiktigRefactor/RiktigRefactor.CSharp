// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static string? Get(bool c) => c ? "x" : null;
    static void Show<T>(T t) => Console.WriteLine(typeof(T) + " " + (t == null));
    static void Run(bool c)
    {
        string? s = Get(c);
        /*@a*/if (s != null)
        {
            Console.WriteLine("nn");
            Show(s);
        }
        else
        {
            Console.WriteLine("null");
            Show(s);
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
