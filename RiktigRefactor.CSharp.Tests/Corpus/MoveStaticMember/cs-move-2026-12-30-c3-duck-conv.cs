// ATTACK a Q --widen-accessibility
using System; using System.Runtime.CompilerServices;
[InterpolatedStringHandler] class H { public string S = ""; public H(int a, int b) { } public void AppendLiteral(string s) { } void AppendFormatted(int i) => S += "int"; public void AppendFormatted(object i) => S += "obj"; public static string /*@a*/F(H h) { h.AppendFormatted(1); return h.S; } }
class Q { }
class M { static void Main() { H h = $"{1}"; Console.WriteLine(h.S); Console.WriteLine(H.F(new H(0, 0))); } }
