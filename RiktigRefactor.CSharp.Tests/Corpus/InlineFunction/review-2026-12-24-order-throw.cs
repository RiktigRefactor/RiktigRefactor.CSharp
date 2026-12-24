// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int Get(string s) => s.Length;
    static int Side() { Console.WriteLine("side"); return 1; }
    static int Two(int a, int b) => a + b;
    static void Main()
    {
        try
        {
            Console.WriteLine(Two(/*@a*/Get(null), Side()));
        }
        catch (Exception e)
        {
            Console.WriteLine(e.GetType().Name);
        }
    }
}
