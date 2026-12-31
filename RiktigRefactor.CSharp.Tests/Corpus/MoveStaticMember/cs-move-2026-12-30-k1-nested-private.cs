// ATTACK a O.Q
// ATTACK b O.Q
// ATTACK c O
// ATTACK d O.P.I
using System;
class O { static int S = 1; private class P { internal static int /*@a*/F() => S + T; private protected static int T = 2; public static int /*@b*/G { get => S; set => S = value; } static int /*@c*/H() => 7; public static int J() => H() + I.Z(); static int /*@d*/U() => H(); public static int V() => U(); internal class I { internal static int Z() => H(); } } private class Q { } static void Main() { P.G = 4; Console.WriteLine(P.F() + P.G + P.J() + P.V()); } }
