// ATTACK a Q
using System;
interface I { static abstract int F(); } struct Q : I { static int I.F() => 3; }
class P { public static int /*@a*/F() => 1; static int C<T>() where T : I => T.F(); static void Main() => Console.WriteLine(C<Q>() + F()); }
