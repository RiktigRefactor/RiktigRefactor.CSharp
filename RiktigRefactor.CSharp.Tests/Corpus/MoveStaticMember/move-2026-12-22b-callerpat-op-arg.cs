// ATTACK a Q
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class V { public static V operator +(V a, V b) => a; public static implicit operator V(string s) => new V(); }
static class T { public static string W([CallerFilePath] string p = "") => Path.GetFileName(p); }
class P
{
    public static string /*@a*/A => T.W();
}
class Prog { static void Main() { Console.WriteLine(P.A); } }
//// FILE Q.cs
class Q { }
