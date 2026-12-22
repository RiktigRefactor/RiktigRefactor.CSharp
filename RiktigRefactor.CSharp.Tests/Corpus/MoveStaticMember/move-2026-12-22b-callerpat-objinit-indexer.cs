// ATTACK a Q
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class Ix { public int this[int i, [CallerFilePath] string p = ""] { get => 0; set { Console.WriteLine("ixset " + Path.GetFileName(p)); } } }
class P
{
    public static void /*@a*/A() { var x = new Ix { [0] = 1 }; }
}
class Prog { static void Main() { P.A(); } }
//// FILE Q.cs
class Q { }
