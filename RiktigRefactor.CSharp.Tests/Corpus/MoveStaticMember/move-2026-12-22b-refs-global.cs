// ATTACK a0 Q
// ATTACK a1 Q
// ATTACK a2 Q
// ATTACK a3 Q
// ATTACK a4 Q
// ATTACK a5 Q
// ATTACK a6 Q
// ATTACK a7 Q
// ATTACK a8 Q
// ATTACK a9 Q
// ATTACK a10 Q
// ATTACK a11 Q
// ATTACK a12 Q
// ATTACK a13 Q
// ATTACK a14 Q
// ATTACK a15 Q
// ATTACK a16 Q
// ATTACK a17 Q
// ATTACK a18 Q
// ATTACK a19 Q
// ATTACK a20 Q
// ATTACK a21 Q
// ATTACK a22 Q
// ATTACK a23 Q
// ATTACK a24 Q
// ATTACK a25 Q
// ATTACK a26 Q
// ATTACK a27 Q
// ATTACK a28 Q
// ATTACK a29 Q
// ATTACK a30 Q
// ATTACK a31 Q
// ATTACK a32 Q
// ATTACK a33 Q
// ATTACK a34 Q
// ATTACK a35 Q
// ATTACK a36 Q
// ATTACK a37 Q
// ATTACK a38 Q
// ATTACK a39 Q
// ATTACK a40 Q
// ATTACK a41 Q
// ATTACK a42 Q
// ATTACK a43 Q
// ATTACK a44 Q
// ATTACK a45 Q
// ATTACK a46 Q
// ATTACK a47 Q
// ATTACK a48 Q
// ATTACK a49 Q
// ATTACK a50 Q
// ATTACK a51 Q
// ATTACK a52 Q
// ATTACK a53 Q
// ATTACK a54 Q
// ATTACK a55 Q
// ATTACK a56 Q
// ATTACK a57 Q
// ATTACK a58 Q
// ATTACK a59 Q
using System;
using System.Linq;

