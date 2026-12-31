// ATTACK b F
using System;
using System.Reflection;
class /*@b*/E { public static int V = 5; } class AAttribute(Type o) : Attribute { public Type O = o; }
[A(typeof(E))] class P { static void Main() { Console.WriteLine(typeof(P).GetCustomAttribute<AAttribute>()!.O.GetField("V")!.GetValue(null)); } }
