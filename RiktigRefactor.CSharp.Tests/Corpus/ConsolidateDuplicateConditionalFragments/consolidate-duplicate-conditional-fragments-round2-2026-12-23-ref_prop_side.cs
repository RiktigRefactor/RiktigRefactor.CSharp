// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static int p; static int Prop { get { Console.WriteLine("get"); return p; } set { Console.WriteLine("set" + value); p = value; } }
    static void Run(bool c)
    {
        int n = 0;
        
        
        /*@a*/if (c)
        {
            n++;
            Prop = Prop + 1;
        }
        else
        {
            n--;
            Prop = Prop + 1;
        }
        
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
