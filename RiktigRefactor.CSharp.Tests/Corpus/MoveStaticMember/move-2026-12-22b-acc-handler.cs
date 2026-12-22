// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
using System;
using System.Runtime.CompilerServices;
[InterpolatedStringHandler]
class H
{
    public string s = "";
    public H(int l, int f) { }
    H(int l, int f, out bool ok) { ok = true; s += "[private ctor]"; }
    public void AppendLiteral(string x) { s += x; }
    void AppendFormatted(int v) { s += "private:" + v; }
    public void AppendFormatted<T>(T v) { s += "public:" + v; }
    void AppendFormatted(string v, int alignment = 0, string? format = null) { s += "privfmt:" + v; }
    public void AppendFormatted(object v, int alignment = 0, string? format = null) { s += "pubfmt:" + v; }
    public static void Take(H h) => Console.WriteLine(h.s);
    public class P
    {
        public static void /*@a*/A() { Take($"x{1}"); }
        public static void /*@b*/B() { Take($"x{"s",3}"); }
        public static void /*@c*/C() { H h = $"lit{2}"; Take(h); }
    }
}
class Q { }
class Prog { static void Main() { H.P.A(); H.P.B(); H.P.C(); } }
