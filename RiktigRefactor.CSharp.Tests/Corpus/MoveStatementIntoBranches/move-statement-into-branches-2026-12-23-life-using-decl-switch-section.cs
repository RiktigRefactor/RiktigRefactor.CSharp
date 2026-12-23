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
            switch (k) { case 0: using (new D("z")) { } break; default: { using var d = new D("a"); Log("t"); break; } }
        }
        else
        {
            Log("e");
        }
        /*@a*/Log("s" + k);
        Log("after");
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
class D : IDisposable { string n; public D(string n) { this.n = n; Console.WriteLine("open " + n); } public void Dispose() => Console.WriteLine("close " + n); }
struct DS : IDisposable { public void Dispose() => Console.WriteLine("close struct"); }
ref struct RS { public void Dispose() => Console.WriteLine("close ref"); }
class AD : IAsyncDisposable { public System.Threading.Tasks.ValueTask DisposeAsync() { Console.WriteLine("close async"); return default; } }
