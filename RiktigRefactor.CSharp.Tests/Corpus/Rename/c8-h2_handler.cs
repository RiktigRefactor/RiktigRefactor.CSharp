// ATTACK a Fmt
// ATTACK b AppendFormatted
// ATTACK c AppendLiteral
using System.Runtime.CompilerServices;
[InterpolatedStringHandler] ref struct H { public string s; public H(int l, int f) { s = ""; } public void AppendLiteral(string x) { s += x; } public void /*@a*/AppendFormatted(int t) { s += "<int>"; } public void AppendFormatted(object t) { s += "<obj>"; } public void /*@b*/Other(string t) { s += "<str>"; } public void /*@c*/Lit(object o) { } }
class P { static string F(H h) => h.s; static void Main() { System.Console.WriteLine(F($"a{1}b{"s"}")); } }
