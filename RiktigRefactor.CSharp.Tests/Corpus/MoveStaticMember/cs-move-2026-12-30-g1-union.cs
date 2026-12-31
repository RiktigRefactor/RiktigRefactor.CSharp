// ATTACK a U
// ATTACK b Q
using System;
union U(int, string) { public static int /*@b*/Cnt() => 2; }
class P { public static U /*@a*/Mk(int i) => i; public static string /*@c*/D(U u) => u switch { int i => "i" + i, string s => s, _ => "?" }; static void Main() { Console.WriteLine(D(Mk(3)) + U.Cnt()); } }
class Q { }
