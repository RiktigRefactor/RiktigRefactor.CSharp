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
    static async Task RunA(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            await using (new Az()) { S(n); }
        }
        else
        {
            n--;
            await using (new Az()) { S(n); }
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        RunA(true).Wait(); RunA(false).Wait();
    }
}
