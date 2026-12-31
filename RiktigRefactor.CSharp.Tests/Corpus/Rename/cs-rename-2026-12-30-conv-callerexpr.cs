// ATTACK a cond
// ATTACK b condition
using System;
using System.Runtime.CompilerServices;
class P { static void A(bool /*@a*/condition, [CallerArgumentExpression("condition")] string s = "none") => Console.WriteLine(s); static void B(bool /*@b*/x, bool y, [CallerArgumentExpression("condition")] string s = "none") => Console.WriteLine(s); static void Main() { A(1 > 0); B(1 > 0, false); } }
