// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static void Tk(string s) => Console.WriteLine("str");
    static void Tk(object? s) => Console.WriteLine("obj");
    static void Run(bool c)
    {
        int n = 0;
        string? s = c ? "a" : null;
        /*@a*/if (c)
        {
            s = "x";
            Tk(s);
        }
        else
        {
            s = null;
            Tk(s);
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
