// ATTACK 1 T
// INIT System.Runtime.CompilerServices.ITuple = (1, 2)
using System;
static class L { public const int K = 5; public const string KS = "a"; }
[Flags] enum En { A = 1, B = 2 }
static class S {
    public static int Init = 1;
    public static System.Runtime.CompilerServices.ITuple Oth = (1, 2);
    public static int /*@1*/Zz = 7;
}
static class T { public static int Y = 1; }
static class Program { static void Touch<X>(X x) { } static void Main() {
    Console.WriteLine("start"); Touch(S.Zz); Console.WriteLine("mid"); Console.WriteLine(T.Y); Console.WriteLine("mid2"); Console.WriteLine(S.Init); Touch(S.Oth); Console.WriteLine("end"); } }
