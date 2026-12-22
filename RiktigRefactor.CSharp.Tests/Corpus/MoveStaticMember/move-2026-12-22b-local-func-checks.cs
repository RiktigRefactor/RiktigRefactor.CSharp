// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
// ATTACK f Q
// ATTACK g Q
// ATTACK h Q
// ATTACK i Q
using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
static class L { public static string Where([CallerFilePath] string f = "") => Path.GetFileName(f); public static string Expr(int v, [CallerArgumentExpression("v")] string e = "") => e; }
class P
{
    static int Secret() => 42;
    public static int Rate = 2;
    public static string /*@a*/A() { string Loc() => L.Where(); return Loc(); }
    public static string /*@b*/B() { Func<string> f = () => L.Where(); return f(); }
    public static string /*@c*/C() { string Loc() => L.Expr(Rate); return Loc(); }
    public static string /*@d*/D() { static string Loc() { Func<string> g = () => L.Expr(Rate); return g(); } return Loc(); }
    public static int /*@e*/E() { [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = "Secret")] static extern int Call(P? p); return Call(null); }
    public static int /*@f*/F() { [DllImport("libc")] static extern int getpid(); return getpid() > 0 ? 1 : 0; }
    public static int /*@g*/G(object o) { int Loc(dynamic d) => d.Length; return Loc(o); }
    public static int /*@h*/H() { int Loc() { lock (typeof(P)) { return 1; } } return Loc(); }
    public static int /*@i*/Hidden() => 9;
    static void Main() { Console.WriteLine(A() + B() + C() + D() + E() + F() + G("abc") + H() + Other.Use()); }
}
class Other
{
    public static int Use() { [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = "Hidden")] static extern int Call(P? p); return Call(null); }
}
//// FILE Q.cs
class Q { }
