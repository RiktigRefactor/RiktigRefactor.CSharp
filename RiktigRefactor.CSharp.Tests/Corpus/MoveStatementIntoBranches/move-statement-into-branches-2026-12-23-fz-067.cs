// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int total; static string name = "fld"; static List<Action> acts = new();
    static int Bump() { Log("bump"); return 1; }
    static string E(object? v, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(v))] string? e = null) => "[" + e + "]";
    class D : IDisposable { string n; public D(string n) { this.n = n; Log("open " + n); } public void Dispose() => Log("close " + n); }
    static int Run(int k)
    {
        int acc = 0;
        for (int i = 0; i < 4; i++)
        {
            try
            {
                    if ((k + i) % 3 == 0)
                    {
                        if (i == 1) goto L178;
                        Log("pre");
                        L178: ;
                    }
                    else if ((k + i) % 3 == 1)
                    {
                        lock (typeof(P)) { }
                        int total = 2;
                        acc += total;
                    }
                    else
                    {
                        foreach (var q in new[] { 1 }) { acc += q; }
                    }
                /*@a*/break;
                Log("after" + i);
            }
            finally { Log("fin" + i + " " + acc + " " + total + name); }
        }
        Out:
        return acc;
    }
    static void Main()
    {
        for (int k = 0; k < 4; k++)
        {
            try { total = 0; name = "fld"; Log(Run(k)); Log(acts.Count); } catch (Exception e) { Console.WriteLine(e.GetType().Name + ": " + e.Message); }
            Console.WriteLine("--");
        }
    }
}

