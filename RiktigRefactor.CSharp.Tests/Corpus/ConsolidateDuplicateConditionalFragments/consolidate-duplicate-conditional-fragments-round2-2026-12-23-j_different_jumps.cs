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
            return;
        }
        else
        {
            n--; if (n < 0) throw new Exception();
            return;
        }
        
        
    }
    static void Main()
    {
        Run(true); try { Run(false); } catch { Console.WriteLine("ex"); }
    }
}
