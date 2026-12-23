// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Con = System.Console;
class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int f;

    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            Fake2 Con = new Fake2();
            Log("t");
        }
        else
        {
            Log("e");
        }
        /*@a*/Con.WriteLine("s" + k);
    }
    static void Main()
    {
        for (int k = 0; k < 4; k++)
        {
            try { Run(k); } catch (Exception e) { Console.WriteLine(e.GetType().Name + ": " + e.Message); }
            Console.WriteLine("--");
        }
    }
}
class Fake2 { public void WriteLine(string s) => System.Console.WriteLine("fake " + s); }
