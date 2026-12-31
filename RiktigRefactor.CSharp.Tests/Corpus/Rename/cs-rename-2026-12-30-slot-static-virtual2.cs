// ATTACK a M
using System;
interface I { static virtual int M => 1; }
class A : I { public static int /*@a*/N => 2; }
class P { static void Main() { F<A>(); } static void F<T>() where T : I { Console.WriteLine(T.M); } }
