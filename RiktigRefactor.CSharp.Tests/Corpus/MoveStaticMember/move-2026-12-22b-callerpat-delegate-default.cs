// ATTACK a Q
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
delegate string Dl([CallerFilePath] string p = "");
static class T { public static Dl Get() => p => Path.GetFileName(p); }
class P
{
    public static string /*@a*/A() { Dl d = T.Get(); return d() + d.Invoke(); }
}
class Prog { static void Main() { Console.WriteLine(P.A()); } }
//// FILE Q.cs
class Q { }
