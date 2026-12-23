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
            int Shape = 5;
            Log(Shape);
        }
        else
        {
            Log("e");
        }
        /*@a*/Log(typeof(Shape).Name + new Shape() + Shape.Count);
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
class Shape { public static int Count = 3; public override string ToString() => "S"; }
