// ATTACK a C
using System;
class C { public static string S = "s"; public string I = "i"; } class P { static C /*@a*/x = new C(); static void Main() { Console.WriteLine(C.S + x.I); } }
