// ATTACK a Q
using System;
interface I<T> { static virtual T F => default!; }
class P { public static int /*@a*/F => 4; static U C<T, U>() where T : I<U> => T.F; static void Main() { Console.WriteLine(C<Z<int>, int>() + F); } }
class Q { } class Y : Q { } class Z<T> : Y, I<T> { }
