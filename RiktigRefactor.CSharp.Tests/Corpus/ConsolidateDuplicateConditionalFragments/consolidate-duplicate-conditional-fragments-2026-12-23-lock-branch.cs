// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        var o = new object();
        /*@a*/if (c) lock (o)
        {
            T("t");
            T(System.Threading.Monitor.IsEntered(o));
        }
        else lock (o)
        {
            T("f");
            T(System.Threading.Monitor.IsEntered(o));
        }
    }
}
