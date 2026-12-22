// ATTACK a Q
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class MyAttribute : Attribute { public string F; public MyAttribute([CallerFilePath] string p = "") { F = Path.GetFileName(p); } }
class P
{
    [My] public static string /*@a*/A() => "";
}
class Prog { static void Main() { Console.WriteLine(((MyAttribute)Attribute.GetCustomAttribute(typeof(P).GetMethod("A") ?? typeof(Q).GetMethod("A")!, typeof(MyAttribute))!).F); } }
//// FILE Q.cs
class Q { }
