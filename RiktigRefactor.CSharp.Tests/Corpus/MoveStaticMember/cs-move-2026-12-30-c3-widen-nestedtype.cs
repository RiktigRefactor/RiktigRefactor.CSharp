// ATTACK a Q --widen-accessibility
// ATTACK b Q --widen-accessibility
using System;
class P { class N { public int V = 1; } static N n = new(); public static int /*@a*/F() => new N().V; static N /*@b*/G() => n; public static int U() => G().V; }
class Outer { class N { public int V = 7; } class D : P { public static int T() => new N().V; } public static int T() => D.T(); }
class Q { }
class M { static void Main() { Console.WriteLine(Outer.T()); Console.WriteLine(P.F() + P.U()); } }
