// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int f;
    static void Show(C c) => Log(c.S);
    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            Log("t");
        }
        else
        {
            Log("e");
        }
        /*@a*/Show([k
            + 1, 2]);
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
class C : System.Collections.IEnumerable { public string S = ""; public void Add(int v, [System.Runtime.CompilerServices.CallerArgumentExpression("v")] string? e = null) { S += "[" + e + "]"; } public System.Collections.IEnumerator GetEnumerator() => throw new NotImplementedException(); }
