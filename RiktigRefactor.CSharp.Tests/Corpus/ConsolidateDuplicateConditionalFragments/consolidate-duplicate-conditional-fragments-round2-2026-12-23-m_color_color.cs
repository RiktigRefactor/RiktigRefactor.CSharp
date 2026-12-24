// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    class Color { public static string Name() => "static"; }
    static void Run(bool c)
    {
        int n = 0;
        
        /*@a*/if (c)
        {
            Color Color = new Color(); n += Color.GetHashCode() * 0;
            Console.WriteLine(Color.Name());
        }
        else
        {
            n--;
            Console.WriteLine(Color.Name());
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
