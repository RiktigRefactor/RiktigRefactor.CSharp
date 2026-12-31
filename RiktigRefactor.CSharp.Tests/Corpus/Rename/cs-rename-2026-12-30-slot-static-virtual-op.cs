// ATTACK a op_Addition
using System;
interface I<T> where T : I<T> { static virtual T operator +(T a, T b) { Console.WriteLine("I"); return a; } }
class A : I<A> { public static A /*@a*/N(A a, A b) { Console.WriteLine("A"); return a; } }
class P { static void Main() { F(new A()); } static void F<T>(T t) where T : I<T> { _ = t + t; } }
