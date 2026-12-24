// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static string G<T>() => typeof(T).Name;
    static void Run(bool c)
    {
        int x = 1;
        /*@a*/if (c)
        {
            x++;
            Console.WriteLine(G<int>());
        }
        else
        {
            x--;
            Console.WriteLine(G<long>());
        }
        Console.WriteLine(x);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
