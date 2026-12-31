// ATTACK a X
using System;
using System.Reflection;
class A : Attribute { public int X { get; set; } } class B : A { private int /*@a*/Y { get; set; } }
[B(X = 3)] class P { static void Main() { try { Console.WriteLine(typeof(P).GetCustomAttributesData()[0].NamedArguments[0].TypedValue.Value); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }
