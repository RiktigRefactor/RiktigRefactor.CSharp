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
            try { F(n); throw new Exception(); }
            catch (Exception e) when (e.Message.Length > 0) { F(2); }
            finally { F(3); }
        }
        else
        {
            n--;
            try { F(n); throw new Exception(); }
            catch (Exception e) when (e.Message.Length > 0) { F(2); }
            finally { F(3); }
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
