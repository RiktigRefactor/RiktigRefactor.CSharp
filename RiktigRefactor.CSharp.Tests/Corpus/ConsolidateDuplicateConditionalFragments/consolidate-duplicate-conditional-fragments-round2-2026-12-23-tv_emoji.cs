// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static void S(int n) => Console.WriteLine("S" + n);
    static void T() => Console.WriteLine("T");
    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            S(n + "😀\ud83d".Length + "é".Length);
        }
        else
        {
            n--;
            S(n + "😀\ud83d".Length + "é".Length);
        }
        T();
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
