// ATTACK a0 Q0
// ATTACK a1 Q1
// ATTACK a2 Q2
// ATTACK a3 Q3
// ATTACK a4 Q4
// ATTACK a5 Q5
// ATTACK a6 Q6
// ATTACK a7 Q7
// ATTACK a8 Q8
// ATTACK a9 Q9
// ATTACK a10 Q10
// ATTACK a11 Q11
// ATTACK a12 Q12
// ATTACK a13 Q13
// ATTACK a14 Q14
// ATTACK a15 Q15
// ATTACK a16 Q16
// ATTACK a17 Q17
using System;
using System.Runtime.CompilerServices;
static class Log { public static int Say(string s) { Console.WriteLine(s); return 1; } }
class P0 { public static int count = Log.Say("P0 init"); public static readonly int ro = Log.Say("P0 ro"); public static int Get() => count;
    public static int /*@a0*/M(int a) { Log.Say("M0 start"); return P0.count + a; } }
class Q0 { public static int qhook = Log.Say("Q0 init"); }
class P1 { public static int count = Log.Say("P1 init"); public static readonly int ro = Log.Say("P1 ro"); public static int Get() => count;
    public static int /*@a1*/M(int a) { Log.Say("M1 start"); if (a > 100) return P1.count; return 0; } }
class Q1 { public static int qhook = Log.Say("Q1 init"); }
class P2 { public static int count = Log.Say("P2 init"); public static readonly int ro = Log.Say("P2 ro"); public static int Get() => count;
    public static int /*@a2*/M(int a) { Log.Say("M2 start"); int s = 0; for (int i = 0; i < a; i++) s += P2.count; return s; } }
class Q2 { public static int qhook = Log.Say("Q2 init"); }
class P3 { public static int count = Log.Say("P3 init"); public static readonly int ro = Log.Say("P3 ro"); public static int Get() => count;
    [MethodImpl(MethodImplOptions.AggressiveOptimization)] public static int /*@a3*/M(int a) { Log.Say("M3 start"); return P3.count + a; } }
class Q3 { public static int qhook = Log.Say("Q3 init"); }
class P4 { public static int count = Log.Say("P4 init"); public static readonly int ro = Log.Say("P4 ro"); public static int Get() => count;
    [MethodImpl(MethodImplOptions.AggressiveInlining)] public static int /*@a4*/M(int a) { Log.Say("M4 start"); return P4.count + a; } }
class Q4 { public static int qhook = Log.Say("Q4 init"); }
class P5 { public static int count = Log.Say("P5 init"); public static readonly int ro = Log.Say("P5 ro"); public static int Get() => count;
    [MethodImpl(MethodImplOptions.NoInlining)] public static int /*@a5*/M(int a) { Log.Say("M5 start"); return P5.count + a; } }
class Q5 { public static int qhook = Log.Say("Q5 init"); }
class P6 { public static int count = Log.Say("P6 init"); public static readonly int ro = Log.Say("P6 ro"); public static int Get() => count;
    [MethodImpl(MethodImplOptions.AggressiveOptimization)] public static int /*@a6*/M(int a) { Log.Say("M6 start"); if (a > 100) return P6.count; return 0; } }
class Q6 { public static int qhook = Log.Say("Q6 init"); }
class P7 { public static int count = Log.Say("P7 init"); public static readonly int ro = Log.Say("P7 ro"); public static int Get() => count;
    public static int /*@a7*/M<T>(T a) { Log.Say("M7 start"); return P7.count; } }
class Q7 { public static int qhook = Log.Say("Q7 init"); }
class P8 { public static int count = Log.Say("P8 init"); public static readonly int ro = Log.Say("P8 ro"); public static int Get() => count;
    public static int /*@a8*/M(int a) { Log.Say("M8 start"); return P8.ro + a; } }
class Q8 { public static int qhook = Log.Say("Q8 init"); }
class P9 { public static int count = Log.Say("P9 init"); public static readonly int ro = Log.Say("P9 ro"); public static int Get() => count;
    public static int /*@a9*/M(int a) { Log.Say("M9 start"); P9.count = a; return a; } }
