// ATTACK a yy
// ATTACK b Gg
using System;
using System.Runtime.CompilerServices;
class P { static void A(object condition, [CallerArgumentExpression("condition")] string s = "none") => Console.WriteLine(s); static int /*@b*/G(int i) => i; static void Main() { int /*@a*/x = 1; A(x + 1); A(G(2)); } }
