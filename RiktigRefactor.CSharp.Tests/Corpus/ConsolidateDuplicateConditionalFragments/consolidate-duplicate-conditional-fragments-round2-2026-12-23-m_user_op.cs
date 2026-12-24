// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    class Cv { public static Cv operator +(Cv a, int v) { Console.WriteLine("op" + v); return a; } }
    static void Run(bool c)
    {
        int n = 0;
        var cv = new Cv();
        /*@a*/if (c)
        {
            n++;
            cv = cv + n;
        }
        else
        {
            n--;
            cv = cv + n;
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
