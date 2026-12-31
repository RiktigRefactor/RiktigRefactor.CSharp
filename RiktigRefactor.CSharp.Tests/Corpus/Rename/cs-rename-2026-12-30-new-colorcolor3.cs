// ATTACK a C
using System;
class C { public static string S(object o) => "stat"; } static class X { public static string S(this C c, string s) => "ext"; } class P { static C /*@a*/x = new C(); static void Main() { Console.WriteLine(C.S("a")); Console.WriteLine(x.S("a")); } }
