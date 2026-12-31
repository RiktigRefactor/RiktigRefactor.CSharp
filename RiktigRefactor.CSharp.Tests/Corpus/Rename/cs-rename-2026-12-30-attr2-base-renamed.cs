// ATTACK a X
using System;
using System.Reflection;
class A : Attribute { public int /*@a*/Y { get; set; } } class B : A { private int X { get; set; } }
[B(Y = 3)] class P { static void Main() { Console.WriteLine(typeof(P).GetCustomAttribute<A>()!.Y); } }
