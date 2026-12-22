// ATTACK a Q
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class En { public int Current => 0; public ValueTask<bool> MoveNextAsync([CallerFilePath] string p = "") { Console.WriteLine("amovenext " + Path.GetFileName(p)); return new(false); } }
class Src { public En GetAsyncEnumerator() => new En(); }
class P
{
    public static async Task /*@a*/A() { await foreach (var x in new Src()) { } }
}
class Prog { static void Main() { P.A().Wait(); } }
//// FILE Q.cs
class Q { }