class Q9 { public static int qhook = Log.Say("Q9 init"); }
class P10 { public static int count = Log.Say("P10 init"); public static readonly int ro = Log.Say("P10 ro"); public static int Get() => count;
    public static int /*@a10*/M(int a) { Log.Say("M10 start"); ref int r = ref P10.count; return r; } }
class Q10 { public static int qhook = Log.Say("Q10 init"); }
class P11 { public static int count = Log.Say("P11 init"); public static readonly int ro = Log.Say("P11 ro"); public static int Get() => count;
    public static int /*@a11*/M(int a) { Log.Say("M11 start"); try { return P11.count; } finally { Log.Say("fin"); } } }
class Q11 { public static int qhook = Log.Say("Q11 init"); }
class P12 { public static int count = Log.Say("P12 init"); public static readonly int ro = Log.Say("P12 ro"); public static int Get() => count;
    public static int /*@a12*/M { get { Log.Say("M12 start"); return P12.count; } } }
class Q12 { public static int qhook = Log.Say("Q12 init"); }
class P13 { public static int count = Log.Say("P13 init"); public static readonly int ro = Log.Say("P13 ro"); public static int Get() => count;
    public static int /*@a13*/M { [MethodImpl(MethodImplOptions.AggressiveOptimization)] get { Log.Say("M13 start"); return P13.count; } } }
class Q13 { public static int qhook = Log.Say("Q13 init"); }
struct P14 { public static int count = Log.Say("P14 init"); public static readonly int ro = Log.Say("P14 ro"); public static int Get() => count;
    public static int /*@a14*/M(int a) { Log.Say("M14 start"); return P14.count + a; } }
struct Q14 { public static int qhook = Log.Say("Q14 init"); }
class P15 { public static int count = Log.Say("P15 init"); public static readonly int ro = Log.Say("P15 ro"); public static int Get() => count;
    [MethodImpl(MethodImplOptions.AggressiveOptimization)] public static int /*@a15*/M(int a) { Log.Say("M15 start"); int s = 0; for (int i = 0; i < a; i++) s += P15.ro; return s; } }
class Q15 { public static int qhook = Log.Say("Q15 init"); }
class P16 { public static int count = Log.Say("P16 init"); public static readonly int ro = Log.Say("P16 ro"); public static int Get() => count;
    [MethodImpl(MethodImplOptions.AggressiveOptimization)] public static int /*@a16*/M(int a) { Log.Say("M16 start"); if (a == 12345) P16.count++; return 0; } }
class Q16 { public static int qhook = Log.Say("Q16 init"); }
class P17 { public static int count = Log.Say("P17 init"); public static readonly int ro = Log.Say("P17 ro"); public static int Get() => count;
    public static int /*@a17*/M(int a) { Log.Say("M17 start"); return P17.Get() + a; } }
class Q17 { public static int qhook = Log.Say("Q17 init"); }
class Prog { static void Main() {
Log.Say("before 0"); P0.M(1); Log.Say("after 0");
Log.Say("before 1"); P1.M(1); Log.Say("after 1");
Log.Say("before 2"); P2.M(1); Log.Say("after 2");
Log.Say("before 3"); P3.M(1); Log.Say("after 3");
Log.Say("before 4"); P4.M(1); Log.Say("after 4");
Log.Say("before 5"); P5.M(1); Log.Say("after 5");
Log.Say("before 6"); P6.M(1); Log.Say("after 6");
Log.Say("before 7"); P7.M(1); Log.Say("after 7");
Log.Say("before 8"); P8.M(1); Log.Say("after 8");
Log.Say("before 9"); P9.M(1); Log.Say("after 9");
Log.Say("before 10"); P10.M(1); Log.Say("after 10");
Log.Say("before 11"); P11.M(1); Log.Say("after 11");
Log.Say("before 12"); _ = P12.M; Log.Say("after 12");
Log.Say("before 13"); _ = P13.M; Log.Say("after 13");
Log.Say("before 14"); P14.M(1); Log.Say("after 14");
Log.Say("before 15"); P15.M(1); Log.Say("after 15");
Log.Say("before 16"); P16.M(1); Log.Say("after 16");
Log.Say("before 17"); P17.M(1); Log.Say("after 17");
} }
