// ATTACK a Q
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
static class T { public static string W([CallerFilePath] string p = "") => Path.GetFileName(p); public static string Run(Func<string> f) => f(); }
class P
{
    public static string /*@a*/A(int k) => T.Run(() => T.Run(() => k + T.W()));
}
class Prog { static void Main() { Console.WriteLine(P.A(1)); } }
//// FILE Q.cs
class Q { }
