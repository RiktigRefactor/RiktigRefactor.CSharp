// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static void Show(string s) { Console.WriteLine(s.Length + ":" + string.Join(",", s.Select(ch => (int)ch))); }
    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            Show("x" /* a
                b */ + "y");
        }
        else
        {
            n--;
            Show("x" /* a
                b */ + "y");
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
