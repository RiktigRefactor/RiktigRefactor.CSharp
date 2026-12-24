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
        var lk = new System.Threading.Lock();
        /*@a*/if (c)
        {
            n++;
            using (lk.EnterScope()) { F(n); }
        }
        else
        {
            n--;
            using (lk.EnterScope()) { F(n); }
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
