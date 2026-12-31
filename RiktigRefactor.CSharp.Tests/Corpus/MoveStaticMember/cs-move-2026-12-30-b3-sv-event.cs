// ATTACK a Q
using System;
interface I { static virtual event Action F { add { Console.WriteLine("I"); } remove { } } }
class P { public static event Action /*@a*/F { add { Console.WriteLine("P"); } remove { } } static void C<T>() where T : I => T.F += () => { }; static void Main() { C<Z>(); F += () => { }; } }
class Q { } class Z : Q, I { }
