// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    class Cv { public static implicit operator Cv(int v) { Console.WriteLine("conv" + v); return new Cv(); } }
    static void Tk(Cv c) { }
    static void Run(bool c)
    {
        int n = 0;
        
        /*@a*/if (c)
        {
            n++;
            Tk(n);
        }
        else
        {
            n--;
            Tk(n);
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
