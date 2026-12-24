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
        
        try {
        /*@a*/if (c)
        {
            n++;
            throw new Exception("t" + n);
        }
        else
        {
            n--;
            throw new Exception("t" + n);
        }
        } catch (Exception e) when (F(n) > 0) { Console.WriteLine("c1" + e.Message); } catch (Exception e) { Console.WriteLine("c2" + e.Message); }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
