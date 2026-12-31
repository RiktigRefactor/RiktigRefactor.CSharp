// ATTACK a X
using System;
using System.Reflection;
class A : Attribute { public virtual int X { get; set; } } class B : A { public override int X => 5; private int /*@a*/Z; }
[B(X = 3)] class P { static void Main() { try { Console.WriteLine(typeof(P).GetCustomAttribute<A>()!.X); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }
