// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 T
// ATTACK 4 T
// ATTACK 5 T
// ATTACK 6 T
// ATTACK 7 T
// ATTACK 8 T
using System;
using System.Runtime.CompilerServices;
static class Chk { public static void Show(object? v, [CallerArgumentExpression(nameof(v))] string e = "") => Console.WriteLine(e);
    public static T Tap<T>(this T v, [CallerArgumentExpression(nameof(v))] string e = "") { Console.WriteLine(e); return v; } }
static class S {
    public static bool /*@1_2*//*@1*/Flag => true;
    public static int /*@2*/Val() => 1;
    public const int /*@3*/Kk = 3;
    public static int /*@4*/Fld;
    public static int Rate = 5;
    public static void /*@5*/Body() { Chk.Show(Rate); }
    public static void Inner() { Chk.Show(Val6()); }
    public static int /*@6*/Val6() => 6;
    public static object? /*@7*/Obj;
    public static int /*@8*/Val8() => 8;
}
static class T { }
static class Program { static void Main() {
    Chk.Show(S.Flag); Chk.Show(S.Val()); Chk.Show(1 + S.Kk); Chk.Show(S.Fld); S.Body(); S.Inner();
    try { ArgumentNullException.ThrowIfNull(S.Obj); } catch (Exception ex) { Console.WriteLine(ex.Message); }
    S.Val8().Tap(); Chk.Show(() => S.Val8()); } }
