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
// ATTACK b0 R0
// ATTACK b1 R1
// ATTACK b2 R2
// ATTACK b3 R3
// ATTACK b4 R4
// ATTACK b5 R5
// ATTACK b6 R6
// ATTACK b7 R7
// ATTACK b8 R8
// ATTACK b9 R9
// ATTACK b10 R10
// ATTACK b11 R11
// ATTACK b12 R12
// ATTACK b13 R13
// ATTACK b14 R14
// ATTACK b15 R15
// ATTACK b16 R16
using System;
static class Log { public static int Say(string s) { Console.WriteLine(s); return 1; } }
class P0 { static int hook = Log.Say("P0 init"); public static int /*@a0*/X { get => field; set => field = value; } }
class Q0 { }
class S0 { public static int /*@b0*/X { get => field; set => field = value; } }
class R0 { static int hook = Log.Say("R0 init"); public static int Touch = 0; }
class P1 { static int hook = Log.Say("P1 init"); public static int /*@a1*/X { get; set => field = value; } }
class Q1 { }
class S1 { public static int /*@b1*/X { get; set => field = value; } }
class R1 { static int hook = Log.Say("R1 init"); public static int Touch = 0; }
class P2 { static int hook = Log.Say("P2 init"); public static int /*@a2*/X { get => field; } }
class Q2 { }
class S2 { public static int /*@b2*/X { get => field; } }
class R2 { static int hook = Log.Say("R2 init"); public static int Touch = 0; }
class P3 { static int hook = Log.Say("P3 init"); public static int /*@a3*/X => field; }
class Q3 { }
class S3 { public static int /*@b3*/X => field; }
class R3 { static int hook = Log.Say("R3 init"); public static int Touch = 0; }
class P4 { static int hook = Log.Say("P4 init"); public static int /*@a4*/X { get { Func<int> f = () => field; return f(); } } }
class Q4 { }
class S4 { public static int /*@b4*/X { get { Func<int> f = () => field; return f(); } } }
class R4 { static int hook = Log.Say("R4 init"); public static int Touch = 0; }
class P5 { static int hook = Log.Say("P5 init"); public static int /*@a5*/X { get { int L() => field; return L(); } } }
class Q5 { }
class S5 { public static int /*@b5*/X { get { int L() => field; return L(); } } }
class R5 { static int hook = Log.Say("R5 init"); public static int Touch = 0; }
class P6 { static int hook = Log.Say("P6 init"); public static string /*@a6*/X { get => "n" + field; } }
class Q6 { }
class S6 { public static string /*@b6*/X { get => "n" + field; } }
class R6 { static int hook = Log.Say("R6 init"); public static int Touch = 0; }
class P7 { static int hook = Log.Say("P7 init"); public static int /*@a7*/X { get { ref int r = ref field; return r; } } }
class Q7 { }
class S7 { public static int /*@b7*/X { get { ref int r = ref field; return r; } } }
class R7 { static int hook = Log.Say("R7 init"); public static int Touch = 0; }
class P8 { static int hook = Log.Say("P8 init"); public static int /*@a8*/X { get => 1; set { field = value; } } }
class Q8 { }
class S8 { public static int /*@b8*/X { get => 1; set { field = value; } } }
class R8 { static int hook = Log.Say("R8 init"); public static int Touch = 0; }
class P9 { static int hook = Log.Say("P9 init"); public static int /*@a9*/X { get => 1; set { } } }
class Q9 { }
class S9 { public static int /*@b9*/X { get => 1; set { } } }
class R9 { static int hook = Log.Say("R9 init"); public static int Touch = 0; }
class P10 { static int hook = Log.Say("P10 init"); public static int /*@a10*/X { get => (field); set => field = value; } }
class Q10 { }
class S10 { public static int /*@b10*/X { get => (field); set => field = value; } }
class R10 { static int hook = Log.Say("R10 init"); public static int Touch = 0; }
class P11 { static int hook = Log.Say("P11 init"); public static int /*@a11*/X { get => field == 0 ? 7 : field; set; } }
class Q11 { }
class S11 { public static int /*@b11*/X { get => field == 0 ? 7 : field; set; } }
class R11 { static int hook = Log.Say("R11 init"); public static int Touch = 0; }
class P12 { static int hook = Log.Say("P12 init"); public static event Action? /*@a12*/X; }
class Q12 { }
class S12 { public static event Action? /*@b12*/X; }
class R12 { static int hook = Log.Say("R12 init"); public static int Touch = 0; }
class P13 { static int hook = Log.Say("P13 init"); public static event Action? /*@a13*/X { add { } remove { } } }
class Q13 { }
class S13 { public static event Action? /*@b13*/X { add { } remove { } } }
class R13 { static int hook = Log.Say("R13 init"); public static int Touch = 0; }
class P14 { static int hook = Log.Say("P14 init"); public static int? /*@a14*/X { get => field ??= 3; } }
class Q14 { }
class S14 { public static int? /*@b14*/X { get => field ??= 3; } }
class R14 { static int hook = Log.Say("R14 init"); public static int Touch = 0; }
class P15 { static int hook = Log.Say("P15 init"); public static int /*@a15*/X { get; } }
class Q15 { }
class S15 { public static int /*@b15*/X { get; } }
class R15 { static int hook = Log.Say("R15 init"); public static int Touch = 0; }
class P16 { static int hook = Log.Say("P16 init"); public static int /*@a16*/X { get; private set; } }
class Q16 { }
class S16 { public static int /*@b16*/X { get; private set; } }
class R16 { static int hook = Log.Say("R16 init"); public static int Touch = 0; }
class Prog { static void Main() {
Console.WriteLine("use 0"); _ = P0.X; _ = S0.X; Console.WriteLine("touch 0"); _ = R0.Touch;
Console.WriteLine("use 1"); _ = P1.X; _ = S1.X; Console.WriteLine("touch 1"); _ = R1.Touch;
Console.WriteLine("use 2"); _ = P2.X; _ = S2.X; Console.WriteLine("touch 2"); _ = R2.Touch;
Console.WriteLine("use 3"); _ = P3.X; _ = S3.X; Console.WriteLine("touch 3"); _ = R3.Touch;
Console.WriteLine("use 4"); _ = P4.X; _ = S4.X; Console.WriteLine("touch 4"); _ = R4.Touch;
Console.WriteLine("use 5"); _ = P5.X; _ = S5.X; Console.WriteLine("touch 5"); _ = R5.Touch;
Console.WriteLine("use 6"); _ = P6.X; _ = S6.X; Console.WriteLine("touch 6"); _ = R6.Touch;
Console.WriteLine("use 7"); _ = P7.X; _ = S7.X; Console.WriteLine("touch 7"); _ = R7.Touch;
Console.WriteLine("use 8"); _ = P8.X; _ = S8.X; Console.WriteLine("touch 8"); _ = R8.Touch;
Console.WriteLine("use 9"); _ = P9.X; _ = S9.X; Console.WriteLine("touch 9"); _ = R9.Touch;
Console.WriteLine("use 10"); _ = P10.X; _ = S10.X; Console.WriteLine("touch 10"); _ = R10.Touch;
Console.WriteLine("use 11"); _ = P11.X; _ = S11.X; Console.WriteLine("touch 11"); _ = R11.Touch;
Console.WriteLine("use 12"); P12.X += null; S12.X += null; Console.WriteLine("touch 12"); _ = R12.Touch;
Console.WriteLine("use 13"); P13.X += null; S13.X += null; Console.WriteLine("touch 13"); _ = R13.Touch;
Console.WriteLine("use 14"); _ = P14.X; _ = S14.X; Console.WriteLine("touch 14"); _ = R14.Touch;
Console.WriteLine("use 15"); _ = P15.X; _ = S15.X; Console.WriteLine("touch 15"); _ = R15.Touch;
Console.WriteLine("use 16"); _ = P16.X; _ = S16.X; Console.WriteLine("touch 16"); _ = R16.Touch;
} }
