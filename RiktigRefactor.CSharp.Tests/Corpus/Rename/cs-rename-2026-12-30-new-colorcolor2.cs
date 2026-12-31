// ATTACK a C
using System;
class C { public static string S(object o) => "stat"; public string S(string o) => "inst"; } class P { static C /*@a*/x = new C(); static void Main() { Console.WriteLine(C.S("a")); Console.WriteLine(x.S("a")); } }
