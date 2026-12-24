// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static void Run(bool c)
    {
        int n = 0;
        
        /*@a*/if (c)
        {
            n++;
            Console.WriteLine(DateTime.MinValue switch { { Year: 1, Month: var m } when m == n => "a", { Year: > 0 } => "b", _ => "c" });
        }
        else
        {
            n--;
            Console.WriteLine(DateTime.MinValue switch { { Year: 1, Month: var m } when m == n => "a", { Year: > 0 } => "b", _ => "c" });
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
