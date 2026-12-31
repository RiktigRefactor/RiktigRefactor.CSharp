// ATTACK a Q
using System;
using System.Runtime.CompilerServices;
using System.Text;
[InterpolatedStringHandler]
struct H { StringBuilder b; public H(int l, int f) { b = new(); } public void AppendLiteral(string s) => b.Append(s); public void AppendFormatted(object t) => b.Append("o").Append(t); public override string ToString() => b.ToString(); }
class P
{
    public static string /*@a*/Mk(int x) { H h = $"v{x}"; return h.ToString(); }
    static void Main() { Console.WriteLine(Mk(2)); }
}
namespace NN { class Q { } static class X { public static void AppendFormatted(this H h, int i) { } } }
class Q { }
