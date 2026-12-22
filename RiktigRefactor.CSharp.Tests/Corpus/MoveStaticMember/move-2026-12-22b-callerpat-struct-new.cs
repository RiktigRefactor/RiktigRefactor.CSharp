// ATTACK a Q
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
struct C { public C([CallerFilePath] string p = "") { Console.WriteLine("sctor " + Path.GetFileName(p)); } }
class P
{
    public static void /*@a*/A() { var c = new C(); }
}
class Prog { static void Main() { P.A(); } }
//// FILE Q.cs
class Q { }
