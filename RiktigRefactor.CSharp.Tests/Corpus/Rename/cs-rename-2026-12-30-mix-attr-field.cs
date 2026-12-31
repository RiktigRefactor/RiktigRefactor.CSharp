// ATTACK a K
using System;
using System.Reflection;
class A : Attribute { public object? K; } class B : A { private object? /*@a*/Y; }
class P { [B(K = "s")] public static int F(int x) => x; static void Main() { Console.WriteLine(typeof(P).GetMethod("F")!.GetCustomAttribute<A>()!.K); } }
