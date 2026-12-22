// ATTACK a Q
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class B { public string F; public B([CallerFilePath] string p = "") { F = Path.GetFileName(p); } }
class D2 : B { }
class P
{
    public static string /*@a*/A() { return new Loc().F; }
    class Loc : B { }
}
class Prog { static void Main() { Console.WriteLine(P.A()); } }
//// FILE Q.cs
class Q { }
