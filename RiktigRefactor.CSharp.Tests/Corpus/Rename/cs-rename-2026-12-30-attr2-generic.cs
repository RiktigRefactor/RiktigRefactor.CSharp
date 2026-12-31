// ATTACK a X
using System;
using System.Reflection;
class A<T> : Attribute { public T? X { get; set; } } class B : A<int> { private int /*@a*/Y { get; set; } }
[B(X = 3)] class P { static void Main() { Console.WriteLine(typeof(P).GetCustomAttribute<A<int>>()!.X); } }
