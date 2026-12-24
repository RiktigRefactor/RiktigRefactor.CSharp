// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static async Task RunA(bool c)
    {
        int n = 0;
        
        /*@a*/if (c)
        {
            n++;
            try { throw new Exception(); } catch { await Task.Yield(); F(n); } finally { await Task.Yield(); }
        }
        else
        {
            n--;
            try { throw new Exception(); } catch { await Task.Yield(); F(n); } finally { await Task.Yield(); }
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        RunA(true).Wait(); RunA(false).Wait();
    }
}
