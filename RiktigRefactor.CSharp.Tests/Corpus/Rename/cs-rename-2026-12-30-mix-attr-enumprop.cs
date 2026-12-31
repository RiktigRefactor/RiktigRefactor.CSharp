// ATTACK a K
using System;
using System.Reflection;
class A : Attribute { public DayOfWeek K { get; set; } } class B : A { private DayOfWeek /*@a*/Y { get; set; } }
class P { [return: B(K = DayOfWeek.Friday)] public static int F([B(K = DayOfWeek.Monday)] int x) => x; static void Main() { Console.WriteLine((int)typeof(P).GetMethod("F")!.GetParameters()[0].GetCustomAttribute<A>()!.K); } }
