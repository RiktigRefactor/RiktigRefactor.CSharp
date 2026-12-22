// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 T
// ATTACK 4 T
// ATTACK 5 T
// ATTACK 6 T
// ATTACK 7 T
// ATTACK 8 T
// ATTACK 9 T
// ATTACK 10 T
using System;
using System.Threading;
using System.Runtime.CompilerServices;
using MI = System.Runtime.CompilerServices.MethodImplAttribute;
using MO = System.Runtime.CompilerServices.MethodImplOptions;
static class Probe { public static bool Held() => Monitor.IsEntered(typeof(S)); public const MethodImplOptions O = MethodImplOptions.Synchronized; public const short Sh = 32; }
class S {
    [MethodImpl(MethodImplOptions.Synchronized)] public static bool /*@1*/A1() => Probe.Held();
    [MethodImpl((MethodImplOptions)32)] public static bool /*@2*/A2() => Probe.Held();
    [MethodImpl(32)] public static bool /*@3*/A3() => Probe.Held();
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.Synchronized)] public static bool /*@4*/A4() => Probe.Held();
    [MI(MO.Synchronized)] public static bool /*@5*/A5() => Probe.Held();
    [MethodImpl(Probe.O)] public static bool /*@6*/A6() => Probe.Held();
    [MethodImpl(Probe.Sh)] public static bool /*@7*/A7() => Probe.Held();
    public static bool /*@8*/A8 { [MethodImpl(MethodImplOptions.Synchronized)] get => Probe.Held(); }
    public static event Action /*@9*/A9 { [MethodImpl(MethodImplOptions.Synchronized)] add { Console.WriteLine(Probe.Held()); } remove { } }
    [MethodImpl(methodImplOptions: MethodImplOptions.Synchronized, MethodCodeType = MethodCodeType.IL)] public static bool /*@10*/A10() => Probe.Held();
}
class T { }
static class Program { static void Main() {
    Console.WriteLine(S.A1()); Console.WriteLine(S.A2()); Console.WriteLine(S.A3()); Console.WriteLine(S.A4()); Console.WriteLine(S.A5()); Console.WriteLine(S.A6()); Console.WriteLine(S.A7());
    Console.WriteLine(S.A8); S.A9 += () => { }; Console.WriteLine(S.A10()); } }
