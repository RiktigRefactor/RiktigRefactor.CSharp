// ATTACK a Q
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class AD { public ValueTask DisposeAsync(int k = 0, [CallerFilePath] string p = "") { Console.WriteLine("adispose " + Path.GetFileName(p)); return default; } }
class P
{
    public static async Task /*@a*/A() { await using AD d = new(), e = new(); }
}
class Prog { static void Main() { P.A().Wait(); } }
//// FILE Q.cs
class Q { }
