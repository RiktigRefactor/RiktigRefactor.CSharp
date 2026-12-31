// ATTACK a Q
using System;
interface I { static virtual string F() => "I"; }
class R { public static string /*@a*/F() => "R"; } class Z : R, I { }
class P { static string C<T>() where T : I => T.F(); static void Main() { Console.WriteLine(C<Z>() + R.F()); } }
class Q { }
