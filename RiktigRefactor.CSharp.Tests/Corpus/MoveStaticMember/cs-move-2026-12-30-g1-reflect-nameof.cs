// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
using System;
class P { public static int /*@a*/F() => 1; public static int /*@b*/G() => 1; public static int /*@c*/H = 1; public static int /*@d*/I => 1; const string N = nameof(G); static string W(string s) => s; static void Main() { Console.WriteLine(typeof(P).GetMethod(nameof(F)) == null); Console.WriteLine(typeof(P).GetMethod(W(N)) == null); var n = nameof(H); var t = typeof(P); Console.WriteLine(t.GetField(n) == null); var o = new { I }; foreach (var p in o.GetType().GetProperties()) Console.WriteLine(t.GetProperty(p.Name) == null); } }
class Q { }
