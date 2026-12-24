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
        {
            n++;
            lock (gate) { Console.WriteLine(System.Threading.Monitor.IsEntered(gate) + " " + n); }
        }
        else
        {
            n--;
            lock (gate) { Console.WriteLine(System.Threading.Monitor.IsEntered(gate) + " " + n); }
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
