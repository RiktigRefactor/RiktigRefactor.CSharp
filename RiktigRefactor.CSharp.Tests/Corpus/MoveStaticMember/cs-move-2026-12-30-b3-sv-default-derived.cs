// ATTACK a Q
using System;
interface I { static virtual string F() => "I"; }
class P { public static string /*@a*/F() => "P"; static string C<T>() where T : I => T.F(); static void Main() { Console.WriteLine(C<Z>() + F()); } }
class Q { } class Z : Q, I { }