class MyAttribute : Attribute { public MyAttribute(int x) { } }
class P
{
    public const int /*@a0*/X0 = 5;
    public const int /*@a1*/X1 = 5;
    public const int /*@a2*/X2 = 5;
    public const int /*@a3*/X3 = 5;
    public const int /*@a4*/X4 = 5;
    public const int /*@a5*/X5 = 5;
    public const int /*@a6*/X6 = 5;
    public const int /*@a7*/X7 = 5;
    public const int /*@a8*/X8 = 5;
    public const int /*@a9*/X9 = 5;
    public const int /*@a10*/X10 = 5;
    public const int /*@a11*/X11 = 5;
    public const int /*@a12*/X12 = 5;
    public const int /*@a13*/X13 = 5;
    public const int /*@a14*/X14 = 5;
    public const int /*@a15*/X15 = 5;
    public const int /*@a16*/X16 = 5;
    public const int /*@a17*/X17 = 5;
    public const int /*@a18*/X18 = 5;
    public const int /*@a19*/X19 = 5;
    public const int /*@a20*/X20 = 5;
    public const int /*@a21*/X21 = 5;
    public const int /*@a22*/X22 = 5;
    public const int /*@a23*/X23 = 5;
    public const int /*@a24*/X24 = 5;
    public const int /*@a25*/X25 = 5;
    public const int /*@a26*/X26 = 5;
    public static int /*@a27*/X27 = 5;
    public static int /*@a28*/X28 = 5;
    public static int /*@a29*/X29 = 5;
    public static int /*@a30*/X30 = 5;
    public static int /*@a31*/X31 = 5;
    public static int /*@a32*/X32 = 5;
    public static int /*@a33*/X33 = 5;
    public static int /*@a34*/X34 = 5;
    public static int /*@a35*/X35 = 5;
    public static int /*@a36*/X36 = 5;
    public static int /*@a37*/X37 = 5;
    public static int /*@a38*/X38 = 5;
    public static int /*@a39*/X39 = 5;
    public static int /*@a40*/X40 = 5;
    public static int? /*@a41*/X41 { get => s41; set => s41 = value; } public static int? s41;
    public static int? /*@a42*/X42 { get => s42; set => s42 = value; } public static int? s42;
    public static int? /*@a43*/X43 { get => s43; set => s43 = value; } public static int? s43;
    public static int? /*@a44*/X44 { get => s44; set => s44 = value; } public static int? s44;
    public static int /*@a45*/X45(int x) => x + 1;
    public static int /*@a46*/X46(int x) => x + 1;
    public static int /*@a47*/X47(int x) => x + 1;
    public static int /*@a48*/X48(int x) => x + 1;
    public static int /*@a49*/X49(int x) => x + 1;
    public static int /*@a50*/X50(int x) => x + 1;
    public static int /*@a51*/X51(int x) => x + 1;
    public static int /*@a52*/X52(int x) => x + 1;
    public static int /*@a53*/X53(int x) => x + 1;
    public static int /*@a54*/X54(int x) => x + 1;
    public static int /*@a55*/X55(int x) => x + 1;
    public static int /*@a56*/X56(int x) => x + 1;
    public static int /*@a57*/X57(int x) => x + 1;
    public static event Action? /*@a58*/X58 { add { ev58 += value; } remove { ev58 -= value; } } public static Action? ev58; public static void Raise58() => ev58?.Invoke();
    public static event Action? /*@a59*/X59 { add { ev59 += value; } remove { ev59 -= value; } } public static Action? ev59; public static void Raise59() => ev59?.Invoke();
}
class Q { }
namespace NS.Deep { class Q2 { } }
unsafe class Prog
{
    static int Apply(Func<int, int> f, int x) => f(x);
    static void T0() {  Console.WriteLine(global::P.X0); }
    static void T1() {  Console.WriteLine($"{((global::P.X1))}" + $"{{1}}"); }
    static void T2() {  switch (5) { case global::P.X2: Console.WriteLine("hit"); break; } }
    static void T3() {  Console.WriteLine(5 is global::P.X3 ? 1 : 2); }
    static void T4() {  Console.WriteLine(5 is not global::P.X4); }
    static void T5() {  Console.WriteLine(5 is > global::P.X5 or < global::P.X5); }
    static void T6() {  Console.WriteLine(5 switch { global::P.X6 => "a", _ => "b" }); }
    static void T7() {  int[] a = new int[global::P.X7]; Console.WriteLine(a[..global::P.X7].Length + a[^global::P.X7]); }
    static int Dflt(int v = global::P.X8) => v;
    static void T8() {  Console.WriteLine(Dflt()); }
    static void T9() {  Console.WriteLine(new { global::P.X9 }); }
    static void T10() {  var t = (global::P.X10, 2); Console.WriteLine(t); }
    static void T11() {  Console.WriteLine(true ? global::P.X11 : 0); }
    static void T12() {  Console.WriteLine(true?global::P.X12:0); }
    static void T13() {  Console.WriteLine(-global::P.X13 + +global::P.X13 - -global::P.X13 * ~global::P.X13); }
    static void T14() {  Console.WriteLine((long)global::P.X14 + (int)(global::P.X14)); }
    static void T15() {  Console.WriteLine(nameof(global::P.X15) + typeof(Prog).Name); }
    [Obsolete("x" + nameof(global::P.X16))] [My(global::P.X16)] class Marked { }
    enum E0 { EA, B = global::P.X16 - 4 }
    static void T16() {  Console.WriteLine(Attribute.GetCustomAttributes(typeof(Marked)).Length); }
    static void T17() {  Console.WriteLine((E0)1 == E0.B); }
    static void T18() {  unsafe { int* p = stackalloc int[global::P.X18]; Console.WriteLine(sizeof(int) * global::P.X18); } }
    static void T19() {  goto L; L: Console.WriteLine(global::P.X19); }
    static void T20() {  Console.WriteLine(checked(global::P.X20 + 1) + unchecked(global::P.X20) + default(int)); }
    static void T21() {  Console.WriteLine(new[] { global::P.X21, 1 }.Length + new System.Collections.Generic.List<int> { global::P.X21 }.Count); }
    static void T22() {  Console.WriteLine(new System.Collections.Generic.Dictionary<int,int> { [global::P.X22] = global::P.X22 }.Count); }
    static void T23() {  Console.WriteLine(from x in new[] { 1 } where x < global::P.X23 orderby global::P.X23 select x + global::P.X23); }
    static void T24() {  Console.WriteLine(global::P.X24.ToString() + global::P.X24.CompareTo(1)); }
    static void T25() {  Console.WriteLine((global::P.X25)is 5); }
    static void T26() {  Console.WriteLine(1 <global::P.X26&&global::P.X26> 0); }
    static void T27() {  global::P.X27 = 4; global::P.X27++; ++global::P.X27; global::P.X27 += 2; global::P.X27 <<= 1; Console.WriteLine(global::P.X27); }
    static void T28() {  ref int r = ref global::P.X28; r++; Console.WriteLine(global::P.X28); }
    static void T29() {  int.TryParse("12", out global::P.X29); Console.WriteLine(global::P.X29); }
    static void T30() {  System.Threading.Interlocked.Increment(ref global::P.X30); Console.WriteLine(global::P.X30); }
    static void T31() {  (global::P.X31, var z) = (8, 9); Console.WriteLine(global::P.X31 + z); }
    static void T32() {  unsafe { fixed (int* p = &global::P.X32) { *p = 77; } } Console.WriteLine(global::P.X32); }
    static void T33() {  Func<int> g = () => global::P.X33; global::P.X33 = 3; Console.WriteLine(g()); }
    static void T34() {  Console.WriteLine(global::P.X34--); }
    static void T35() {  global::P.X35 = global::P.X35 = 6; Console.WriteLine(global::P.X35); }
    static void T36() {  foreach (var q in new[] { 1, 2 }) global::P.X36 += q; Console.WriteLine(global::P.X36); }
    static void T37() {  for (global::P.X37 = 0; global::P.X37 < 3; global::P.X37++) { } Console.WriteLine(global::P.X37); }
    static void T38() {  Console.WriteLine(global::P.X38 switch { 0 => "zero", _ => "n" }); }
    static void T39() {  lock (typeof(Prog)) { global::P.X39++; } Console.WriteLine(global::P.X39); }
    static void T40() {  Console.WriteLine($"{(global::P.X40),3}|{(global::P.X40):D2}|{((global::P.X40) > 0 ? 1 : 2)}"); }
    static void T41() {  global::P.X41 = 4; global::P.X41++; global::P.X41 += 2; global::P.X41 ??= 1; Console.WriteLine(global::P.X41); }
    static void T42() {  (global::P.X42, var z) = (8, 9); Console.WriteLine(global::P.X42 + z); }
    static void T43() {  Console.WriteLine(global::P.X43 is null); }
    static void T44() {  Console.WriteLine(global::P.X44?.ToString() ?? "null"); }
    static void T45() {  Console.WriteLine(global::P.X45(1)); }
    static void T46() {  Func<int, int> g = global::P.X46; Console.WriteLine(g(2)); }
    static void T47() {  Console.WriteLine(new[] { 1, 2 }.Select(global::P.X47).Sum()); }
    static void T48() {  Console.WriteLine(global::P.X48(global::P.X48(global::P.X48(1)))); }
    static void T49() {  var g = global::P.X49; Console.WriteLine(g(3)); }
    static void T50() {  Console.WriteLine(nameof(global::P.X50)); }
    static void T51() {  unsafe { delegate*<int, int> fp = &global::P.X51; Console.WriteLine(fp(4)); } }
    static void T52() {  Console.WriteLine(new Func<int, int>(global::P.X52)(5)); }
    static void T53() {  Delegate dd = (Func<int, int>)global::P.X53; Console.WriteLine(dd.DynamicInvoke(6)); }
    static void T54() {  Console.WriteLine(global::P.X54 (1) + global::P.X54
(2)); }
    static void T55() {  Console.WriteLine(Apply(global::P.X55, 3)); }
    static void T56() {  Console.WriteLine($"{(global::P.X56(1))}"); }
    static void T57() {  Console.WriteLine(global::P.X57(x: 1)); }
    static void T58() {  Action h = () => Console.WriteLine("h"); global::P.X58 += h; global::P.X58 -= h; global::P.X58 += h; P.Raise58(); }
    static void T59() {  global::P.X59 += () => Console.WriteLine("l"); P.Raise59(); }
    static void Main() { T0(); T1(); T2(); T3(); T4(); T5(); T6(); T7(); T8(); T9(); T10(); T11(); T12(); T13(); T14(); T15(); T16(); T17(); T18(); T19(); T20(); T21(); T22(); T23(); T24(); T25(); T26(); T27(); T28(); T29(); T30(); T31(); T32(); T33(); T34(); T35(); T36(); T37(); T38(); T39(); T40(); T41(); T42(); T43(); T44(); T45(); T46(); T47(); T48(); T49(); T50(); T51(); T52(); T53(); T54(); T55(); T56(); T57(); T58(); T59(); }
}
