// ATTACK a Q
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class En { public int Current => 0; public ValueTask<bool> MoveNextAsync() => new(false); public ValueTask DisposeAsync([CallerFilePath] string p = "") { Console.WriteLine("aendispose " + Path.GetFileName(p)); return default; } }
class Src { public En GetAsyncEnumerator() => new En(); }
class P
{
    public static async Task /*@a*/A() { await foreach (var x in new Src()) { } }
}
class Prog { static void Main() { P.A().Wait(); } }
//// FILE Q.cs
class Q { }
