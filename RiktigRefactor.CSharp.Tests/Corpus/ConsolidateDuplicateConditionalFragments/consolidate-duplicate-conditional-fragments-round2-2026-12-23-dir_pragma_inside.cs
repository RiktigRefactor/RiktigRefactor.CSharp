// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static void Where([CallerFilePath] string f = "", [CallerMemberName] string m = "") => Console.WriteLine(System.IO.Path.GetFileName(f) + " " + m);
    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            #pragma warning disable CS0219
            Where();
        }
        else
        {
            n--;
            #pragma warning disable CS0219
            Where();
        }

        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
