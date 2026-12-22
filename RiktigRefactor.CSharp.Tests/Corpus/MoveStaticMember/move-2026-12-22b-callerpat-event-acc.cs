// ATTACK a Q
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
static class T { public static string W([CallerFilePath] string p = "") => Path.GetFileName(p); }
class P
{
    public static event Action /*@a*/A { add { Console.WriteLine(T.W()); } remove { } }
}
class Prog { static void Main() { P.A += () => { }; } }
//// FILE Q.cs
class Q { }
