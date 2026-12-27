// ATTACK a Make
// ATTACK b Zero
using System;
interface I<T> where T : I<T> { static virtual string Make() => "I"; static abstract T operator +(T a, T b); static virtual int Zero => 0; }
class A : I<A> { public static string /*@a*/Build() => "A"; public static int /*@b*/Nil => 7; public static A operator +(A a, A b) => b; }
class P { static string G<T>() where T : I<T> => T.Make() + T.Zero; static void Main() { Console.WriteLine(G<A>()); Console.WriteLine(A.Build() + A.Nil); } }
