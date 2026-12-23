// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int f;

    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            Fake System = new Fake();
            Log("t");
        }
        else
        {
            Log("e");
        }
        /*@a*/System.Console.WriteLine("s" + k);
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
class Fake { public Fake2 Console = new Fake2(); }
class Fake2 { public void WriteLine(string s) => System.Console.WriteLine("fake " + s); }
