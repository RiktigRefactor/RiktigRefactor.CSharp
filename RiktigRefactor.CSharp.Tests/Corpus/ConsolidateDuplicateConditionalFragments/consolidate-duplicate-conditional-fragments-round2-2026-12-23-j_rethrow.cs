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
        
        try { throw new Exception("in"); } catch (Exception) {
        /*@a*/if (c)
        {
            n++;
            throw;
        }
        else
        {
            n--;
            throw;
        }
        }
        
    }
    static void Main()
    {
        try { Run(true); } catch (Exception e) { Console.WriteLine(e.Message); } try { Run(false); } catch (Exception e) { Console.WriteLine(e.Message); }
    }
}
