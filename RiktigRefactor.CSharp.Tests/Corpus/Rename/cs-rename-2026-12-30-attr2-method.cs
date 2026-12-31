// ATTACK a X
using System;
using System.Reflection;
class A : Attribute { public int X { get; set; } } class B : A { private int /*@a*/Y() => 1; }
[B(X = 3)] class P { static void Main() { Console.WriteLine(typeof(P).GetCustomAttribute<A>()!.X); } }
