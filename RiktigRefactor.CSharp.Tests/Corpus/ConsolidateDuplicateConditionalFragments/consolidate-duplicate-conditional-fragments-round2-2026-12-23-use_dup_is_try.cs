// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    class Dz : IDisposable { string n; public Dz(string n) { this.n = n; Console.WriteLine("new " + n); } public void Dispose() => Console.WriteLine("dispose " + n); }
    class Az : IAsyncDisposable { public ValueTask DisposeAsync() { Console.WriteLine("adispose"); return default; } }
    ref struct Rz { public void Dispose() => Console.WriteLine("rdispose"); }
    static void S(int n) => Console.WriteLine("S" + n);
    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            try { S(n); } finally { Console.WriteLine("fin"); }
        }
        else
        {
            n--;
            try { S(n); } finally { Console.WriteLine("fin"); }
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
