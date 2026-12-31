// ATTACK a Q
using System;
interface I { static virtual string F() => "I"; }
class P { public static string /*@a*/F() => "P"; static string C<T>() where T : I => T.F(); static void Main() { Console.WriteLine(C<Q>() + F()); } }
class Q : I { }
