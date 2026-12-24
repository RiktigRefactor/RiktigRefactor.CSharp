// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
public class P
{
    public class L : System.Collections.IEnumerable { public string Last = ""; public System.Collections.IEnumerator GetEnumerator() => throw new Exception(); }
    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            Console.WriteLine(new L {
                n +
                    1 }.Last);
        }
        else
        {
            n--;
            Console.WriteLine(new L {
                n +
                    1 }.Last);
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
static class X { public static void Add(this P.L l, int v, [CallerArgumentExpression("v")] string e = "") { l.Last = e; } }
