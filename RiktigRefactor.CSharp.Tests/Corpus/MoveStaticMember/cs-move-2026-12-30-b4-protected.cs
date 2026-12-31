// ATTACK a D
// ATTACK b D
// ATTACK c D --widen-accessibility
using System;
class B { protected static int Z = 1; protected internal static int /*@a*/F() => Z; protected static int /*@b*/G() => 2; protected static int /*@c*/H() => G(); public static int J() => H(); }
class D : B { public static int K() => G() + H(); }
class E : B { public static int K() => F(); }
class P { static void Main() { Console.WriteLine(D.K() + E.K() + B.J()); } }
