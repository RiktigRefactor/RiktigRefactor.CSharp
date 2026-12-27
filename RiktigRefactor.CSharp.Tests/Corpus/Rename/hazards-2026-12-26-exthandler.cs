// ATTACK a AppendFormatted
// ATTACK b GetInterpolated
using System; using System.Runtime.CompilerServices;
[InterpolatedStringHandler] ref struct H { string s; public H(int l, int f) { s = ""; } public void AppendLiteral(string x) => s += x; public void AppendFormatted(object o) => s += "[" + o + "]"; public void /*@a*/AppendInt(int i) => s += "<" + i + ">"; public string Text => s; }
class P { static void /*@b*/Show(H h) => Console.WriteLine(h.Text); static void Main() { Show($"a{1}b{"q"}"); var h = new H(0, 0); h.AppendInt(4); Console.WriteLine(h.Text); } }
