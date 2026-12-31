// ATTACK a Outer.Q
// ATTACK b Outer.Q
using System;
class Outer { static int Z = 1; class T { public override string ToString() => "OT"; } public class P { public static int /*@a*/F() => Z; public static string /*@b*/G() => new T().ToString(); } public class Q : B { } static void Main() { Console.WriteLine(P.F() + P.G()); } }
class B { protected static int Z = 9; protected class T { public override string ToString() => "BT"; } }
