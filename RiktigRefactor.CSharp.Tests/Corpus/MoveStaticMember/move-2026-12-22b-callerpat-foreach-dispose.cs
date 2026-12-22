// ATTACK a Q
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
ref struct En { public int Current => 0; public bool MoveNext() => false; public void Dispose([CallerFilePath] string p = "") { Console.WriteLine("endispose " + Path.GetFileName(p)); } }
class Src { public En GetEnumerator() => new En(); }
class P
{
    public static void /*@a*/A() { foreach (var x in new Src()) { } }
}
class Prog { static void Main() { P.A(); } }
//// FILE Q.cs
class Q { }
