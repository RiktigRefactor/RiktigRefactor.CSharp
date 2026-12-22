// ATTACK 1 T
// ATTACK 1_2 U
// ATTACK 2 T
// ATTACK 3 U
// ATTACK 4 T
// ATTACK 5 T
// ATTACK 6 T
using System;
static partial class S {
    public static int /*@1_2*//*@1*/Mm() { Console.WriteLine("Mm"); return 2; }
    public static int /*@4*/Pp => 3;
    public static event Action /*@5*/Ee { add { Console.WriteLine("add"); } remove { } }
    public const int /*@6*/Kk = 5;
}
static partial class S2 { public static int /*@2*/Mm2() { Console.WriteLine("Mm2"); return 2; } }
static class V { public static int /*@3*/Mm3() { Console.WriteLine("Mm3"); return 3; } }
static class T { public static int Y = 1; }
static partial class U { public static void Touch() { } }
static class Program { static void Main() {
    Console.WriteLine("start"); Console.WriteLine(S.Mm()); Console.WriteLine(S.Pp); S.Ee += () => { }; Console.WriteLine(S.Kk);
    Console.WriteLine(S2.Mm2()); Console.WriteLine(V.Mm3()); Console.WriteLine("end"); } }
//// FILE Q.cs
using System;
static partial class S { static S() { Console.WriteLine("S cctor"); } }
static partial class S2 { static unsafe S2() => Console.WriteLine("S2 cctor"); }
static partial class U { static U() => Console.WriteLine("U cctor"); }
