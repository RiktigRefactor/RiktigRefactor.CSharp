// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    class Acc { public int V; public void operator +=(int x) { V += x; Console.WriteLine("op" + V); } }
    static void Run(bool c)
    {
        int n = 0;
        var acc = new Acc(); var other = acc;
        
        /*@a*/if (c)
        {
            acc = new Acc();
            acc += 2;
        }
        else
        {
            n--;
            acc += 2;
        }
        
        Console.WriteLine(acc.V + " " + other.V);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
