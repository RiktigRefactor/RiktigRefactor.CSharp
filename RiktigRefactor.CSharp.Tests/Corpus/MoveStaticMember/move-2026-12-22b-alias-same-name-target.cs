// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
// ATTACK f Q
using System;
using Pt = (int X, int Y);
using L = System.Collections.Generic.List<int>;
using N = nint;
using F = System.Func<(int A, int B), int>;
using D = System.Collections.Generic.Dictionary<string, (int Lo, int Hi)>;
using Txt = System.Text;
class P
{
    public static int /*@a*/A() { Pt p = (1, 2); return p.X; }
    public static int /*@b*/B() { L l = new L { 1 }; return l.Count; }
    public static string /*@c*/C() { N n = 5; return n.GetType().Name; }
    public static int /*@d*/D1() { F f = t => t.A; return f((1, 2)); }
    public static int /*@e*/E() { var d = new D { ["k"] = (1, 2) }; return d["k"].Lo; }
    public static string /*@f*/Ff() => new Txt.StringBuilder("x").ToString() + typeof(Txt.Encoding).Namespace;
    static void Main() { Console.WriteLine(A() + B() + C() + D1() + E() + Ff()); }
}
//// FILE Q.cs
using Pt = (int Y, int X);
using L = System.Collections.Generic.List<long>;
using N = System.IntPtr;
using F = System.Func<(int B, int A), int>;
using D = System.Collections.Generic.Dictionary<string, (int Hi, int Lo)>;
using Txt = System.Text.RegularExpressions;
class Q { }
namespace System.Text.RegularExpressions { class StringBuilder { public StringBuilder(string s) { } public override string ToString() => "fake"; } class Encoding { } }
