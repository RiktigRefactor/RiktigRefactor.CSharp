// ATTACK a Length
// ATTACK b Zz
// ATTACK c s2
// ATTACK d op_Addition
using System;
using System.Runtime.CompilerServices;
static class E { extension(string /*@c*/s) { public int /*@a*/L => s.Length * 100; public static string /*@b*/Mk(int i) => "m" + i; public int Q() => s.Length; public string /*@d*/A(string o) => o; } }
class P { static void Main() { Console.WriteLine("ab".L + "ab".Length + string.Mk(1) + "ab".Q() + E.get_L("abc") + "x".A("k")); } }
