// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static object gate = new();
    static void Run(bool c)
    {
        int n = 3;
        /*@a*/if (c)
            lock (gate)
            {
                n++;
                Console.WriteLine(System.Threading.Monitor.IsEntered(gate));
            }
        else
            lock (gate)
            {
                n--;
                Console.WriteLine(System.Threading.Monitor.IsEntered(gate));
            }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
