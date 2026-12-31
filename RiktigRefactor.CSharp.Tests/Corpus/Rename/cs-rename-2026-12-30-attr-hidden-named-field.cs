// ATTACK a X
using System;
using System.Reflection;
class A : Attribute { public int X; } class B : A { private int /*@a*/Y; }
[B(X = 3)] class P { static void Main() { try { Console.WriteLine(typeof(P).GetCustomAttribute<A>()!.X); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }
