// ATTACK a Q
// ATTACK b D
using System;
class B { public static int /*@a*/F() => 1; public static int /*@b*/G() => 2; } class D : B { } class E : D { public static int H() => F() + G(); }
class Q { } class M { static void Main() => Console.WriteLine(D.F() + E.G() + E.H()); }
