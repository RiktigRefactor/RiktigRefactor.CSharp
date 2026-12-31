// ATTACK a Q
using System;
class P { static void Main() { Console.WriteLine(1.M()); Console.WriteLine(B.C.D.G()); } }
namespace B { static class S { public static string /*@a*/M(this object x) => "S"; public static string M2(this object x) => "S"; } namespace C { static class D { public static string G() => 1.M(); } } }
static class Q { public static string M(this int x) => "Q"; }
