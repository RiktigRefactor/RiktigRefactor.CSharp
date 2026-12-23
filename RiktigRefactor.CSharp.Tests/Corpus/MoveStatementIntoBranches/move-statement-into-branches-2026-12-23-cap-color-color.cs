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
            Shape Shape = new Shape();
            Log(Shape);
        }
        else
        {
            Log("e");
        }
        /*@a*/Log(Shape.Make(1));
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
class Shape { public static string Make(long x) => "static"; public string Make(int x) => "instance"; public override string ToString() => "S"; }
