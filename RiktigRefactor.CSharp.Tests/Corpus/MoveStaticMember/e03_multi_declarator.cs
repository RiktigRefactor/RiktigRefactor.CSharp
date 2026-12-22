// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 T
// ATTACK 4 T
// ATTACK 5 T
// ATTACK 6 T
// ATTACK 7 T
// ATTACK 8 T
// ATTACK 9 T
using System;
using System.Threading;
static class S {
    [ThreadStatic] public static int /*@1*/Ta, /*@2*/Tb;
    [ThreadStatic]
    // comment between
    public static int /*@3*/Tc;
    public const int /*@4*/Ka = 1, /*@5*/Kb = Ka + 1, Kc = Kb + 1;
    public static event Action? /*@6*/Ea, Eb;
    public static volatile int /*@7*/Va, Vb = 2;
    [field: ThreadStatic] public static int /*@8*/Pt { get; set; }
    [ThreadStatic, Obsolete("x")] public static int Td, /*@9*/Te;
}
static class T { }
static class Program {
    static int Read(Func<int> f) { int r = -1; var t = new Thread(() => r = f()); t.Start(); t.Join(); return r; }
    static void Main() {
    S.Ta = 5; S.Tb = 6; S.Tc = 7; S.Pt = 8;
    #pragma warning disable CS0618
    S.Td = 9; S.Te = 10;
    Console.WriteLine(Read(() => S.Ta) + " " + Read(() => S.Tb) + " " + Read(() => S.Tc) + " " + Read(() => S.Pt) + " " + Read(() => S.Td) + " " + Read(() => S.Te));
    Console.WriteLine(S.Ka + S.Kb + S.Kc); S.Ea += () => Console.WriteLine("ea"); S.Eb += () => Console.WriteLine("eb"); S.Va = 3; Console.WriteLine(S.Va + S.Vb); } }
