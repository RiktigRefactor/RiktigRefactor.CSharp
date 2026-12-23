// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static List<int> total = new();
    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            string total = "abc";
            Log(total);
        }
        else
        {
            Log("e");
        }
        /*@a*/Log(nameof(total.Count) + sizeof(int));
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

