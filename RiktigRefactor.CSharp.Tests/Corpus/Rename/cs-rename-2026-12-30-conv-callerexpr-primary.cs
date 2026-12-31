// ATTACK a yy
using System;
using System.Runtime.CompilerServices;
class B(int c, [CallerArgumentExpression("c")] string s = "none") { public string S = s; } class D(int /*@a*/x) : B(x) { }
class P { static void Main() { Console.WriteLine(new D(1).S); } }
