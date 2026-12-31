// ATTACK a Blue
// ATTACK b F
using System;
using System.Reflection;
enum /*@b*/E { /*@a*/Red = 4 } class AAttribute(object o) : Attribute { public object O = o; }
[A(E.Red)] class P { static void Main() { Console.WriteLine((int)(E)typeof(P).GetCustomAttribute<AAttribute>()!.O); } }
