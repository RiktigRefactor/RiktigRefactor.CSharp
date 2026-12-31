// ATTACK a M
using System;
interface I { static virtual void M(out int x) { x = 1; } }
class A : I { public static void /*@a*/N(ref int x) => x = 2; }
class P { static void Main() { F<A>(); } static void F<T>() where T : I { T.M(out var i); Console.WriteLine(i); } }
