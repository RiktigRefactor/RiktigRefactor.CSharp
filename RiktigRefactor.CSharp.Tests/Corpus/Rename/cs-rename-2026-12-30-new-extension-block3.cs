// ATTACK a T2
// ATTACK b F
using System;
static class E { extension</*@a*/T>(T t) where T : struct { public string /*@b*/G() => "ext " + typeof(T); } public static string F(this object o) => "obj"; }
class P { static void Main() { Console.WriteLine(1.F() + 1.G()); } }
