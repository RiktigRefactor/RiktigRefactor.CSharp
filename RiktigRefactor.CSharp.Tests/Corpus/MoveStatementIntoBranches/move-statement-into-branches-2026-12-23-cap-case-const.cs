// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);

    static void Run(int k)
    {
        object o = k;
        if (k % 2 == 0)
        {
            const int Name = 0;
            Log(Name);
        }
        else
        {
            const int Name = 1;
            Log(Name);
        }
        /*@a*/switch (o) { case Name: Log("match"); break; default: Log("no"); break; }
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
class Name { }
