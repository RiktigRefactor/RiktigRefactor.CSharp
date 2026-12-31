// ATTACK a yy
using System;
using System.Runtime.CompilerServices;
static class X { public static void A(this int condition, [CallerArgumentExpression("condition")] string s = "none") => Console.WriteLine(s); }
class P { static void Main() { int /*@a*/x = 1; x.A(); (x + 1).A(); } }
