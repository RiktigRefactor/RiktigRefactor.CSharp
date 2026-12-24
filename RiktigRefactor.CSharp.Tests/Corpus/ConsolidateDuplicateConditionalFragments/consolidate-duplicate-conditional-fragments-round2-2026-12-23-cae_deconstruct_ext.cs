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
        int n = 0; string a, b; (a, b) = n;
        /*@a*/if (c)
        {
            n++;
            (a, b) = n;
        }
        else
        {
            n--;
            (a, b) = n;
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
static class X { public static void Deconstruct(this int v, out string a, out string b) { a = "a" + v; b = "b"; Console.WriteLine(a); } }
