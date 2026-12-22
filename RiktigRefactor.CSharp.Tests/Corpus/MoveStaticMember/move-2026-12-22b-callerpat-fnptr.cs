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
    public static unsafe string /*@a*/A() { delegate*<string, string> f = &T.W; return f("x"); }
}
class Prog { static void Main() { Console.WriteLine(P.A()); } }
//// FILE Q.cs
class Q { }
