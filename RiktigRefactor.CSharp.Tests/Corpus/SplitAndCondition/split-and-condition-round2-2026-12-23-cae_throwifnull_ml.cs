// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

class P
{
    static bool A() => true;
    static bool B() => true;
    static void Show(string s) => Console.WriteLine("[" + s + "]");
    static void Main()
    {
        object? z = null;
        try
        {
            /*@a*/if (A() && B())
            {
                ArgumentNullException.ThrowIfNull(z ??
                    null);
            }
        }
        catch (Exception e) { Console.WriteLine(e.Message); }
    }
}
