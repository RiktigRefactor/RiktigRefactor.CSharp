// ATTACK a Chk
using System;
using System.Reflection;
class A { public int /*@a*/Total => 1; }
static class X { public static object? Get(this object o, string n) => o.GetType().GetProperty(n)?.GetValue(o); }
class P { static void Main() { Console.WriteLine(new A().Get("Total")); } }
