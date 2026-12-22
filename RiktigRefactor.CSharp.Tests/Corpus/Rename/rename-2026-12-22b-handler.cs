// ATTACK a AppendFormatted
// ATTACK b AppendLiteral
// ATTACK c Fmt
// ATTACK d Lit
// ATTACK e ToStringAndClear
// ATTACK f AppendFormatted
using System;
using System.Runtime.CompilerServices;
using System.Text;
[InterpolatedStringHandler]
struct H
{
    StringBuilder sb;
    public H(int lit, int holes) { sb = new StringBuilder(); }
    public void /*@d*/AppendLiteral(string s) => sb.Append(s);
    public void /*@b*/Raw(string s) => sb.Append("!");
    public void /*@c*/AppendFormatted<T>(T t) => sb.Append("[" + t + "]");
    public void /*@a*/Special(int t) => sb.Append("<int " + t + ">");
    public string /*@e*/Done() => sb.ToString();
}
static class HX
{
    public static void /*@f*/Extra(this ref H h, string s) { }
}
class P
{
    static void Log(H h) => Console.WriteLine(h.Done());
    static void Main() { int x = 3; Log($"a{x}b{"s"}"); }
}
