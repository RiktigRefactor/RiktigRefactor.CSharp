// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static async Task<int> RunA(bool c)
    {
        int n = 0;
        
        
        /*@a*/if (c)
        {
            await Task.Yield(); n++;
            return F(n);
        }
        else
        {
            n--;
            return F(n);
        }
        
        return -1;
    }
    static void Main()
    {
        Console.WriteLine(RunA(true).Result); Console.WriteLine(RunA(false).Result);
    }
}
