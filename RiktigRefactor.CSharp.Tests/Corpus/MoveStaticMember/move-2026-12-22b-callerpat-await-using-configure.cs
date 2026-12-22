// ATTACK a Q
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class AD : IAsyncDisposable { public ValueTask DisposeAsync() => default; }
static class T { public static AD Make([CallerFilePath] string p = "") { Console.WriteLine("make " + Path.GetFileName(p)); return new AD(); } }
class P
{
    public static async Task /*@a*/A() { await using var d = T.Make().ConfigureAwait(false); }
}
class Prog { static void Main() { P.A().Wait(); } }
//// FILE Q.cs
class Q { }
