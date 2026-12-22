// ATTACK a Q
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class CE : IEnumerable<int> { public CE([CallerFilePath] string p = "") { Console.WriteLine("cector " + Path.GetFileName(p)); } public void Add(int x) { } public IEnumerator<int> GetEnumerator() { yield break; } IEnumerator IEnumerable.GetEnumerator() => GetEnumerator(); }
class P
{
    public static void /*@a*/A() { CE c = [1]; }
}
class Prog { static void Main() { P.A(); } }
//// FILE Q.cs
class Q { }
