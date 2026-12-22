// ATTACK a Q
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
ref struct D { public void Dispose([CallerFilePath] string p = "") { Console.WriteLine("dispose " + Path.GetFileName(p)); } }
class P
{
    public static void /*@a*/A() { using (new D()) { } }
}
class Prog { static void Main() { P.A(); } }
//// FILE Q.cs
class Q { }
