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
            for (int i = 0; i < 1; i++)
            {
                if (i == 0)
                {
                    Show(@"q
                    r
");
                }
            }
        }
        else
        {
            n--;
            for (int i = 0; i < 1; i++)
            {
                if (i == 0)
                {
                    Show(@"q
                    r
");
                }
            }
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
