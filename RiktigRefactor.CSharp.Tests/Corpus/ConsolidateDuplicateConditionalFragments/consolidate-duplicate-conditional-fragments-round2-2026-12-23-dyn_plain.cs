// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static dynamic d = "abc";
    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            Console.WriteLine(d.Substring(n + 1));
        }
        else
        {
            n--;
            Console.WriteLine(d.Substring(n + 1));
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
