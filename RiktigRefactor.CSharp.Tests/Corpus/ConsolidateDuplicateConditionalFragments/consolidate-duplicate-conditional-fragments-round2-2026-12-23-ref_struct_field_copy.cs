// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    struct Sx { public int V; public void Inc() => V++; }
    static readonly Sx ro = default;
    static void Run(bool c)
    {
        int n = 0;
        Sx st = default;
        
        /*@a*/if (c)
        {
            st.V = 5;
            st.Inc();
        }
        else
        {
            st = ro;
            st.Inc();
        }
        
        Console.WriteLine(st.V + " " + ro.V);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
