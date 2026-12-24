// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    class Colour { public string Tag = "f"; public string Inst() => Tag; }
    static Colour Color = new Colour();
    static void Run(bool c)
    {
        int n = 0;
        
        /*@a*/if (c)
        {
            Colour Color = new Colour { Tag = "l" }; n += Color.GetHashCode() * 0;
            Console.WriteLine(Color.Inst());
        }
        else
        {
            n--;
            Console.WriteLine(Color.Inst());
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
