// ATTACK a Q
// ATTACK b Q
using System;
union U(int, string);
class P { public static U /*@a*/Mk(int i) => i > 0 ? i : "neg"; public static string /*@b*/D(U u) => u switch { int i => "i" + i, string s => s, _ => "?" }; static void Main() { Console.WriteLine(D(Mk(3)) + D(Mk(-1))); } }
class Q { }
