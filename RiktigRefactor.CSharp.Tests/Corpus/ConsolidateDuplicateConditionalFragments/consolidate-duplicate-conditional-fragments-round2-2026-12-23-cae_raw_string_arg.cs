// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static void Chk(string v, [CallerArgumentExpression("v")] string e = "") => Console.WriteLine(e.Length);
    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            Chk("""
                a
                """);
        }
        else
        {
            n--;
            Chk("""
                a
                """);
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
