// ATTACK a Q
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class CE : IEnumerable<int> { public void Add(int x, [CallerFilePath] string p = "") { Console.WriteLine("padd " + Path.GetFileName(p)); } public IEnumerator<int> GetEnumerator() { yield break; } IEnumerator IEnumerable.GetEnumerator() => GetEnumerator(); }
static class T { public static void Take(params CE c) { } }
class P
{
    public static void /*@a*/A() { T.Take(1, 2); }
}
class Prog { static void Main() { P.A(); } }
//// FILE Q.cs
class Q { }
