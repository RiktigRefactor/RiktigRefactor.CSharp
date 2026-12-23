// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);

    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            Foo nint = new Foo();
            Log(nint);
        }
        else
        {
            Log("e");
        }
        /*@a*/Log(nint.Parse("5"));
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
class Foo { public string Parse(string s) => "foo"; public override string ToString() => "F"; }
